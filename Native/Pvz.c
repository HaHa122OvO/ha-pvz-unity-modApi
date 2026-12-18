#define PY_SSIZE_T_CLEAN
#include <Python.h>
#include <stdint.h>
#include <math.h>

#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif

/* 方法名来自静态函数表，参数元组只在本次同步调用期间有效 */
typedef PyObject *(*HostCall)(const char *name, PyObject *args);
static HostCall host;
static PyThreadState *owner;

/** 只允许注册模块的解释器线程操作当前引擎实例 */
static int check_thread(void)
{
    if (PyThreadState_Get() == owner) return 1;
    PyErr_SetString(PyExc_RuntimeError, "仅允许引擎线程调用");
    return 0;
}

/** 与 GardenValues.Kind 保持一致，布尔值必须先于整数识别 */
enum Kind { NIL, BOOLEAN, INTEGER, UNSIGNED_INTEGER, REAL, TEXT, ARRAY, MAP };

/**
 * 读取借用对象的类型和值，字符串地址仅在原对象存活时有效
 * @param obj 解释器持有的参数对象
 * @param number 整数位模式、容器长度或文本字节数
 * @param real 浮点数值
 * @param text UTF-8 缓冲区，允许内嵌零字节
 * @return 类型编号，失败时保留 Python 异常并返回负一
 */
EXPORT int pvz_read(PyObject *obj, int64_t *number, double *real, const char **text)
{
    *number = 0;
    *real = 0;
    *text = NULL;
    if (obj == Py_None) return NIL;
    if (PyBool_Check(obj)) { *number = obj == Py_True; return BOOLEAN; }
    if (PyLong_Check(obj)) {
        int overflow;
        *number = PyLong_AsLongLongAndOverflow(obj, &overflow);
        if (!overflow) return INTEGER;
        if (overflow > 0) {
            *number = (int64_t)PyLong_AsUnsignedLongLong(obj);
            if (!PyErr_Occurred()) return UNSIGNED_INTEGER;
            PyErr_Clear();
        }
        PyErr_SetString(PyExc_OverflowError, "整数超出宿主支持的 64 位范围");
        return -1;
    }
    if (PyFloat_Check(obj)) {
        *real = PyFloat_AS_DOUBLE(obj);
        if (isfinite(*real)) return REAL;
        PyErr_SetString(PyExc_ValueError, "参数必须是有限数值");
        return -1;
    }
    if (PyUnicode_Check(obj)) {
        Py_ssize_t size;
        *text = PyUnicode_AsUTF8AndSize(obj, &size);
        if (!*text) return -1;
        *number = size;
        return TEXT;
    }
    if (PyList_Check(obj) || PyTuple_Check(obj)) {
        *number = PySequence_Fast_GET_SIZE(obj);
        return ARRAY;
    }
    if (PyDict_Check(obj)) { *number = PyDict_Size(obj); return MAP; }
    PyErr_Format(PyExc_TypeError, "%s %.100s", "不支持传递类型", Py_TYPE(obj)->tp_name);
    return -1;
}

/** 按游标读取容器中的下一项，键和值均为借用引用 */
EXPORT PyObject *pvz_next(PyObject *obj, int64_t *cursor, PyObject **key)
{
    *key = NULL;
    Py_ssize_t pos = (Py_ssize_t)*cursor;
    if (PyDict_Check(obj)) {
        PyObject *value;
        if (!PyDict_Next(obj, &pos, key, &value)) return NULL;
        if (!PyUnicode_Check(*key)) {
            PyErr_SetString(PyExc_TypeError, "字典键必须是字符串");
            return NULL;
        }
        *cursor = pos;
        return value;
    }
    if (pos < 0 || pos >= PySequence_Fast_GET_SIZE(obj)) return NULL;
    *cursor = pos + 1;
    return PySequence_Fast_GET_ITEM(obj, pos);
}

