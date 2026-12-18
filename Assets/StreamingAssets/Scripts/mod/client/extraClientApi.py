# -*- coding: utf-8 -*-
"""客户端模组接口"""
import pvz.clientlevel
import pvz.engine
from mod import runtime
from .ui.CustomUIScreenProxy import CustomUIScreenProxy
from .ui.NativeScreenManager import NativeScreenManager
from mod.client.system.clientSystem import ClientSystem
from mod.runtime import GetEngineEnum, GetEngineNamespace, GetEngineSystemName, GetLevelId, GetModList


def GetLocalPlayerId():
    """
    获取本地玩家标识符
    :return: 房主为 local:1，访客为房主分配的 guest:序号
    :rtype: str
    """
    return pvz.engine.GetLocalPlayerId()


def GetEngineCompFactory():
    """
    获取客户端组件工厂
    :return: 提供输入、画布、音频、资源与日志组件的工厂
    :rtype: EngineCompFactoryClient
    """
    return runtime.engine().client_factory


def GetClientSystemCls():
    """
    获取客户端系统基类
    :return: 注册客户端系统时需要继承的类
    :rtype: type[ClientSystem]
    """
    return ClientSystem


def RegisterSystem(nameSpace, systemName, clsPath):
    """
    根据类路径注册客户端系统并创建实例
    :param nameSpace: 模组命名空间
    :type nameSpace: str
    :param systemName: 系统名称
    :type systemName: str
    :param clsPath: 相对行为包根目录的类路径，例如 scripts.client.display.Display
    :type clsPath: str
    :return: 注册成功的系统实例
    :rtype: ClientSystem
    :raises TypeError: 系统类没有继承 ClientSystem
    :raises ValueError: 本端系统重名或类路径格式错误
    """
    return runtime.engine().register_system(ClientSystem, nameSpace, systemName, clsPath)


def GetSystem(nameSpace, systemName):
    """
    根据命名空间和系统名称获取客户端系统
    :param nameSpace: 模组命名空间
    :type nameSpace: str
    :param systemName: 系统名称
    :type systemName: str
    :return: 已注册的系统实例，未找到返回 None
    :rtype: ClientSystem|None
    """
    return runtime.engine().side_systems["Client"].get((nameSpace, systemName))


def GetModConfigJson(path):
    """
    读取当前模组资源包下 modconfigs 目录中的 JSON 配置
    :param path: 相对 modconfigs 的配置名或子路径，例如 monster 或 monster/walker，可省略 .json
    :type path: str
    :return: 配置字典，读取失败或顶层不是对象时返回空字典
    :rtype: dict
    """
    return pvz.clientlevel.GetModConfigJson(path)


def GetNativeScreenManagerCls():
    """
    获取原生界面管理器类
    :return: 可调用 instance() 的管理器类
    :rtype: type[NativeScreenManager]
    """
    return NativeScreenManager


def GetUIScreenProxyCls():
    """
    获取原生界面代理基类
    :return: 自定义界面代理应继承的类
    :rtype: type[CustomUIScreenProxy]
    """
    return CustomUIScreenProxy


def GetPvZVersion():
    """
    获取当前游戏的版本号
    :return: 当前 PvZ 发布版本，例如 1.0
    :rtype: str
    """
    return pvz.clientlevel.GetPvZVersion()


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
    return pvz.clientlevel.GetEngineActor()


def GetEngineVersion():
    """
    返回 Unity 引擎版本字符串
    :return: Unity 引擎版本字符串
    :rtype: str
    """
    return pvz.clientlevel.GetEngineVersion()


def GetIP():
    """
    获取本机局域网 IPv4 地址，不访问外部服务
    :return: 本机局域网 IPv4 地址，查询失败返回空字符串
    :rtype: str
    """
    return pvz.clientlevel.GetIP()


def GetPlayerList():
    """
    获取本局已加入的房主和访客，客户端名单随战斗快照更新
    :return: 本端玩家 ID 列表副本，未加入时返回空列表
    :rtype: list[str]
    """
    return pvz.clientlevel.GetPlayerList()
