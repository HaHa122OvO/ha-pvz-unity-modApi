# -*- coding: utf-8 -*-
"""递归发现模组入口并加载系统类"""
import importlib
import sys
from types import ModuleType
from pathlib import Path


def invoke(entry, phase):
    """
    执行模组入口的生命周期方法，子类同名方法覆盖父类方法
    :param entry: 入口实例
    :type entry: object
    :param phase: 生命周期名称
    :type phase: str
    :return: 无返回值
    :rtype: None
    """
    # 按继承顺序查找钩子，避免读取实例属性
    seen = set()
    for cls in type(entry).__mro__:
        for name, method in vars(cls).items():
            if name in seen:
                continue
            seen.add(name)
            if getattr(method, "__mod_phase__", None) == phase:
                getattr(entry, name)()


class PackLoader:
    """管理行为包的模块路径和入口类"""

    def __init__(self):
        """
        保存加载前的模块列表，记录各包的导入路径
        :return: 无返回值
        :rtype: None
        """
        self.roots = {}
        self.entries = []
        self.paths = []
        self.initial_modules = set(sys.modules)

    def ScriptRoot(self, mod):
        """
        返回仅含本端与公共代码的模块目录
        :param mod: 宿主返回的模组清单
        :type mod: dict
        :return: 可导入的模块根目录
        :rtype: Path
        """
        return Path(__file__).resolve().parents[2] / "packs" / mod["namespace"]

    def ImportEntries(self, engine, mod):
        """
        根据 C# 返回的模块路径导入入口并收集绑定类
        :param engine: 模组运行时
        :type engine: Engine
        :param mod: 宿主给出的单个模组信息
        :type mod: dict
        :return: 无返回值
        :rtype: None
        """
        folder = Path(mod["folder"])
        from _garden_side import SIDE
        root = self.ScriptRoot(mod)
        other = "server" if SIDE == "Client" else "client"
        namespace = mod["namespace"]
        entries = [entry for entry in mod["entries"] if other not in entry.split(".")]
        prefix = "pack_" + namespace
        if prefix in sys.modules:
            raise ValueError("Duplicate module " + prefix)
        # 通过包前缀区分不同模组中的同名脚本
        package = ModuleType(prefix)
        package.__path__ = [str(root)]
        package.__package__ = prefix
        sys.modules[prefix] = package
        self.roots[folder] = prefix
        if str(root) not in sys.path:
            self.paths.append(str(root))
            sys.path.append(str(root))
        with engine.scope(folder):
            for path in entries:
                parts = path.split(".")
                if not all(part.isidentifier() for part in parts):
                    raise ValueError(f"Invalid entry module path: {path}")
                module = importlib.import_module(".".join((prefix, *parts)))
                bindings = [obj for obj in vars(module).values() if isinstance(obj, type)
                            and obj.__module__ == module.__name__ and "__mod_binding__" in vars(obj)]
                if not bindings:
                    raise ValueError(f"Missing @Mod.Binding in {path}")
                for cls in dict.fromkeys(bindings):
                    self.entries.append((folder, cls))

    def resolve(self, folder, path):
        """
        按类路径导入当前模组的系统类
        :param folder: 模组根目录
        :type folder: pathlib.Path
        :param path: 以行为包为根的类路径，例如 scripts.server.SunBonus
        :type path: str
        :return: 路径指向的类，继承关系由注册时校验
        :rtype: type
        """
        if not isinstance(path, str):
            raise TypeError("RegisterSystem expects a dotted Python class path")
        module, _, name = path.rpartition(".")
        if not module or not name:
            raise ValueError(f"Invalid system path {path!r}")
        prefix = self.roots[folder]
        if not module.startswith(prefix + "."):
            module = prefix + "." + module
        return getattr(importlib.import_module(module), name)

    def close(self):
        """
        移除本次加入的导入目录并释放模组模块
        :return: 无返回值
        :rtype: None
        """
        for path in self.paths:
            sys.path.remove(path)
        for name in set(sys.modules) - self.initial_modules:
            origin = getattr(sys.modules[name], "__file__", None)
            if name.split(".")[0] in self.roots.values() or (
                    origin and any(Path(origin).is_relative_to(p) for p in self.paths)):
                sys.modules.pop(name, None)
