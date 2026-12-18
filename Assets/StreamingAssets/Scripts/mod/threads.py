# -*- coding: utf-8 -*-
"""本地服务端独立调度，两端共用解释器，按当前线程限制模组导入"""
import builtins
import importlib
import importlib.util
import types
import sys
import threading
import time
import traceback
from queue import SimpleQueue, Empty
import _unity

Context = threading.local()
_import = builtins.__import__
_load = importlib.import_module


def CheckModule(name):
    """
    限制两端 API 和行为包内的专用脚本目录
    :param name: 绝对模块名
    :type name: str
    :return: 无返回值
    :rtype: None
    """
    side = getattr(Context, "side", None)
    if not side:
        return
    other = "client" if side == "Server" else "server"
    parts = name.split(".")
    if ((len(parts) > 1 and parts[:2] == ["mod", other]) or
            (parts[0].startswith("pack_") and other in parts[1:]) or
            (parts[0] == "scripts" and other in parts[1:])):
        raise ModuleNotFoundError(f"No module named '{name}'", name=name)


def Import(name, globals=None, locals=None, fromlist=(), level=0):
    """
    在解释器查询模块缓存之前检查普通导入和相对导入
    :param name: 模块名
    :type name: str
    :param globals: 调用方的全局命名空间
    :type globals: dict|None
    :param locals: 调用方的局部命名空间
    :type locals: dict|None
    :param fromlist: 显式导入的成员
    :type fromlist: tuple
    :param level: 相对层级
    :type level: int
    :return: 已加载的模块
    :rtype: ModuleType
    """
    if getattr(Context, "side", None):
        package = (globals or {}).get("__package__")
        full = importlib.util.resolve_name("." * level + name, package) if level and package else name
        CheckModule(full)
        for field in fromlist or ():
            if field in ("server", "client"):
                CheckModule(full + "." + field)
    return _import(name, globals, locals, fromlist, level)


def ImportModule(name, package=None):
    """
    对动态导入应用相同规则
    :param name: 模块名
    :type name: str
    :param package: 相对导入的起始包
    :type package: str|None
    :return: 已加载的模块
    :rtype: ModuleType
    """
    CheckModule(importlib.util.resolve_name(name, package))
    return _load(name, package)


class SideModule(types.ModuleType):
    """共同入口预先导入的模块也按实际调用端检查"""

    def __getattribute__(self, key):
        """
        阻止通过已缓存的对端模块引用调用接口
        :param key: 要访问的属性名
        :type key: str
        :return: 当前端可见的模块属性
        :rtype: object
        """
        if not key.startswith("__"):
            name = types.ModuleType.__getattribute__(self, "__name__")
            CheckModule(name + "." + key)
        return types.ModuleType.__getattribute__(self, key)


for _name in ("mod", "mod.server", "mod.client", "mod.server.goals", "mod.client.screen", "mod.client.drawing"):
    if _name in sys.modules:
        sys.modules[_name].__class__ = SideModule

builtins.__import__ = Import
importlib.import_module = ImportModule


class ServerThread:
    """启动和释放时等待对端就绪，运行中独立推进服务端时钟"""

    def __init__(self, engine):
        """
        建立仅供引擎管理线程生命周期的控制队列
        :param engine: 引擎实例
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self.engine = engine
        self.tasks = SimpleQueue()
        self.wake = threading.Event()
        self.clock = time.monotonic
        self.error = None
        self.active = False
        self.stop = False
        self.thread = threading.Thread(target=self.Run, name="GardenServer")
        self.thread.start()

    def Control(self, func):
        """
        同步执行启动或销毁操作，游戏帧和模组事件不使用此通道
        :param func: 服务端生命周期函数
        :type func: Callable
        :return: 无返回值
        :rtype: None
        """
        done = threading.Event()
        errors = []
        self.tasks.put((func, done, errors))
        self.wake.set()
        while not done.wait(.1):
            if not self.thread.is_alive():
                raise RuntimeError(self.error or "服务端线程已退出")
        if errors:
            raise errors[0]

    def Run(self):
        """
        在专用线程绑定原生接口，按单调时钟推进战斗
        :return: 无返回值
        :rtype: None
        """
        Context.side = "Server"
        _unity.BindServer(True)
        try:
            last = self.clock()
            while not self.stop:
                self.wake.clear()
                try:
                    func, done, errors = self.tasks.get_nowait()
                except Empty:
                    pass
                else:
                    try:
                        func()
                    except BaseException as error:
                        errors.append(error)
                    finally:
                        last = self.clock()
                        done.set()
                    continue
                if self.active and not self.error:
                    now = self.clock()
                    try:
                        self.engine.ServerFrame(min(.25, max(0, now - last)))
                    except BaseException:
                        self.error = traceback.format_exc()
                    last = now
                self.wake.wait(.008 if self.active else .1)
        finally:
            _unity.BindServer(False)
            Context.side = None

    def Close(self):
        """
        等待服务端完全解绑再释放解释器
        :return: 无返回值
        :rtype: None
        """
        self.stop = True
        self.wake.set()
        self.thread.join()
