# -*- coding: utf-8 -*-
"""两端共用的区域查询和定时器"""
from .bridge import Call


class EntityType:
    """植物、敌人、抛射物的掩码，允许按位组合"""

    Plant = 1
    Enemy = Zombie = 2
    Projectile = 4
    Mob = Plant | Enemy
    All = Mob | Projectile


class CallLater:
    """C# 定时器句柄"""

    def __init__(self, uid):
        """
        保存定时器编号
        :param uid: 宿主分配的实例编号
        :type uid: int
        :return: 无返回值
        :rtype: None
        """
        self.uid = uid


class GameServices:
    """时间与触发顺序由 C# 管理，脚本只保存可调用对象"""

    client = False

    def _Timer(self, repeat, delay, func, args, kwargs):
        """
        登记回调及其模组作用域
        :param repeat: 是否按照指定间隔重复触发
        :type repeat: bool
        :param delay: 延迟时间，单位秒，不能为负数
        :type delay: float
        :param func: 计时结束时调用的函数
        :type func: Callable
        :param args: 传给回调的位置参数，可省略
        :type args: any
        :param kwargs: 传给回调的关键字参数，可省略
        :type kwargs: any
        :return: 可传给 CancelTimer 的定时器句柄，参数无效时返回 None
        :rtype: CallLater|None
        """
        if not callable(func):
            return None
        uid = Call("AddTimer", self.client, delay, repeat)
        if uid is None:
            return None
        self._engine.timers[uid] = self._engine.active_pack, func, args, kwargs
        return CallLater(uid)

    def AddTimer(self, delay, func, *args, **kwargs):
        """
        添加只执行一次的定时器
        :param delay: 延迟时间，单位秒，不能为负数
        :type delay: float
        :param func: 计时结束时调用的函数
        :type func: Callable
        :param args: 传给回调的位置参数，可省略
        :type args: any
        :param kwargs: 传给回调的关键字参数，可省略
        :type kwargs: any
        :return: 可传给 CancelTimer 的定时器句柄，参数无效时返回 None
        :rtype: CallLater|None
        """
        return self._Timer(False, delay, func, args, kwargs)

    def AddRepeatedTimer(self, delay, func, *args, **kwargs):
        """
        添加按指定间隔重复执行的定时器
        :param delay: 重复间隔，单位秒，设为 0 时每个逻辑步或客户端帧最多执行一次
        :type delay: float
        :param func: 计时结束时调用的函数
        :type func: Callable
        :param args: 传给回调的位置参数，可省略
        :type args: any
        :param kwargs: 传给回调的关键字参数，可省略
        :type kwargs: any
        :return: 可传给 CancelTimer 的定时器句柄，参数无效时返回 None
        :rtype: CallLater|None
        """
        return self._Timer(True, delay, func, args, kwargs)

    def CancelTimer(self, timer):
        """
        取消本端的定时器并释放回调
        :param timer: 由 AddTimer 或 AddRepeatedTimer 返回的定时器实例
        :type timer: CallLater
        :return: 无返回值，重复取消不产生影响
        :rtype: None
        """
        if isinstance(timer, CallLater) and Call("CancelTimer", self.client, timer.uid):
            self._engine.timers.pop(timer.uid, None)

    def GetEntitiesAround(self, entityId, radius, filters=None):
        """
        查询中心实体周围的正方形范围
        :param entityId: 中心实体实例 ID
        :type entityId: int|str
        :param radius: 画布半径
        :type radius: float
        :param filters: 组合过滤器，省略时不过滤
        :type filters: dict|None
        :return: 命中的实体 ID 列表
        :rtype: list[str]
        """
        return Call("GetEntitiesAround", self.client, entityId, radius, filters)

    def GetEntitiesAroundByType(self, entityId, radius, entityType):
        """
        按类型查询周围实体
        :param entityId: 中心实体实例 ID
        :type entityId: int|str
        :param radius: 画布半径
        :type radius: float
        :param entityType: EntityType 掩码或实体标识符
        :type entityType: int|str
        :return: 命中的实体 ID 列表
        :rtype: list[str]
        """
        return Call("GetEntitiesAroundByType", self.client, entityId, radius, entityType)

    def GetEntitiesInSquareArea(self, startPos, endPos):
        """
        按矩形碰撞范围查询，不包含只接触边缘的实体
        :param startPos: 矩形左上角的画布坐标 (x, y)
        :type startPos: tuple[float, float]
        :param endPos: 矩形右下角的画布坐标 (x, y)，两个分量都应大于左上角的对应分量
        :type endPos: tuple[float, float]
        :return: 命中的实体 ID 列表
        :rtype: list[str]
        """
        return Call("GetEntitiesInSquareArea", self.client, startPos, endPos)


class ClientServices(GameServices):
    """客户端实体、帧率和剪贴板"""

    client = True

    def GetEntitiesAroundForClientEntity(self, entityId, radius, filters=None):
        """
        只查找附近的客户端实体
        :param entityId: 中心实体实例 ID
        :type entityId: int|str
        :param radius: 画布半径
        :type radius: float
        :param filters: 组合过滤器，省略时不过滤
        :type filters: dict|None
        :return: 命中的实体 ID 列表
        :rtype: list[str]
        """
        return Call("GetEntitiesAroundForClientEntity", True, entityId, radius, filters)

    def GetFps(self):
        """
        获取当前每秒帧数
        :return: 当前每秒帧数
        :rtype: float
        """
        return Call("GetFps")

    def GetClipboardContent(self):
        """
        获取系统剪贴板文本
        :return: 系统剪贴板文本
        :rtype: str|None
        """
        return Call("GetClipboardContent")

    def SetClipboardContent(self, content):
        """
        设置系统剪贴板文本
        :param content: 要写入的文本
        :type content: str
        :return: 是否写入剪贴板成功
        :rtype: bool
        """
        return Call("SetClipboardContent", content)


class ServerServices(GameServices):
    """服务端战斗查询"""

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
        return float(Call("GetEntityDamage", entityId, targetEntityId))
