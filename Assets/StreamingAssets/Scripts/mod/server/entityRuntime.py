# -*- coding: utf-8 -*-
"""将服务端实体实例和自定义行为绑定到 C# 战斗宿主"""
import pvz.engine
import pvz.serverlevel
from pathlib import Path
from mod.common.entities import (
    ADD_SUN, ANNOUNCE, BOARD, BUY, DAMAGE, FIRE, GET_SUN, PLANT,
    RESET, ROWS, SET_HEALTH, SET_SUN, SPAWN, STEP, VICTIM,
)
from .gamePlay.AI.customGoal import CustomGoal
from .gamePlay.AI.customGoalMgr import Goals

DIRECTIONS = {"right": 1, "left": -1}


def EntityCommand(operation, entityId):
    """
    将引擎事件的数字字符串或整数转换为原生桥接需要的 C int，返回宿主的布尔结果
    :param operation: 宿主中对应的命令编号
    :type operation: int
    :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
    :type entityId: int|str
    :return: 宿主执行结果，实体 ID 无效时返回 False
    :rtype: bool
    """
    if isinstance(entityId, str) and len(entityId) <= 10 and entityId.isascii() and entityId.isdecimal():
        entityId = int(entityId)
    if type(entityId) is not int:
        return False
    try:
        return bool(pvz.engine.EntityCommand(operation, entityId)[0])
    except OverflowError:
        return False