/** 根据宿主值构造新引用，字符串按显式长度复制 */
EXPORT PyObject *pvz_new(int kind, int64_t number, double real, const char *text)
{
    switch (kind) {
        case NIL: Py_RETURN_NONE;
        case BOOLEAN: return PyBool_FromLong(number != 0);
        case INTEGER: return PyLong_FromLongLong(number);
        case UNSIGNED_INTEGER: return PyLong_FromUnsignedLongLong((uint64_t)number);
        case REAL: return PyFloat_FromDouble(real);
        case TEXT: return PyUnicode_FromStringAndSize(text ? text : "", (Py_ssize_t)number);
        case ARRAY: return PyList_New(0);
        case MAP: return PyDict_New();
        default: return PyErr_Format(PyExc_ValueError, "%s", "未知的宿主数据类型");
    }
}

/** 把值追加到列表或写入字典，无论成功与否均接管值的新引用 */
EXPORT int pvz_put(PyObject *obj, const char *key, int size, PyObject *value)
{
    int result = -1;
    if (PyList_Check(obj)) result = PyList_Append(obj, value);
    else {
        PyObject *name = PyUnicode_FromStringAndSize(key ? key : "", size);
        if (name) {
            result = PyDict_SetItem(obj, name, value);
            Py_DECREF(name);
        }
    }
    Py_DECREF(value);
    return result;
}

/** 转换中断时回收尚未交付的容器和已有子项 */
EXPORT void pvz_release(PyObject *obj) { Py_XDECREF(obj); }

/** 将托管异常传回当前 Python 调用栈，优先保留已有的类型或溢出错误 */
EXPORT void pvz_error(const char *message)
{
    if (!PyErr_Occurred()) PyErr_SetString(PyExc_ValueError, message);
}

/**
 * 校验入口所属线程和实参数量，直接将参数元组借给宿主读取
 * @param name 宿主操作名
 * @param args 当前调用的位置参数
 * @param count 所需参数个数，负数表示可变参数
 * @return Python 结果的新引用，异常时返回空指针
 */
static PyObject *invoke(const char *name, PyObject *args, int count)
{
    if (!check_thread()) return NULL;
    if (count >= 0 && PyTuple_GET_SIZE(args) != count)
        return PyErr_Format(PyExc_TypeError, "%s %s %d %s", name, "需要", count, "个参数");
    return host(name, args);
}

/**
 * 通过底层桥接执行数值命令、绘制和事件绑定
 * @param name 底层函数名
 * @param args 原始位置参数
 * @return 底层桥接返回的 Python 对象
 */
static PyObject *forward(const char *name, PyObject *args)
{
    if (!check_thread()) return NULL;
    PyObject *module = PyImport_ImportModule("_unity");
    if (!module) return NULL;
    PyObject *method = PyObject_GetAttrString(module, name);
    Py_DECREF(module);
    if (!method) return NULL;
    PyObject *result = PyObject_CallObject(method, args);
    Py_DECREF(method);
    return result;
}

/** 根据注册的端自动选择实体视图，模组无需传端标记 */
static PyObject *actors(int client)
{
    PyObject *args = PyTuple_Pack(1, client ? Py_True : Py_False);
    if (!args) return NULL;
    PyObject *result = invoke("GetEngineActor", args, 1);
    Py_DECREF(args);
    return result;
}

/**
 * 从当前线程的模组作用域取得资源根目录，交由宿主校验相对路径
 * @param client 客户端读取资源包，服务端读取行为包
 * @param path 配置名或相对路径
 * @return 当前配置字典，未处于模组作用域时返回空字典
 */
static PyObject *config(int client, PyObject *path)
{
    if (!check_thread()) return NULL;
    if (!PyUnicode_Check(path)) return PyDict_New();
    PyObject *module = PyImport_ImportModule("mod.threads");
    if (!module) return NULL;
    PyObject *context = PyObject_GetAttrString(module, "Context");
    Py_DECREF(module);
    if (!context) return NULL;
    PyObject *folder = NULL;
    int found = PyObject_GetOptionalAttrString(context, "pack", &folder);
    Py_DECREF(context);
    if (found < 0) return NULL;
    if (!found || folder == Py_None) {
        Py_XDECREF(folder);
        return PyDict_New();
    }
    PyObject *root = PyObject_Str(folder);
    Py_DECREF(folder);
    if (!root) return NULL;
    PyObject *args = PyTuple_Pack(3, root, path, client ? Py_True : Py_False);
    Py_DECREF(root);
    if (!args) return NULL;
    PyObject *result = invoke("GetModConfigJson", args, 3);
    Py_DECREF(args);
    return result;
}

