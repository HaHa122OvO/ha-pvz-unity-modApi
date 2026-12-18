# -*- coding: utf-8 -*-
"""当前运行环境及两端共用接口"""
from copy import deepcopy

from mod.common.engineEnum import EngineEnum


_current = None


def engine():
    """
    获取当前模组引擎
    :return: 已启动的引擎实例
    :rtype: Engine
    :raises RuntimeError: 当前没有运行中的模组引擎
    """
    if _current is None:
        raise RuntimeError("No active mod runtime")
    return _current


def GetLevelId():
    """
    获取当前关卡 ID
    :return: 场景的关卡标识符，同一关卡重开时保持一致
    :rtype: str
    """
    return engine().level_id


def GetEngineEnum():
    """
    获取引擎枚举定义
    :return: 引擎枚举类，例如 GetEngineEnum().AttrType.HEALTH 表示生命值
    :rtype: type[EngineEnum]
    """
    return EngineEnum


def GetEngineNamespace():
    """
    获取引擎事件的命名空间
    :return: 监听引擎事件时使用的命名空间 pvz
    :rtype: str
    """
    return "pvz"


def GetEngineSystemName():
    """
    获取引擎事件的系统名称
    :return: 监听引擎事件时使用的系统名 engine
    :rtype: str
    """
    return "engine"


def GetModList():
    """
    从 C# 获取已加载的模组列表，按实际加载顺序返回
    :return: 每项含 namespace、folder、behaviorPack、resourcePack 和 entries
    :rtype: list[dict]
    """
    return deepcopy(engine().mods)