class EntityRuntime:
    """维护实体类型与脚本行为的对应关系"""

    def __init__(self, engine):
        """
        初始化当前引擎的行为表
        :param engine: 模组运行时
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self.engine = engine
        self.goals = {}
        self.specs = {}

    def GetPythonBehaviors(self, identifier):
        """
        获取 C# 已校验并按优先级排序的行为配置副本
        :param identifier: 实体类型标识符，例如 core:flower
        :type identifier: str
        :return: 行为字典列表，类型不存在或未配置行为时返回空列表
        :rtype: list[dict]
        """
        return pvz.serverlevel.GetPythonBehaviors(identifier)

    def BindBehaviors(self):
        """
        在所属行为包中导入并检查行为类
        :return: 无返回值
        :rtype: None
        """
        for group in pvz.serverlevel.GetBehaviorBindings():
            folder = Path(group["folder"])
            name = group["identifier"]
            specs = []
            with self.engine.scope(folder):
                for entry in group["behaviors"]:
                    path = entry["module_path"] + "." + entry["class_name"]
                    cls = self.engine.loader.resolve(folder, path)
                    if not isinstance(cls, type) or not issubclass(cls, CustomGoal):
                        raise TypeError(f"{name} / {path} 必须继承 GetCustomGoalCls()")
                    specs.append((entry["priority"], frozenset(entry["control_flags"]), cls, entry["arg_dict"]))
            self.specs[name] = folder, specs

    def Attach(self, unit):
        """
        创建本实体独立的行为实例
        :param unit: 已加入本局的实体
        :type unit: SimpleNamespace
        :return: 无返回值
        :rtype: None
        """
        if unit.name in self.specs:
            folder, specs = self.specs[unit.name]
            self.goals[unit.id] = Goals(self.engine, folder, unit.id, specs)

    def GetEntityIdentifier(self, typeId):
        """
        从宿主查询类型编号对应的标识符
        :param typeId: 类型编号
        :type typeId: int
        :return: 实体类型标识符
        :rtype: str
        """
        return pvz.serverlevel.GetEntityIdentifier(typeId)

    def Detach(self, entityId):
        """
        宿主移除实体后释放对应的脚本行为
        :param entityId: 实体实例 ID
        :type entityId: int
        :return: 无返回值
        :rtype: None
        """
        goals = self.goals.pop(entityId, None)
        if goals:
            goals.Close()

    def Reset(self):
        """
        释放上一局的行为和战斗状态，保留已加载的类型定义
        :return: 无返回值
        :rtype: None
        """
        for goals in tuple(self.goals.values()):
            goals.Close()
        self.goals.clear()
        pvz.engine.EntityCommand(RESET)

    def Step(self, unit, dt):
        """
        更新行为，将控制权提交给 C# 并同步实体表现
        :param unit: 实体实例
        :type unit: SimpleNamespace
        :param dt: 逻辑步长，单位秒
        :type dt: float
        :return: 动作与参数，实体已被脚本移除时返回 None
        :rtype: tuple|None
        """
        goals = self.goals.get(unit.id)
        flags = goals.Update() if goals else 0
        if unit.id not in self.engine.world.entities:
            return None
        unit.x, unit.attack, landing, action, a, b, c, d = pvz.engine.EntityCommand(STEP, unit.id, dt, flags)
        # C# 派发攻击或命中事件时，监听器可能已销毁当前实体
        if unit.id not in self.engine.world.entities:
            return None
        if unit.kind == "enemy":
            unit.jump = d
            unit.bite = c
        if landing >= 0:
            unit.landing = landing
        return action, int(a), b, c, d

    def Spawn(self, identifier, row, x, direction):
        """
        在 C# 创建实体并返回实例 ID
        :param identifier: 实体类型标识符
        :type identifier: str
        :param row: 从零开始的行号
        :type row: int
        :param x: 画布横坐标
        :type x: float
        :param direction: 行进方向，1 向右，-1 向左
        :type direction: int
        :return: 新实体 ID
        :rtype: int
        """
        return int(pvz.engine.EntityCommand(SPAWN, pvz.serverlevel.GetEntityTypeId(identifier), row, x, direction)[0])

    def Fire(self, entityId, identifier, direction):
        """
        从已有实体发射指定类型的弹体
        :param entityId: 本局实体 ID
        :type entityId: int
        :param identifier: 实体类型标识符
        :type identifier: str
        :param direction: 发射朝向 left 或 right
        :type direction: str
        :return: 弹体 ID、类型编号、横坐标和方向
        :rtype: tuple
        """
        return pvz.engine.EntityCommand(FIRE, entityId, pvz.serverlevel.GetEntityTypeId(identifier), DIRECTIONS[direction])[4:]

    def Purchase(self, identifier, time, commit):
        """
        查询或提交种植操作，返回是否允许和冷却结束时刻
        :param identifier: 实体类型标识符
        :type identifier: str
        :param time: 战斗时间，单位秒
        :type time: float
        :param commit: 是否实际扣费并进入冷却
        :type commit: bool
        :return: 是否可购买和冷却结束时刻
        :rtype: tuple[bool, float]
        """
        ok, ready, _ = pvz.engine.EntityCommand(BUY, pvz.serverlevel.GetEntityTypeId(identifier), time, commit)
        return bool(ok), ready

    def GetVictims(self, count):
        """
        获取范围伤害的目标 ID 快照
        :param count: 受影响的实体数量
        :type count: int
        :return: 受击实体的 ID 列表
        :rtype: list[int]
        """
        return [int(pvz.engine.EntityCommand(VICTIM, i)[0]) for i in range(count)]

    def Announce(self, entityId):
        """
        通知宿主该实体已经可以通过组件工厂访问
        :param entityId: 新实体实例 ID
        :type entityId: int
        :return: 无返回值
        :rtype: None
        """
        pvz.engine.EntityCommand(ANNOUNCE, entityId)

    def Board(self, key, x, y, time):
        """
        提交原生种子栏与铲子输入
        :param key: 操作编号
        :type key: int
        :param x: 画布横坐标
        :type x: float
        :param y: 画布纵坐标
        :type y: float
        :param time: 对局秒数
        :type time: float
        :return: 实体变动编号、类型、行、列和横坐标
        :rtype: tuple
        """
        return pvz.engine.EntityCommand(BOARD, key, x, y, time)

    def Place(self, name, row, col, time, paid):
        """
        由 C# 检查格子、派发事件并创建植物
        :param name: 植物标识符
        :type name: str
        :param row: 行号
        :type row: int
        :param col: 列号
        :type col: int
        :param time: 对局秒数
        :type time: float
        :param paid: 是否消耗阳光和冷却
        :type paid: bool
        :return: 对应原生实体的变动数据
        :rtype: tuple
        """
        return pvz.engine.EntityCommand(PLANT, pvz.serverlevel.GetEntityTypeId(name), row, col, time, paid)

    def SetRows(self, rows):
        """
        同步关卡可用行
        :param rows: 行号列表
        :type rows: list[int]
        :return: 无返回值
        :rtype: None
        """
        pvz.engine.EntityCommand(ROWS, sum(1 << row for row in set(rows)))

    def Damage(self, entityId, amount, sourceId):
        """
        在 C# 扣除伤害，返回剩余生命值
        :param entityId: 本局实体 ID
        :type entityId: int
        :param sourceId: 伤害源实例 ID
        :type sourceId: int
        :param amount: 事件回调后的伤害值
        :type amount: int|float
        :return: 扣除伤害后的生命值
        :rtype: float
        """
        return pvz.engine.EntityCommand(DAMAGE, entityId, amount, sourceId)[0]

    def SetHealth(self, entityId, value):
        """
        在 C# 设置生命值，返回实际结果
        :param entityId: 本局实体 ID
        :type entityId: int
        :param value: 目标生命值
        :type value: int|float
        :return: 实际生命值
        :rtype: float
        """
        return pvz.engine.EntityCommand(SET_HEALTH, entityId, value)[0]

    def GetSun(self):
        """
        读取 C# 保存的阳光余额
        :return: 当前阳光余额
        :rtype: int
        """
        return int(pvz.engine.EntityCommand(GET_SUN)[0])

    def SetSun(self, amount):
        """
        设置 C# 保存的阳光余额
        :param amount: 阳光数量或增量
        :type amount: int
        :return: 无返回值
        :rtype: None
        """
        pvz.engine.EntityCommand(SET_SUN, 0, int(amount))

    def AddSun(self, amount):
        """
        增减阳光，返回新的余额
        :param amount: 阳光数量或增量
        :type amount: int
        :return: 新的阳光余额
        :rtype: int
        """
        return int(pvz.engine.EntityCommand(ADD_SUN, 0, int(amount))[0])
