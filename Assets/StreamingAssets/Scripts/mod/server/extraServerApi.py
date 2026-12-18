# -*- coding: utf-8 -*-
"""服务端模组接口"""
import pvz.engine
import pvz.serverlevel
from mod import runtime
from mod.server.system.serverSystem import ServerSystem
from mod.runtime import GetEngineEnum, GetEngineNamespace, GetEngineSystemName, GetLevelId, GetModList


def GetEngineCompFactory():
    """
    获取引擎组件工厂
    :return: 服务端组件工厂
    :rtype: EngineCompFactoryServer
    """
    return runtime.engine().factory


def GetServerSystemCls():
    """
    获取服务端系统基类
    :return: 注册服务端系统时需要继承的类
    :rtype: type[ServerSystem]
    """
    return ServerSystem


def RegisterSystem(nameSpace, systemName, clsPath):
    """
    根据类路径注册服务端系统并创建实例
    :param nameSpace: 模组命名空间
    :type nameSpace: str
    :param systemName: 系统名称
    :type systemName: str
    :param clsPath: 相对行为包根目录的类路径，例如 scripts.server.SunBonus
    :type clsPath: str
    :return: 注册成功的系统实例
    :rtype: ServerSystem
    :raises TypeError: 系统类没有继承 ServerSystem
    :raises ValueError: 本端系统重名或类路径格式错误
    """
    return runtime.engine().register_system(ServerSystem, nameSpace, systemName, clsPath)


def GetSystem(nameSpace, systemName):
    """
    根据命名空间和系统名称获取服务端系统
    :param nameSpace: 模组命名空间
    :type nameSpace: str
    :param systemName: 系统名称
    :type systemName: str
    :return: 已注册的系统实例，未找到返回 None
    :rtype: ServerSystem|None
    """
    return runtime.engine().side_systems["Server"].get((nameSpace, systemName))


def GetModConfigJson(path):
    """
    读取当前模组行为包下 modconfigs 目录中的 JSON 配置
    :param path: 相对 modconfigs 的配置名或子路径，例如 monster 或 monster/walker，可省略 .json
    :type path: str
    :return: 配置字典，读取失败或顶层不是对象时返回空字典
    :rtype: dict
    """
    return pvz.serverlevel.GetModConfigJson(path)


def GetCustomGoalCls():
    """
    获取自定义实体行为的基类
    :return: 所有以 python: 开头的行为必须继承的类
    :rtype: type[CustomGoal]
    """
    from .gamePlay.AI.customGoal import CustomGoal
    return CustomGoal


def AddEntityTickEventWhiteList(identifier):
    """
    将实体类型加入每秒 20 次的 EntityTickServerEvent 白名单
    :param identifier: 已加载的实体类型标识符
    :type identifier: str
    :return: 新增成功返回 True，未知或重复类型返回 False
    :rtype: bool
    """
    from mod.common.entities import TICK_TYPE
    if not isinstance(identifier, str) or not pvz.serverlevel.GetEntityConfig(identifier):
        return False
    return bool(pvz.engine.EntityCommand(TICK_TYPE, pvz.serverlevel.GetEntityTypeId(identifier))[0])


def GetPvZVersion():
    """
    获取当前游戏的版本号
    :return: 当前 PvZ 发布版本，例如 1.0
    :rtype: str
    """
    return pvz.serverlevel.GetPvZVersion()


def GetPlatform():
    """
    查询当前脚本的运行平台
    :return: Windows 为 0，iOS 为 1，Android 为 2，其他平台为 -1
    :rtype: int
    """
    return pvz.engine.GetPlatform()


def GetEngineActor():
    """
    查询当前加载的战斗实体，不包含玩家和纯客户端实体
    :return: 键为字符串实体 ID，值为包含实体类型标识符 identifier 的字典
    :rtype: dict
    """
    return pvz.serverlevel.GetEngineActor()


def GetServerTickTime():
    """
    返回上一个服务端逻辑步的耗时，单位毫秒
    :return: 上一个服务端逻辑步的耗时，单位毫秒
    :rtype: float
    """
    return pvz.serverlevel.GetServerTickTime()


def GetPlayerList():
    """
    获取本局已加入的房主和访客，客户端名单随战斗快照更新
    :return: 本端玩家 ID 列表副本，未加入时返回空列表
    :rtype: list[str]
    """
    return pvz.serverlevel.GetPlayerList()