/* 方法表同时生成 C 入口和 Python 中文文档，模块名与方法名由注册表固定 */
#define HOST_FN(name, count, doc) \
    static PyObject *api_##name(PyObject *self, PyObject *args) { return invoke(#name, args, count); }
#define DIRECT_FN(name, target, doc) \
    static PyObject *api_##name(PyObject *self, PyObject *args) { return forward(#target, args); }
#define ENTRY(name, arg, doc) { #name, api_##name, METH_VARARGS, doc },
#define LEVEL_FN(side, client) \
    static PyObject *side##_actors(PyObject *self, PyObject *unused) { return actors(client); } \
    static PyObject *side##_config(PyObject *self, PyObject *path) { return config(client, path); }
LEVEL_FN(serverlevel, 0)
LEVEL_FN(clientlevel, 1)

#define ENGINE_API(H, D) \
    H(GetLocalPlayerId, 0, "获取本地玩家编号") \
    H(GetLevelId, 0, "获取当前关卡编号") \
    H(GetPlatform, 0, "查询运行平台编号") \
    H(GetChinese, 1, "按语言键查找中文文本") \
    H(GameOwner, 2, "校验组件绑定的关卡或实体") \
    H(AddTimer, 3, "登记指定端的定时器") \
    H(CancelTimer, 2, "按端和编号取消定时器") \
    H(GetEntitiesAround, 4, "查询指定范围内的实体") \
    H(GetEntitiesAroundByType, 4, "按类型筛选范围内的实体") \
    H(GetEntitiesInSquareArea, 3, "查询矩形区域内的实体") \
    H(WatchHits, 2, "设置指针碰撞监听状态") \
    H(CheckHits, 0, "检查本步指针碰撞") \
    D(EntityCommand, entity, "执行实体或棋盘命令并返回数值元组") \
    D(Emit, emit, "向宿主提交显示或日志命令") \
    D(SetEventHandler, SetEventHandler, "设置或清除本端的同步事件接收函数") \
    H(GetModList, 0, "获取按加载顺序排列的模组列表") \
    H(GetEntityCount, 0, "获取已加载的实体类型总数")
ENGINE_API(HOST_FN, DIRECT_FN)

#define STORAGE_API(H, D) \
    H(SQLite, -1, "通过当前模组的连接执行宿主数据库操作")
STORAGE_API(HOST_FN, DIRECT_FN)

#define NET_API(H, D) \
    H(SessionJoin, 1, "登记玩家连接和平台信息") \
    H(SessionLeave, 0, "结束本端会话") \
    H(SessionReady, 0, "通知宿主客户端已就绪") \
    H(PostPacket, 2, "将本端消息写入通信队列") \
    H(ReceivePackets, 1, "读取本端已收到的消息")
NET_API(HOST_FN, DIRECT_FN)

#define ENTITY_API(H, D) \
    H(GetAllEffects, 1, "获取实体的全部状态效果") \
    H(HasEffect, 2, "判断实体是否具有指定状态") \
    H(GetEngineTypeStr, 2, "获取实体标识符") \
    H(GetPos, 2, "获取实体的二维坐标") \
    H(GetRow, 2, "获取实体所在行")
ENTITY_API(HOST_FN, DIRECT_FN)

#define SERVERLEVEL_API(H, D) \
    H(GetServerTickTime, 0, "获取上一次服务端逻辑步的耗时") \
    H(GetLevelConfig, 0, "读取当前关卡的布阵和基础配置") \
    H(StartLevel, 0, "在布阵完成后启动本局的出怪计划") \
    H(GetWaveState, 0, "获取当前波次和出怪进度") \
    H(ClearPendingWaves, 0, "清除尚未生成的敌人并保留场上实体") \
    H(GetBattleResult, 0, "获取本局结算结果") \
    H(GetEntityDamage, 2, "查询实体的伤害值") \
    H(GetEntityConfig, 1, "读取服务端实体定义") \
    H(GetCardList, 0, "获取本关的种子卡片列表") \
    H(GetEntityIdentifier, 1, "将类型编号转换为实体标识符") \
    H(GetEntityTypeId, 1, "按实体标识符获取类型编号") \
    H(GetPythonBehaviors, 1, "获取实体的自定义行为定义") \
    H(GetBehaviorBindings, 0, "获取实体行为与模组的绑定信息")
