# -*- coding: utf-8 -*-
"""关卡实体和战斗组件"""
import pvz.engine
from copy import deepcopy
from ..common.board import Center
from math import isfinite
from mod.common import entities as native
from types import SimpleNamespace
import mod.server.extraServerApi as serverApi


CompFactory = serverApi.GetEngineCompFactory()
levelId = serverApi.GetLevelId()
Config = CompFactory.CreateGame(levelId)

class Battle:
    """单局战斗的脚本实体、棋盘和行为"""

    def __init__(self, level, playSound):
        """
        按关卡配置初始化棋盘并挂接实体行为
        :param level: 关卡配置字典
        :type level: dict
        :param playSound: 下发音效事件的服务端函数
        :type playSound: Callable
        :return: 无返回值
        :rtype: None
        """
        self.PlaySound = playSound
        self.biteSound = 0
        self.speed = 1
        Config.BeginLevel(self)
        self.entities = {}
        self.grid = {}
        self.drops = []
        self.effects = []
        self.time = 0
        self.runtime = Config.GetEntityRuntime()
        self.runtime.SetRows(level.get("rows", list(range(5))))
        self.status = "ready"
        self.sun = level["sun"]
        self.next_sun = 4
        for name, row, col in level["plants"]:
            self.Plant("core:" + name, row, col)
        if "rows" not in level:
            self.DropSun(412, 232, 25, 232)
            self.DropSun(563, 425, 25, 425)

    def Create(self, identifier, row, x, entityId=None, direction=1, col=None):
        """
        创建指定类型的实体
        :param identifier: 带命名空间的实体标识符
        :type identifier: str
        :param row: 行号，从 0 到 4
        :type row: int
        :param x: 画布横坐标
        :type x: float
        :param entityId: 关联 C# 已创建的抛射物时传入实例 ID
        :type entityId: int|None
        :param direction: 行进方向，向右为 1，向左为 -1
        :type direction: int
        :param col: 原生植物所在列
        :type col: int|None
        :return: 实例，生成事件取消时返回 None
        :rtype: SimpleNamespace|None
        """
        if entityId is None:
            entityId = self.runtime.Spawn(identifier, row, x, direction)
        if not entityId:
            return None
        unit = self.AttachEntity(entityId, identifier, row, x, direction, col)
        self.runtime.Announce(unit.id)
        return unit

    def AttachEntity(self, entityId, identifier, row, x, direction=1, col=None):
        """
        为宿主已经创建的实体挂接脚本镜像和自定义行为
        :param entityId: 本局原生实体编号
        :type entityId: int
        :param identifier: 带命名空间的实体标识符
        :type identifier: str
        :param row: 棋盘行号
        :type row: int
        :param x: 画布横坐标
        :type x: float
        :param direction: 行进方向
        :type direction: int
        :param col: 植物所在列，其他实体为空
        :type col: int|None
        :return: 已挂接自定义行为的脚本实例
        :rtype: SimpleNamespace
        """
        definition = Config.GetEntityConfig(identifier)
        components = deepcopy(definition["components"])
        health = components.get("ha:health", {}).get("value", 1)
        unit = SimpleNamespace(id=entityId, name=identifier, kind=definition["description"]["kind"],
                               row=row, x=x, col=col, age=0, direction=direction, flash=0, attack=0,
                               components=components, max_hp=health)
        self.entities[unit.id] = unit
        if col is not None:
            self.grid[row, col] = unit
        self.runtime.Attach(unit)
        return unit

    def Plant(self, name, row, col, paid=False):
        """
        先触发可取消事件，再进行扣费和实际种植
        :param name: 植物标识符
        :type name: str
        :param row: 行号，从 0 到 4
        :type row: int
        :param col: 列号，从 0 到 8
        :type col: int
        :param paid: 玩家种植时为 True，初始布阵时为 False
        :type paid: bool
        :return: 是否成功种植
        :rtype: bool
        """
        return self.Mirror(self.runtime.Place(name, row, col, self.time, paid))

    def Mirror(self, change):
        """
        为宿主已增删的植物同步脚本实例和行为
        :param change: 原生实体变动数据
        :type change: tuple
        :return: 新植物是否已挂接
        :rtype: bool
        """
        uid, typeId, row, col, x = change
        uid = int(uid)
        if uid <= 0:
            return False
        self.Create(self.runtime.GetEntityIdentifier(int(typeId)), int(row), x, uid, col=int(col))
        if uid not in self.entities:
            return False
        Config.Notify("core:planted", entity_id=uid)
        return True

    def Remove(self, unit):
        """
        移除实体并通知监听器
        :param unit: 当前实体实例
        :type unit: SimpleNamespace
        :return: 无返回值
        :rtype: None
        """
        Config.DestroyEntity(unit.id)

    def OnEntityRemoved(self, entityId):
        """
        收到 C# 移除事件时清理脚本镜像，确保监听器可以立即在原位置补种
        :param entityId: 已从宿主移除的实例编号
        :type entityId: int
        :return: 无返回值
        :rtype: None
        """
        unit = self.entities.pop(entityId, None)
        if unit is not None and unit.col is not None and self.grid.get((unit.row, unit.col)) is unit:
            del self.grid[unit.row, unit.col]
        self.runtime.Detach(entityId)

    def GetLane(self, row, kind):
        """
        查询指定行内的同类实体
        :param row: 行号，从 0 到 4
        :type row: int
        :param kind: 实体类型，取 plant、enemy 或 projectile
        :type kind: str
        :return: 当前匹配的实例列表
        :rtype: list[SimpleNamespace]
        """
        return [u for u in self.entities.values() if u.row == row and u.kind == kind]

    def Damage(self, target, amount, source):
        """
        派发伤害事件并结算伤害
        :param target: 受击实体
        :type target: SimpleNamespace
        :param amount: 伤害值
        :type amount: int|float
        :param source: 伤害来源实例
        :type source: SimpleNamespace
        :return: 无返回值
        :rtype: None
        """
        if target is None or "ha:health" not in target.components:
            return
        args = Config.Notify("core:before_damage", target=target.id, source=source.id, amount=amount)
        health = target.components["ha:health"]
        if target.id not in self.entities or not isfinite(args["amount"]):
            return
        before = health["value"]
        health["value"] = self.runtime.Damage(target.id, args["amount"], source.id)
        if health["value"] >= before:
            return
        target.flash = .1
        if health["value"] <= 0:
            self.effects.append([target.x, Center(target.row, 0)[1], .36])

    def DropSun(self, x, y, amount, target):
        """
        生成一颗可收集的阳光
        :param x: 画布横坐标
        :type x: float
        :param y: 画布纵坐标
        :type y: float
        :param amount: 收集后增加的阳光数量
        :type amount: int
        :param target: 落点的纵坐标
        :type target: float
        :return: 无返回值
        :rtype: None
        """
        self.drops.append(SimpleNamespace(x=x, y=y, amount=amount, target=target, lifetime=13))

    def Step(self, dt):
        """
        推进战斗模拟，步末由 C# 统一结算
        :param dt: 逻辑步长，单位为秒
        :type dt: float
        :return: 无返回值
        :rtype: None
        """
        self.time += dt
        if self.time >= self.next_sun:
            self.DropSun(262 + int(self.next_sun * 97) % 575, 76, 25, 165 + int(self.next_sun * 53) % 360)
            self.next_sun += 5
        for drop in self.drops[:]:
            drop.y = min(drop.y + dt * 64, drop.target)
            drop.lifetime -= dt
            if drop.lifetime <= 0:
                self.drops.remove(drop)
        for fx in self.effects[:]:
            fx[2] -= dt
            if fx[2] <= 0:
                self.effects.remove(fx)
        for u in list(self.entities.values()):
            if u.id not in self.entities:
                continue
            if getattr(u, "frozen", None) is None:
                u.age += dt
            u.flash -= dt
            result = self.runtime.Step(u, dt)
            if result:
                self.Apply(u, *result)
        pvz.engine.EntityCommand(native.RESOLVE_BATTLE)



    def Apply(self, unit, action, a, b, c, d):
        """
        将 C# 的战斗结果同步到脚本事件、表现和本局实体表
        :param unit: 当前实体
        :type unit: SimpleNamespace
        :param action: C# 返回的动作编号
        :type action: int
        :param a: 目标 ID、弹体 ID 或目标数量
        :type a: int
        :param b: 伤害值或弹体类型编号
        :type b: float
        :param c: 弹体起始横坐标
        :type c: float
        :param d: 弹体方向
        :type d: float
        :return: 无返回值
        :rtype: None
        """
        if action in (native.FIRED, native.CONVERTED):
            self.AttachShot(unit, a, b, c, d)
            if action == native.CONVERTED:
                self.Remove(unit)
            else:
                self.PlaySound("fire", .12)
        elif action == native.HIT:
            Config.Notify("core:hit", projectile=unit.id, target=a)
            self.Damage(self.entities.get(a), b, unit)
            self.effects.append([unit.x, Center(unit.row, 0)[1] - 11, .14])
            self.Remove(unit)
            self.PlaySound("bodyhit1", .14)
        elif action == native.EXPIRED:
            self.Remove(unit)
        elif action == native.BITE:
            self.Damage(self.entities.get(a), b, unit)
            sounds = ("chomp1", "chomp2", "chompsoft")
            self.PlaySound(sounds[self.biteSound % len(sounds)], .24)
            self.biteSound += 1
        elif action == native.LANDED:
            targets = self.runtime.GetVictims(a)
            for target in targets:
                self.Damage(self.entities.get(target), b, unit)
            if "ha:blast" in unit.components:
                self.effects.append([unit.x, Center(unit.row, 0)[1], .48, unit.components["ha:blast"]["radius"]])
            self.PlaySound("SquashFall")
            self.Remove(unit)

    def AttachShot(self, source, entityId, typeId, x, direction):
        """
        关联已经由 C# 生成的弹体，保留方向以供客户端读取
        :param source: 发射者或转化前的弹体
        :type source: SimpleNamespace
        :param entityId: 本局实体 ID
        :type entityId: int
        :param typeId: 宿主分配的类型编号
        :type typeId: int
        :param x: 画布横坐标
        :type x: float
        :param direction: 行进方向，1 向右，-1 向左
        :type direction: int
        :return: 弹体的脚本实例
        :rtype: SimpleNamespace
        """
        return self.Create(self.runtime.GetEntityIdentifier(int(typeId)), source.row, x, int(entityId), int(direction))

    def Purchase(self, name, commit=False):
        """
        向 C# 查询或提交种植，返回是否可种植和冷却结束时刻
        :param name: 待种植的植物标识符
        :type name: str
        :param commit: 是否实际扣费并进入冷却
        :type commit: bool
        :return: 是否可购买和冷却结束时刻
        :rtype: tuple[bool, float]
        """
        return self.runtime.Purchase(name, self.time, commit)

    sun = property(lambda self: Config.GetSun(), lambda self, value: Config.SetSun(value))
