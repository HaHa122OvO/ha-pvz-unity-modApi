# -*- coding: utf-8 -*-
"""关卡和实体组件工厂"""
import _unity
from . import entities as native
from . import actor
from .services import ServerServices, ClientServices, EntityType
from .bridge import Call
from mod.client.drawing import Drawing, ShapeType, TextBoard
from .unity import CustomAudioComponent, InputComponent, LogComponent, UIComponent


class _LanguageComponent:
    """两端共用的资源包语言查询"""

    def GetChinese(self, key):
        """
        读取已加载资源包的 zh_CN.lang 译文
        :param key: 语言键，例如 entity.core:pea.name
        :type key: str
        :return: 合并后的中文文本，找不到时返回原键
        :rtype: str
        """
        return Call("GetChinese", key)


class PlantComponent:
    """查询及发放本机存档中的植物卡"""

    def UnlockPlant(self, identifier):
        """
        永久解锁已注册的植物，不修改本局卡组
        :param identifier: 植物标识符
        :type identifier: str
        :return: 本次新解锁返回 True，已经可用或无效时返回 False
        :rtype: bool
        """
        from .entities import UNLOCK_PLANT
        return self._Query(UNLOCK_PLANT, identifier)

    def IsPlantUnlocked(self, identifier):
        """
        检查已加载的植物卡是否可以在选卡时使用
        :param identifier: 植物标识符
        :type identifier: str
        :return: 已解锁返回 True，未解锁或不存在返回 False
        :rtype: bool
        """
        from .entities import IS_PLANT_UNLOCKED
        return self._Query(IS_PLANT_UNLOCKED, identifier)

    @staticmethod
    def _Query(operation, identifier):
        """
        将植物标识符转换为宿主类型编号
        :param operation: 宿主中对应的命令编号
        :type operation: int
        :param identifier: 已注册的植物标识符，例如 core:pea
        :type identifier: str
        :return: 解锁或查询是否成功，类型不存在时返回 False
        :rtype: bool
        """
        if not isinstance(identifier, str):
            return False
        try:
            typeId = _unity.GetEntityTypeId(identifier)
        except ValueError:
            return False
        return bool(_unity.entity(operation, typeId)[0])

    def GetUnlockedPlants(self):
        """
        获取所有已加载且可用的植物卡，包含未携带的植物
        :return: 按选卡顺序排列的植物标识符列表
        :rtype: list[str]
        """
        from .entities import UNLOCKED_PLANTS
        plants = []
        while True:
            page = _unity.entity(UNLOCKED_PLANTS, len(plants))
            plants.extend(_unity.GetEntityIdentifier(str(int(i))) for i in page)
            if len(page) < 8:
                return plants