SERVERLEVEL_API(HOST_FN, DIRECT_FN)

#define CLIENTLEVEL_API(H, D) \
    H(GetEngineVersion, 0, "查询当前引擎版本") \
    H(GetIP, 0, "获取本机局域网地址") \
    H(GetFps, 0, "获取当前帧率") \
    H(GetClipboardContent, 0, "读取系统剪贴板文本") \
    H(SetClipboardContent, 1, "写入系统剪贴板文本") \
    H(CreateClientEntityByTypeStr, 3, "创建仅在本端显示的实体") \
    H(DestroyClientEntity, 1, "删除本端创建的实体") \
    H(GetEntitiesAroundForClientEntity, 4, "查询客户端实体附近的实体") \
    H(GetClientEntityConfig, 1, "读取客户端实体显示配置")
CLIENTLEVEL_API(HOST_FN, DIRECT_FN)

#define SERVERENTITY_API(H, D) \
    H(AddEffectToEntity, 5, "为实体添加或刷新状态效果") \
    H(RemoveEffectFromEntity, 2, "移除实体的指定状态效果") \
    H(GetLoadEffects, 0, "获取所有已加载的状态效果名称") \
    H(SetPos, 2, "设置实体的二维坐标") \
    H(ImmuneDamage, 2, "设置伤害免疫") \
    H(SetBlockControlAi, 3, "设置实体的原生行为控制状态") \
    H(GetBlockControlAi, 1, "获取实体的原生行为控制状态") \
    H(AddActorComponent, 3, "为指定实体实例添加组件") \
    H(RemoveActorComponent, 2, "移除指定实体实例的组件") \
    H(AddActorComponentGroup, 2, "为实体添加组件组") \
    H(RemoveActorComponentGroup, 2, "从实体移除组件组") \
    H(GetComponents, 1, "获取实体的当前组件") \
    H(AddEntityTag, 2, "添加实体标签") \
    H(RemoveEntityTag, 2, "移除实体标签") \
    H(GetEntityTags, 1, "获取实体的标签列表") \
    H(EntityHasTag, 2, "检查实体是否具有指定标签") \
    H(SetExtraData, 4, "写入指定键的附加数据") \
    H(GetExtraData, 2, "按键读取附加数据") \
    H(GetWholeExtraData, 1, "读取全部附加数据") \
    H(SaveExtraData, 1, "保存附加数据") \
    H(CleanExtraData, 2, "清除指定键的附加数据") \
    H(Hurt, 1, "对实体施加带来源和标签的伤害")
SERVERENTITY_API(HOST_FN, DIRECT_FN)

#define CLIENTUI_API(H, D) \
    H(Audio, 2, "调用客户端音频组件") \
    H(Draw, 2, "调用客户端绘图组件") \
    H(TextBoard, 2, "调用客户端文字面板组件") \
    H(GetConfigData, 2, "读取本地配置数据") \
    H(SetConfigData, 3, "保存本地配置数据") \
    H(Screen, 2, "访问原生界面控件")
CLIENTUI_API(HOST_FN, DIRECT_FN)

#define SERVERNET_API(H, D) \
    H(ServerPointer, 2, "更新服务器上的玩家指针位置") \
    H(SyncBattle, 1, "补齐服务端战斗数据并发送快照")
SERVERNET_API(HOST_FN, DIRECT_FN)

#define CLIENTNET_API(H, D) \
    H(ReadBattle, 1, "应用服务端发送的战斗快照") \
    H(ReadNative, 2, "处理服务端发来的引擎事件") \
    H(BoardFeedback, 2, "显示棋盘操作反馈")
CLIENTNET_API(HOST_FN, DIRECT_FN)

#define LEVEL_API(H, D) \
    H(GetPvZVersion, 0, "获取当前游戏版本") \
    H(GetPlayerList, 0, "获取已加入的玩家编号列表")
LEVEL_API(HOST_FN, DIRECT_FN)

static PyMethodDef engine_methods[] = {
    ENGINE_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};
