#define PY_SSIZE_T_CLEAN
#include <Python.h>
#include <stdint.h>

#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif

/** 传递绘图、音频和日志参数，文本由解释器在回调期间持有 */
typedef void (*Dispatch)(int, const char *, float, float, float, float, float, uint32_t);
/** 每次实体命令最多返回八个数值 */
typedef int (*EntityCall)(int, int, double, double, double, double, double *);
/** 持有解释器锁后调用宿主，将当前事件句柄转换为 Python 新引用 */
typedef PyObject *(*HostCall)(const char *, void *);
static Dispatch dispatch;
static EntityCall entities;
static PyThreadState *owner;
static unsigned long owner_id;
static PyObject *event_handler;
static PyObject *frame;

/** 读取画布坐标、尺寸、附加参数和颜色并同步提交给宿主 */
static PyObject *emit(PyObject *self, PyObject *args) {
    int operation;
    const char *value;
    float x, y, width, height, detail;
    unsigned int rgba;
    if (!PyArg_ParseTuple(args, "isfffffI", &operation, &value, &x, &y,
                          &width, &height, &detail, &rgba)) return NULL;
    if (!dispatch || PyThreadState_Get() != owner)
        return PyErr_Format(PyExc_RuntimeError, "%s", "仅允许引擎主线程提交显示命令");
    dispatch(operation, value, x, y, width, height, detail, rgba);
    Py_RETURN_NONE;
}

/** 执行数值实体命令并将宿主栈缓冲区复制为 Python 元组 */
static PyObject *entity(PyObject *self, PyObject *args) {
    int op, id = 0;
    double a = 0, b = 0, c = 0, d = 0, result[8] = {0};
    if (!PyArg_ParseTuple(args, "i|idddd", &op, &id, &a, &b, &c, &d)) return NULL;
    if (!entities || PyThreadState_Get() != owner)
        return PyErr_Format(PyExc_RuntimeError, "%s", "仅允许引擎线程执行实体命令");
    int n = entities(op, id, a, b, c, d, result);
    if (n < 0 || n > 8)
        return PyErr_Format(PyExc_RuntimeError, "%s %d %s %d", "实体命令", op, "执行失败，编号", id);
    PyObject *values = PyTuple_New(n);
    if (!values) return NULL;
    for (int i = 0; i < n; ++i) {
        PyObject *value = PyFloat_FromDouble(result[i]);
        if (!value) { Py_DECREF(values); return NULL; }
        PyTuple_SET_ITEM(values, i, value);
    }
    return values;
}

/** 绑定或清除事件接收器，替换时释放旧引用 */
static PyObject *set_event_handler(PyObject *self, PyObject *handler) {
    if (PyThreadState_Get() != owner)
        return PyErr_Format(PyExc_RuntimeError, "%s", "仅允许引擎主线程绑定事件");
    if (handler != Py_None && !PyCallable_Check(handler))
        return PyErr_Format(PyExc_TypeError, "%s", "事件接收器必须是可调用对象");
    PyObject *next = handler == Py_None ? NULL : Py_NewRef(handler);
    Py_XSETREF(event_handler, next);
    Py_RETURN_NONE;
}

/**
 * 在宿主线程同步分派事件，支持脚本调用宿主后再次进入同一解释器
 * @param client 客户端传一，服务端传零
 * @param name 事件名称
 * @param data 回调期间有效的托管句柄，无参数时为空
 * @param convert 将托管事件参数复制为 Python 对象的函数
 * @return 取消标记或修改后的数值，未处理时返回负一
 */
EXPORT double garden_event_value(int client, const char *name, void *data, HostCall convert)
{
    if (!owner || !event_handler || PyThread_get_thread_ident() != owner_id) return -1;
    PyGILState_STATE state = PyGILState_Ensure();
    double value = -1;
    PyObject *method = Py_NewRef(event_handler);
    PyObject *args = convert(NULL, data);
    PyObject *reply = args ? PyObject_CallFunction(method, "isO", client, name, args) : NULL;
    Py_XDECREF(args);
    Py_DECREF(method);
    if (reply) {
        value = PyFloat_AsDouble(reply);
        Py_DECREF(reply);
    }
    if (PyErr_Occurred()) {
        PyErr_PrintEx(0);
        value = -1;
    }
    PyGILState_Release(state);
    return value;
}