class GameComponent(_LanguageComponent, ServerServices):
    """访问当前关卡的阳光和逻辑帧数"""

    def __init__(self, engine):
        """
        关联当前关卡的模组引擎
        :param engine: 当前模组引擎
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self._engine = engine

    def SetHurtCD(self, cdTime):
        """
        设置受击保护时间，保护期内只结算超出上次伤害的部分
        :param cdTime: 逻辑帧数，零表示取消保护时间
        :type cdTime: int
        :return: 设置成功返回 True
        :rtype: bool
        """
        from .entities import HURT_CD
        if type(cdTime) is not int or not 0 <= cdTime <= 2147483647:
            return False
        _unity.entity(HURT_CD, 0, cdTime)
        return True

    def GetSun(self):
        """
        获取当前可用的阳光数量
        :return: 阳光余额
        :rtype: int
        """
        return self._engine.native.GetSun()

    def SetSun(self, amount):
        """
        设置当前阳光数量
        :param amount: 阳光总数，去掉小数部分，负值按 0 处理
        :type amount: int|float
        :return: 无返回值
        :rtype: None
        """
        self._engine.native.SetSun(amount)

    def DropSun(self, x, y, amount, targetY):
        """
        在关卡中生成一颗可收集的阳光
        :param x: 生成位置的横坐标
        :type x: int|float
        :param y: 生成位置的纵坐标
        :type y: int|float
        :param amount: 收集后增加的阳光数量
        :type amount: int
        :param targetY: 阳光落点的纵坐标，向下为正
        :type targetY: int|float
        :return: 无返回值
        :rtype: None
        """
        self._engine.world.DropSun(x, y, amount, targetY)

    def GetTick(self):
        """
        获取本局已执行的逻辑帧数
        :return: 从 0 开始计数，每游戏秒增加 30，重开归零
        :rtype: int
        """
        return self._engine.tick_count

    def GetDay(self):
        """
        读取白天冒险关卡序号
        :return: 从 1 起算，直接进入测试场景时为 0
        :rtype: int
        """
        from .entities import DAY
        return int(_unity.entity(DAY)[0])

    def GetBattleResult(self):
        """
        获取 C# 已确认的本局结算结果
        :return: 胜利为 won，失败为 lost，尚未结算时返回 None
        :rtype: str|None
        """
        return Call("GetBattleResult")

    def GetCardList(self):
        """
        获取本局携带的植物卡片，调试场景返回全部已注册卡片
        :return: 按卡栏顺序排列的实体标识符列表
        :rtype: list[str]
        """
        return _unity.GetCardList()

    def GetEntityConfig(self, identifier):
        """
        读取实体的行为定义
        :param identifier: 实体标识符，例如 core:pea
        :type identifier: str
        :return: 行为定义字典，未找到返回 None
        :rtype: dict|None
        """
        return _unity.GetEntityConfig(identifier)

    def BeginLevel(self, world):
        """
        切换当前对局并重置逻辑时钟
        :param world: 新建的关卡对局
        :type world: Battle
        :return: 无返回值
        :rtype: None
        """
        Call("PostPacket", True, ["screen", False])
        self._engine.native.Reset()
        if self._engine.world is not None:
            self._engine.world.entities.clear()
        self._engine.world = world
        self._engine.tick_count = 0
        self._engine.accumulator = 0.0

    def LevelReady(self, first):
        """
        通知模组对局数据已经就绪
        :param first: 是否为加载脚本后的第一局
        :type first: bool
        :return: 无返回值
        :rtype: None
        """
        Call("PostPacket", True, ["screen", True])
        if first:
            from .entities import LOADED
            _unity.entity(LOADED)
        self._engine.notify("core:level_started", world=self._engine.world)
        data = {"levelId": self._engine.level_id}
        self._engine.engine_event("Server", "LevelModLoadedEvent", data)
        Call("PostPacket", True, ["native", "LevelModLoadedEvent", data])

    def Notify(self, name, **args):
        """
        发送服务端战斗事件
        :param name: 事件名，例如 core:hit
        :type name: str
        :param args: 事件字段
        :type args: dict
        :return: 各监听器处理后的事件字典
        :rtype: dict
        """
        return self._engine.notify(name, **args)


    def AddSun(self, amount):
        """
        在 C# 中增减阳光，余额最低为零
        :param amount: 增量，允许负数
        :type amount: int
        :return: 操作后的余额
        :rtype: int
        """
        return self._engine.native.AddSun(amount)

    def IsEntityAlive(self, entityId):
        """
        查询本局实体是否存活，血量归零后立即视为死亡
        :param entityId: 实体实例 ID，支持整数和数字字符串
        :type entityId: int|str
        :return: 存活的植物、敌人或在场的抛射物返回 True，无效或已移除时返回 False
        :rtype: bool
        """
        return native.EntityCommand(native.IS_ENTITY_ALIVE, entityId)

    def DestroyEntity(self, entityId):
        """
        直接销毁实体，释放行为和占用的格子，触发移除事件，不触发死亡事件
        :param entityId: 植物、敌人或抛射物的实例 ID
        :type entityId: int|str
        :return: 移除成功返回 True，实体无效、已死亡或正在变更血量时返回 False
        :rtype: bool
        """
        return native.EntityCommand(native.DESTROY_ENTITY, entityId)

    def KillEntity(self, entityId):
        """
        将生命值设为零，先触发死亡事件再移除实体，可在血量变更前事件中取消
        :param entityId: 具有生命值的实体实例 ID
        :type entityId: int|str
        :return: 击杀成功返回 True，无效、没有血量、正在变更血量或被取消时返回 False
        :rtype: bool
        """
        return native.EntityCommand(native.KILL_ENTITY, entityId)

    def GetPythonBehaviors(self, identifier):
        """
        查询 C# 返回的 Python 行为配置，已按优先级排序
        :param identifier: 实体类型标识符，例如 core:flower
        :type identifier: str
        :return: 配置列表的独立副本，未配置时返回空列表
        :rtype: list[dict]
        """
        return self._engine.native.GetPythonBehaviors(identifier)

    def GetEntityRuntime(self):
        """
        获取内置关卡用于同步实体的运行时
        :return: 本局实体运行时
        :rtype: EntityRuntime
        """
        return self._engine.native


class AttrType:
    """当前支持的实体属性类型"""

    HEALTH = 0


class EngineEnum:
    """游戏引擎支持的枚举类型"""

    AttrType = AttrType
    EntityType = EntityType
    ShapeType = ShapeType


class EntityComponent:
    """访问创建组件时所在对局的实体数据"""

    def __init__(self, world, entity_id):
        """
        记录实体所属对局和实例 ID
        :param world: 实体所在的对局
        :type world: Battle
        :param entity_id: 本局实体实例的整数 ID
        :type entity_id: int
        :return: 无返回值
        :rtype: None
        """
        self.world = world
        self.entity_id = int(entity_id)

    def Fire(self, identifier, direction="right"):
        """
        通过 C# 发射同一行的弹体
        :param identifier: 弹体标识符
        :type identifier: str
        :param direction: left 或 right
        :type direction: str
        :return: 弹体 ID，来源实体失效时返回 None
        :rtype: int|None
        """
        unit = self.world.entities.get(self.entity_id) if self.world else None
        if unit is None:
            return None
        result = self.world.runtime.Fire(unit.id, identifier, direction)
        if not result[0]:
            return None
        shot = self.world.AttachShot(unit, *result)
        return shot.id if shot and shot.id in self.world.entities else None

    def GetAttrValue(self, attrType):
        """
        获取实体当前的属性值
        :param attrType: 属性枚举，目前支持 AttrType.HEALTH
        :type attrType: int
        :return: 属性值，实体或属性不存在时返回 None
        :rtype: int|float|None
        """
        entity = self.world.entities.get(self.entity_id) if self.world else None
        if entity is None or attrType != AttrType.HEALTH:
            return None
        return entity.components.get("ha:health", {}).get("value")

    def GetAttrMaxValue(self, attrType):
        """
        获取实体属性的最大值
        :param attrType: 属性枚举，目前支持 AttrType.HEALTH
        :type attrType: int
        :return: 属性上限，实体或属性不存在时返回 None
        :rtype: int|float|None
        """
        if self.GetAttrValue(attrType) is None:
            return None
        return self.world.entities[self.entity_id].max_hp

    def ImmuneDamage(self, immune):
        """
        设置实例的伤害免疫状态，不影响脚本直接设置生命值
        :param immune: 是否免疫伤害
        :type immune: bool
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("ImmuneDamage", self.entity_id, immune)

    def Hurt(self, damage, cause, attackerId=None, childAttackerId=None, knocked=False, customTag=""):
        """
        请求 C# 进行一次带来源的伤害结算
        :param damage: 原始伤害值
        :type damage: int|float
        :param cause: 伤害类型
        :type cause: str
        :param attackerId: 攻击者 ID
        :type attackerId: int|str|None
        :param childAttackerId: 弹体 ID
        :type childAttackerId: int|str|None
        :param knocked: 预留的击退参数，当前棋盘没有击退物理
        :type knocked: bool
        :param customTag: 在伤害与死亡事件中透传的自定义标签
        :type customTag: str
        :return: 实际扣血时为 True
        :rtype: bool
        """
        import json
        from math import isfinite
        before = self.GetAttrValue(AttrType.HEALTH)
        if before is None or not isfinite(damage) or damage < 0:
            return False
        unit = self.world.entities[self.entity_id]
        hp = _unity.Hurt(json.dumps(dict(entityId=self.entity_id, damage=damage, cause=cause,
            attackerId=int(attackerId or -1), childId=int(childAttackerId or -1), customTag=customTag)))
        if hp >= before:
            return False
        unit.flash = .1
        return True

    def SetAttrMaxValue(self, attrType, value):
        """
        修改本实例血量上限，必要时同时降低当前生命值
        :param attrType: 属性类型，目前仅支持 HEALTH
        :type attrType: int
        :param value: 新上限
        :type value: int|float
        :return: 被监听器取消或参数无效时返回 False
        :rtype: bool
        """
        from .entities import MAX_HEALTH
        if self.GetAttrValue(attrType) is None:
            return False
        unit = self.world.entities[self.entity_id]
        if not _unity.entity(MAX_HEALTH, unit.id, value)[0]:
            return False
        unit.max_hp = value
        return True

    def SetAttrValue(self, attrType, value):
        """
        设置实体当前血量，最高为血量上限，降至零时移除实体
        :param attrType: 属性枚举，目前支持 AttrType.HEALTH
        :type attrType: int
        :param value: 要设置的当前值
        :type value: int|float
        :return: 设置成功返回 True，实体或属性不存在时返回 False
        :rtype: bool
        """
        limit = self.GetAttrMaxValue(attrType)
        if limit is None:
            return False
        entity = self.world.entities[self.entity_id]
        from math import isfinite
        if not isfinite(value):
            return False
        hp = self.world.runtime.SetHealth(entity.id, value)
        return hp == max(0, min(limit, value))


