# -*- coding: utf-8 -*-
"""服务端关卡组件"""
import pvz.engine
import pvz.net
import pvz.serverlevel
from mod.common.component.game import GameServices
from mod.common import entities as native
from mod.server.entityRuntime import EntityCommand


class GameComponentServer(GameServices):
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
        from mod.common.entities import HURT_CD
        if type(cdTime) is not int or not 0 <= cdTime <= 2147483647:
            return False
        pvz.engine.EntityCommand(HURT_CD, 0, cdTime)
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
        from mod.common.entities import DAY
        return int(pvz.engine.EntityCommand(DAY)[0])

    def GetBattleResult(self):
        """
        获取 C# 已确认的本局结算结果
        :return: 胜利为 won，失败为 lost，尚未结算时返回 None
        :rtype: str|None
        """
        return pvz.serverlevel.GetBattleResult()

    def GetCardList(self):
        """
        获取本局携带的植物卡片，调试场景返回全部已注册卡片
        :return: 按卡栏顺序排列的实体标识符列表
        :rtype: list[str]
        """
        return pvz.serverlevel.GetCardList()

    def GetEntityConfig(self, identifier):
        """
        读取实体的行为定义
        :param identifier: 实体标识符，例如 core:pea
        :type identifier: str
        :return: 行为定义字典，未找到返回 None
        :rtype: dict|None
        """
        return pvz.serverlevel.GetEntityConfig(identifier)

    def BeginLevel(self, world):
        """
        切换当前对局并重置逻辑时钟
        :param world: 新建的关卡对局
        :type world: Battle
        :return: 无返回值
        :rtype: None
        """
        pvz.net.PostPacket(True, ["screen", False])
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
        pvz.net.PostPacket(True, ["screen", True])
        if first:
            from mod.common.entities import LOADED
            pvz.engine.EntityCommand(LOADED)
        self._engine.notify("core:level_started", world=self._engine.world)
        data = {"levelId": self._engine.level_id}
        self._engine.engine_event("Server", "LevelModLoadedEvent", data)
        pvz.net.PostPacket(True, ["native", "LevelModLoadedEvent", data])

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
        return EntityCommand(native.IS_ENTITY_ALIVE, entityId)

    def DestroyEntity(self, entityId):
        """
        直接销毁实体，释放行为和占用的格子，触发移除事件，不触发死亡事件
        :param entityId: 植物、敌人或抛射物的实例 ID
        :type entityId: int|str
        :return: 移除成功返回 True，实体无效、已死亡或正在变更血量时返回 False
        :rtype: bool
        """
        return EntityCommand(native.DESTROY_ENTITY, entityId)

    def KillEntity(self, entityId):
        """
        将生命值设为零，先触发死亡事件再移除实体，可在血量变更前事件中取消
        :param entityId: 具有生命值的实体实例 ID
        :type entityId: int|str
        :return: 击杀成功返回 True，无效、没有血量、正在变更血量或被取消时返回 False
        :rtype: bool
        """
        return EntityCommand(native.KILL_ENTITY, entityId)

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

    def GetEntityDamage(self, entityId, targetEntityId=None):
        """
        获取基础直接攻击力，不含抛射物和技能伤害
        :param entityId: 中心实体实例 ID
        :type entityId: int|str
        :param targetEntityId: 可选的目标实体 ID
        :type targetEntityId: int|str|None
        :return: 基础攻击力
        :rtype: float
        """
        return float(pvz.serverlevel.GetEntityDamage(entityId, targetEntityId))
