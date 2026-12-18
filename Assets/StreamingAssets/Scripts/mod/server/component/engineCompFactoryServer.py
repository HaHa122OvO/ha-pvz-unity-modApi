# -*- coding: utf-8 -*-
"""服务端组件工厂"""
import pvz.engine
from .attrCompServer import AttrCompServer
from .controlAiCompServer import ControlAiCompServer
from .effectCompServer import EffectComponentServer
from .engineTypeCompServer import EngineTypeComponentServer
from .entityEventCompServer import EntityEventComponentServer
from .exDataCompServer import ExDataCompServer
from .gameCompServer import GameComponentServer
from .hurtCompServer import HurtCompServer
from .logCompServer import LogComponentServer
from .plantCompServer import PlantComponentServer
from .playerCompServer import PlayerCompServer
from .posCompServer import PosComponentServer
from .projectileCompServer import ProjectileComponentServer
from .tagCompServer import TagComponentServer


class EngineCompFactoryServer:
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
        self._log = LogComponentServer()

    def CreateEffect(self, entityId):
        """
        创建实体状态效果组件
        :param entityId: 实体 ID
        :type entityId: str|int
        :return: 本端的状态效果组件
        :rtype: EffectComponentServer
        """
        return EffectComponentServer(entityId)

    def CreatePlayer(self, playerId):
        """
        创建玩家或生物的碰撞检测组件
        :param playerId: 玩家或当前端可以访问的生物 ID
        :type playerId: str|int
        :return: 当前进程的碰撞检测组件
        :rtype: PlayerCompServer
        """
        return PlayerCompServer(playerId)

    def CreateLog(self, levelId):
        """
        获取服务端日志组件
        :param levelId: 当前关卡 ID
        :type levelId: str
        :return: 日志组件，关卡不匹配时返回 None
        :rtype: LogComponentServer|None
        """
        return self._log if levelId == self._engine.level_id else None

    def CreateGame(self, levelId):
        """
        创建服务端游戏组件
        :param levelId: 关卡 ID、本地玩家 ID 或服务端实体 ID
        :type levelId: int|str
        :return: 服务端游戏组件，ID 无效时返回 None
        :rtype: GameComponentServer|None
        """
        if levelId == self._engine.level_id or pvz.engine.GameOwner(levelId, False):
            return GameComponentServer(self._engine)
        return None

    def CreatePos(self, entityId):
        """
        创建二维位置组件，支持 GetRow、GetPos 和 SetPos
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 服务端二维位置组件，可查询行号和坐标，也可以移动实体
        :rtype: PosComponentServer
        """
        return PosComponentServer(entityId)

    def CreateEngineType(self, entityId):
        """
        创建实体类型查询组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 可调用 GetEngineTypeStr 的实体类型组件
        :rtype: EngineTypeComponentServer
        """
        return EngineTypeComponentServer(entityId)

    def CreateEntityEvent(self, entityId):
        """
        创建组件管理接口，修改仅影响当前实体实例
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 可增删和查询当前实体生效组件的管理组件
        :rtype: EntityEventComponentServer
        """
        return EntityEventComponentServer(entityId)

    def CreateControlAi(self, entityId):
        """
        创建原生 AI 控制组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 用于查询、暂停或恢复原生 AI 的组件
        :rtype: ControlAiCompServer
        """
        return ControlAiCompServer(entityId)

    def CreateTag(self, entityId):
        """
        创建标签组件
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 用于添加、查询和移除实体标签的组件
        :rtype: TagComponentServer
        """
        return TagComponentServer(entityId)

    def CreateExtraData(self, entityId):
        """
        创建实体或关卡的额外数据组件
        :param entityId: 实体实例 ID 或通过 GetLevelId() 获取的关卡 ID
        :type entityId: int|str
        :return: 管理实例或关卡自定义数据的组件
        :rtype: ExDataCompServer
        """
        return ExDataCompServer(entityId)

    def CreatePlant(self, levelId):
        """
        创建管理植物解锁的服务端组件
        :param levelId: 通过 GetLevelId() 获取的关卡 ID
        :type levelId: str
        :return: 植物组件，关卡 ID 不匹配时返回 None
        :rtype: PlantComponentServer|None
        """
        return PlantComponentServer() if levelId == self._engine.level_id else None

    def CreateHurt(self, entityId):
        """
        创建受伤组件
        :param entityId: 被攻击实体的 ID
        :type entityId: int|str
        :return: 支持 Hurt 的组件
        :rtype: HurtCompServer
        """
        return HurtCompServer(self._engine.world, entityId)

    def CreateAttr(self, entityId):
        """
        根据实体 ID 创建属性组件
        :param entityId: 本局实体实例的整数 ID
        :type entityId: int
        :return: 可获取和设置当前血量的属性组件
        :rtype: AttrCompServer
        """
        return AttrCompServer(self._engine.world, entityId)

    def CreateProjectile(self, entityId):
        """
        创建绑定发射者的抛射物组件
        :param entityId: 发射者的实例 ID
        :type entityId: int
        :return: 可调用 Fire 的组件
        :rtype: ProjectileComponentServer
        """
        return ProjectileComponentServer(self._engine.world, entityId)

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