static PyMethodDef storage_methods[] = {
    STORAGE_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};
static PyMethodDef net_methods[] = {
    NET_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};
static PyMethodDef entity_methods[] = {
    ENTITY_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};
static PyMethodDef serverlevel_methods[] = {
    SERVERLEVEL_API(ENTRY, ENTRY)
    LEVEL_API(ENTRY, ENTRY)
    {"GetEngineActor", serverlevel_actors, METH_NOARGS, "获取本端加载的战斗实体"},
    {"GetModConfigJson", serverlevel_config, METH_O, "读取当前模组对应端的配置文件，路径相对 modconfigs 目录，失败时返回空字典"},
    {NULL, NULL, 0, NULL}
};
static PyMethodDef clientlevel_methods[] = {
    CLIENTLEVEL_API(ENTRY, ENTRY)
    LEVEL_API(ENTRY, ENTRY)
    {"GetEngineActor", clientlevel_actors, METH_NOARGS, "获取本端加载的战斗实体"},
    {"GetModConfigJson", clientlevel_config, METH_O, "读取当前模组对应端的配置文件，路径相对 modconfigs 目录，失败时返回空字典"},
    {NULL, NULL, 0, NULL}
};
static PyMethodDef serverentity_methods[] = {
    SERVERENTITY_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};
static PyMethodDef clientui_methods[] = {
    CLIENTUI_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};
static PyMethodDef servernet_methods[] = {
    SERVERNET_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};
static PyMethodDef clientnet_methods[] = {
    CLIENTNET_API(ENTRY, ENTRY)
    {NULL, NULL, 0, NULL}
};

/**
 * 向当前解释器的模块表和父包同时登记子模块
 * @param package 原生父包
 * @param name 子模块短名
 * @param methods 以空项结尾的静态函数表
 * @param doc 模块中文说明
 * @return 成功返回零，失败保留解释器异常
 */
static int add_module(PyObject *package, const char *name, PyMethodDef *methods, const char *doc)
{
    char full[64];
    PyOS_snprintf(full, sizeof(full), "pvz.%s", name);
    PyObject *module = PyImport_AddModule(full);
    if (!module || PyModule_SetDocString(module, doc) < 0 || PyModule_AddFunctions(module, methods) < 0)
        return -1;
    return PyObject_SetAttrString(package, name, module);
}

/**
 * 在解释器启动时安装本端原生接口，另一端的模块不会注册
 * @param callback 宿主同步转换与调用函数
 * @param side 零为客户端，一为服务端，二仅用于离线回归
 * @return 成功返回零，失败返回负一
 */
EXPORT int pvz_bind(HostCall callback, int side)
{
    owner = PyThreadState_Get();
    host = callback;
    PyObject *package = PyImport_AddModule("pvz");
    if (!package || PyModule_SetDocString(package, "植物大战僵尸原生模组接口") < 0) return -1;
    PyObject *path = PyList_New(0);
    if (!path) return -1;
    int status = PyObject_SetAttrString(package, "__path__", path);
    Py_DECREF(path);
    if (status < 0) return -1;
    if (add_module(package, "engine", engine_methods, "通用引擎命令和计时器") < 0) return -1;
    if (add_module(package, "storage", storage_methods, "宿主数据库") < 0) return -1;
    if (add_module(package, "net", net_methods, "双端会话和消息传输") < 0) return -1;
    if (add_module(package, "entity", entity_methods, "实体和状态查询") < 0) return -1;
    if (side != 0 && add_module(package, "serverlevel", serverlevel_methods, "服务端关卡和实体配置") < 0) return -1;
    if (side != 1 && add_module(package, "clientlevel", clientlevel_methods, "客户端关卡和平台信息") < 0) return -1;
    if (side != 0 && add_module(package, "serverentity", serverentity_methods, "服务端实体管理和战斗规则") < 0) return -1;
    if (side != 1 && add_module(package, "clientui", clientui_methods, "客户端界面和音频") < 0) return -1;
    if (side != 0 && add_module(package, "servernet", servernet_methods, "服务端快照发送和输入同步") < 0) return -1;
    if (side != 1 && add_module(package, "clientnet", clientnet_methods, "客户端快照接收和操作反馈") < 0) return -1;
    return 0;
}