class ComponentFactory:
    """服务端逻辑组件工厂"""

    def __init__(self, engine):
        """
        初始化服务端组件工厂
        :param engine: 当前模组运行时
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self._engine = engine
        self._log = LogComponent()

    def CreateLog(self, levelId):
        """
        获取服务端日志组件
        :param levelId: 当前关卡 ID
        :type levelId: str
        :return: 日志组件，关卡不匹配时返回 None
        :rtype: LogComponent|None
        """
        return self._log if levelId == self._engine.level_id else None

    def CreateGame(self, levelId):
        """
        创建服务端游戏组件
        :param levelId: 关卡 ID、本地玩家 ID 或服务端实体 ID
        :type levelId: int|str
        :return: 服务端游戏组件，ID 无效时返回 None
        :rtype: GameComponent|None
        """
        if levelId == self._engine.level_id or Call("GameOwner", levelId, False):
            return GameComponent(self._engine)
        return None

    def CreatePos(self, entityId):
        """
        创建二维位置组件，支持 GetRow、GetPos 和 SetPos
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 服务端二维位置组件，可查询行号和坐标，也可以移动实体
        :rtype: ServerPosition
        """
        return actor.ServerPosition(entityId)

    def CreateEngineType(self, entityId):
        """
        创建实体类型查询组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 可调用 GetEngineTypeStr 的实体类型组件
        :rtype: Actor
        """
        return actor.Actor(entityId)

    def CreateEntityEvent(self, entityId):
        """
        创建组件管理接口，修改仅影响当前实体实例
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 可增删和查询当前实体生效组件的管理组件
        :rtype: EntityEvent
        """
        return actor.EntityEvent(entityId)

    def CreateControlAi(self, entityId):
        """
        创建原生 AI 控制组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 用于查询、暂停或恢复原生 AI 的组件
        :rtype: ControlAi
        """
        return actor.ControlAi(entityId)

    def CreateTag(self, entityId):
        """
        创建标签组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 用于添加、查询和移除实体标签的组件
        :rtype: Tags
        """
        return actor.Tags(entityId)

    def CreateExtraData(self, entityId):
        """
        创建实体或关卡的额外数据组件
        :param entityId: 实体实例 ID 或通过 GetLevelId() 获取的关卡 ID
        :type entityId: int|str
        :return: 管理实例或关卡自定义数据的组件
        :rtype: ExtraData
        """
        return actor.ExtraData(entityId)

    def CreatePlant(self, levelId):
        """
        创建管理植物解锁的服务端组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 植物组件，关卡 ID 不匹配时返回 None
        :rtype: PlantComponent|None
        """
        return PlantComponent() if levelId == self._engine.level_id else None

    def CreateHurt(self, entityId):
        """
        创建受伤组件
        :param entityId: 被攻击实体的 ID
        :type entityId: int|str
        :return: 支持 Hurt 的组件
        :rtype: EntityComponent
        """
        return EntityComponent(self._engine.world, entityId)

    def CreateAttr(self, entityId):
        """
        根据实体 ID 创建属性组件
        :param entityId: 本局实体实例的整数 ID
        :type entityId: int
        :return: 可获取和设置当前血量的属性组件
        :rtype: EntityComponent
        """
        return EntityComponent(self._engine.world, entityId)

    def CreateProjectile(self, entityId):
        """
        创建绑定发射者的抛射物组件
        :param entityId: 发射者的实例 ID
        :type entityId: int
        :return: 可调用 Fire 的组件
        :rtype: EntityComponent
        """
        return EntityComponent(self._engine.world, entityId)

    def CreateComponent(self, entityId, identifier):
        """
        获取实体的组件数据
        :param entityId: 本局实体实例的整数 ID
        :type entityId: int
        :param identifier: 带命名空间的组件标识符，例如 ha:health
        :type identifier: str
        :return: 该实例的组件字典，实体或组件不存在时返回 None
        :rtype: dict|None
        """
        return self._engine.GetComponent(entityId, identifier)


class ClientGameComponent(_LanguageComponent, ClientServices):
    """访问客户端资源定义"""

    def __init__(self, engine):
        """
        关联当前资源包
        :param engine: 当前模组运行时
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self._engine = engine

    def GetClientEntityConfig(self, identifier):
        """
        读取实体的显示定义，display_name 和 description 来自当前资源包语言表
        :param identifier: 实体标识符
        :type identifier: str
        :return: 包含贴图路径和动画定义的字典，未找到返回 None
        :rtype: dict|None
        """
        return _unity.GetClientEntityConfig(identifier)


