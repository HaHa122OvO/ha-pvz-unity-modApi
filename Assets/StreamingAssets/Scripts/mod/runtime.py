# -*- coding: utf-8 -*-
"""当前运行环境及两端共用接口"""
from copy import deepcopy
from pathlib import Path

from sdk import ReadJson
from mod.common.components import EngineEnum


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


def GetEngineCompFactory():
    """
    获取引擎组件工厂
    :return: 服务端组件工厂
    :rtype: ComponentFactory
    """
    return engine().factory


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


def get_json(pack_dir, path):
    """
    读取当前模组的 JSON 配置
    :param pack_dir: 行为包或资源包的目录名
    :type pack_dir: str
    :param path: 相对 modconfigs 的配置名或子路径，省略扩展名时自动补 .json
    :type path: str
    :return: 解析后的配置字典，路径越界、格式错误或读取失败时返回空字典
    :rtype: dict
    """
    api = engine()
    if api.active_pack is None or not isinstance(path, str):
        return {}
    try:
        name = path.replace("\\", "/")
        if (not name.strip() or name.endswith("/") or ":" in name
                or any(part in ("", ".", "..") for part in name.split("/"))):
            return {}
        relative = Path(name)
        if not relative.suffix:
            relative = relative.with_suffix(".json")
        if relative.suffix.lower() != ".json":
            return {}
        root = (api.active_pack / pack_dir).resolve()
        configs = (root / "modconfigs").resolve()
        file = (configs / relative).resolve()
        if (not configs.is_relative_to(root) or not file.is_relative_to(configs)
                or file.suffix.lower() != ".json"):
            return {}
        value = ReadJson(file)
        return value if isinstance(value, dict) else {}
    except (OSError, ValueError):
        return {}


def GetModList():
    """
    从 C# 获取已加载的模组列表，按实际加载顺序返回
    :return: 每项含 namespace、folder、behaviorPack、resourcePack 和 entries
    :rtype: list[dict]
    """
    return deepcopy(engine().mods)