static PyMethodDef methods[] = {
    {"SetEventHandler", set_event_handler, METH_O, "绑定或释放当前解释器的同步事件接收函数"},
    {"entity", entity, METH_VARARGS, "执行一条实体命令并返回数值元组"},
    {"emit", emit, METH_VARARGS, "向宿主提交一条绘制、音频或日志命令"},
    {NULL, NULL, 0, NULL}
};
static struct PyModuleDef module = {
    PyModuleDef_HEAD_INIT, "_unity", "嵌入式解释器启动与数值命令接口", -1, methods
};
/** 创建供启动脚本使用的底层模块 */
PyMODINIT_FUNC PyInit__unity(void) { return PyModule_Create(&module); }

/** 格式化当前异常并通过宿主日志报告，返回零以中止本次操作 */
static int failure(void) {
    PyObject *error = PyErr_GetRaisedException();
    PyObject *trace = PyImport_ImportModule("traceback");
    PyObject *lines = trace && error ? PyObject_CallMethod(trace, "format_exception", "O", error) : NULL;
    PyObject *empty = PyUnicode_FromString("");
    PyObject *message = lines ? PyUnicode_Join(empty, lines) : (error ? PyObject_Str(error) : NULL);
    const char *text = message ? PyUnicode_AsUTF8(message) : NULL;
    dispatch(4, text ? text : "脚本执行失败", 0,0,0,0,0,0);
    Py_XDECREF(message);
    Py_XDECREF(empty);
    Py_XDECREF(lines);
    Py_XDECREF(trace);
    Py_XDECREF(error);
    PyErr_Clear();
    return 0;
}

/** 将 UTF-8 目录追加到解释器的模块搜索路径并释放临时缓冲区 */
static PyStatus add_path(PyConfig *config, const char *utf8) {
    wchar_t *path = Py_DecodeLocale(utf8, NULL);
    if (!path) return PyStatus_NoMemory();
    PyStatus result = PyWideStringList_Append(&config->module_search_paths, path);
    PyMem_RawFree(path);
    return result;
}

/**
 * 初始化隔离解释器并执行本端脚本入口
 * @param handler 绘制、音频和日志回调
 * @param library 标准库压缩包路径
 * @param scripts 当前进程的脚本目录
 * @param callback 实体命令回调
 * @return 成功取得帧函数返回一，失败返回零
 */
EXPORT int garden_start_typed(Dispatch handler, const char *library, const char *scripts, EntityCall callback) {
    static int registered;
    if (Py_IsInitialized()) return 0;
    dispatch = handler;
    entities = callback;
    if (!registered) {
        if (PyImport_AppendInittab("_unity", PyInit__unity) < 0) return 0;
        registered = 1;
    }
    PyPreConfig pre;
    PyPreConfig_InitIsolatedConfig(&pre);
    pre.utf8_mode = 1;
    PyStatus status = Py_PreInitialize(&pre);
    PyConfig config;
    PyConfig_InitIsolatedConfig(&config);
    config.site_import = 0;
    config.write_bytecode = 0;
    config.module_search_paths_set = 1;
    if (!PyStatus_Exception(status)) status = add_path(&config, library);
    if (!PyStatus_Exception(status)) status = add_path(&config, scripts);
    if (!PyStatus_Exception(status)) status = Py_InitializeFromConfig(&config);
    PyConfig_Clear(&config);
    if (PyStatus_Exception(status)) {
        dispatch(4, status.err_msg ? status.err_msg : "解释器初始化失败",0,0,0,0,0,0);
        return 0;
    }
    owner = PyThreadState_Get();
    owner_id = PyThread_get_thread_ident();
    PyObject *boot = PyImport_ImportModule("boot");
    if (boot) frame = PyObject_CallMethod(boot, "Start", NULL);
    Py_XDECREF(boot);
    int ok = frame ? 1 : failure();
    PyEval_SaveThread();
    return ok;
}

/**
 * 恢复当前解释器线程并执行一帧
 * @param dt 自上次更新经过的秒数
 * @param x 指针横坐标
 * @param y 指针纵坐标
 * @param key 输入动作编号，负一表示退出
 * @return 帧函数执行成功返回一，失败返回零
 */
EXPORT int garden_frame(float dt, float x, float y, int key) {
    if (!frame) return 0;
    PyEval_RestoreThread(owner);
    PyObject *result = PyObject_CallFunction(frame, "fffi", dt, x, y, key);
    int ok = result ? 1 : failure();
    Py_XDECREF(result);
    PyEval_SaveThread();
    return ok;
}

/** 清除脚本持有的引用并关闭本端解释器 */
EXPORT void garden_stop(void) {
    if (!owner) return;
    PyEval_RestoreThread(owner);
    owner_id = 0;
    Py_CLEAR(event_handler);
    Py_CLEAR(frame);
    owner = NULL;
    Py_FinalizeEx();
    dispatch = NULL;
    entities = NULL;
}