class QueryVariableComponent:
    """客户端渲染变量，注册表由本关共享，每个实体独立保存数值"""

    def __init__(self, slots, entityId):
        """
        绑定注册表和实例
        :param slots: 已注册的变量名与原生槽位
        :type slots: dict
        :param entityId: 实例编号，零代表关卡
        :type entityId: int
        :return: 无返回值
        :rtype: None
        """
        self.slots = slots
        self.entityId = entityId

    def Register(self, variableName, defaultValue):
        """
        以关卡组件注册 query.mod. 变量，同名注册保留首个默认值
        :param variableName: 渲染变量名
        :type variableName: str
        :param defaultValue: 默认数值
        :type defaultValue: float
        :return: 是否注册成功
        :rtype: bool
        """
        from mod.client.screen import NativeUI
        from math import isfinite
        if self.entityId or not isinstance(variableName, str) or not isfinite(defaultValue):
            return False
        slot = NativeUI(9, name=variableName, value=float(defaultValue))
        if slot:
            self.slots[variableName] = slot
        return bool(slot)

    def Set(self, variableName, value):
        """
        设置本实体的变量
        :param variableName: 已注册变量名
        :type variableName: str
        :param value: 新数值
        :type value: float
        :return: 是否设置成功
        :rtype: bool
        """
        from .entities import QUERY
        slot = self.slots.get(variableName)
        return bool(slot and self.entityId and _unity.entity(QUERY, self.entityId, slot, 1, value))

    def Get(self, variableName):
        """
        获取变量当前值，未设置时返回注册默认值
        :param variableName: 变量名
        :type variableName: str
        :return: 数值，未注册或实体不存在时为 None
        :rtype: float|None
        """
        from .entities import QUERY
        slot = self.slots.get(variableName)
        result = slot and _unity.entity(QUERY, self.entityId, slot)
        return result[0] if result else None


class ClientComponentFactory:
    """只创建客户端表现组件"""

    def __init__(self, engine):
        """
        初始化组件工厂
        :param engine: 当前模组引擎
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self._engine = engine
        self._ui = UIComponent()
        self._audio = CustomAudioComponent()
        self._log = LogComponent()
        self._input = InputComponent()
        self._querySlots = {}

    def CreateQueryVariable(self, entityId):
        """
        创建客户端渲染变量组件
        :param entityId: 注册时传关卡 ID，读取或设置时传实体 ID
        :type entityId: int|str
        :return: 渲染变量组件
        :rtype: QueryVariableComponent
        """
        uid = 0 if entityId == self._engine.level_id else int(entityId)
        return QueryVariableComponent(self._querySlots, uid)

    def CreatePos(self, entityId):
        """
        创建只读二维位置组件
        :param entityId: 当前可见的实体 ID，传入本地玩家 ID 时获取指针坐标
        :type entityId: int|str
        :return: 客户端只读位置组件，可获取实体的行号和二维坐标
        :rtype: Position
        """
        return actor.Position(entityId, True)

    def CreateEngineType(self, entityId):
        """
        创建当前客户端实体的类型查询组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 可调用 GetEngineTypeStr 的实体类型组件
        :rtype: Actor
        """
        return actor.Actor(entityId, True)

    def CreateConfigClient(self, levelId):
        """
        获取本地存档配置和全局配置组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 本机配置组件，关卡 ID 不匹配时返回 None
        :rtype: ConfigClient|None
        """
        return actor.ConfigClient() if levelId == self._engine.level_id else None

    def CreateTextBoard(self, levelId):
        """
        获取可绑定到实体的二维文字面板组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 文字面板组件，关卡 ID 不匹配时返回 None
        :rtype: TextBoard|None
        """
        return TextBoard() if levelId == self._engine.level_id else None

    def CreateDrawing(self, levelId):
        """
        获取当前关卡的二维绘图组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 二维绘图组件，关卡 ID 不匹配时返回 None
        :rtype: Drawing|None
        """
        return Drawing() if levelId == self._engine.level_id else None

    def CreateUI(self, levelId):
        """
        获取当前关卡的 Unity 画布组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 画布组件，关卡 ID 不匹配时返回 None
        :rtype: UIComponent|None
        """
        return self._ui if levelId == self._engine.level_id else None

    def CreateCustomAudio(self, levelId):
        """
        获取当前关卡的 Unity 音频组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 音频组件，关卡 ID 不匹配时返回 None
        :rtype: CustomAudioComponent|None
        """
        return self._audio if levelId == self._engine.level_id else None

    def CreateLog(self, levelId):
        """
        获取当前关卡的 Unity 日志组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 日志组件，关卡 ID 不匹配时返回 None
        :rtype: LogComponent|None
        """
        return self._log if levelId == self._engine.level_id else None

    def CreateInput(self, levelId):
        """
        获取当前关卡的 Unity 输入组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 输入组件，关卡 ID 不匹配时返回 None
        :rtype: InputComponent|None
        """
        return self._input if levelId == self._engine.level_id else None

    def CreateGame(self, levelId):
        """
        创建客户端游戏组件
        :param levelId: 关卡 ID、本地玩家 ID 或客户端可见的实体 ID
        :type levelId: int|str
        :return: 客户端游戏组件，ID 无效时返回 None
        :rtype: ClientGameComponent|None
        """
        if levelId == self._engine.level_id or Call("GameOwner", levelId, True):
            return ClientGameComponent(self._engine)
        return None
