# -*- coding: utf-8 -*-
"""原生界面代理管理器"""
from mod import runtime
from .nativeUI import NativeUI
from .screenNode import ScreenNode
from .CustomUIScreenProxy import CustomUIScreenProxy


class NativeScreenManager:
    """按模组隔离界面代理注册表"""

    def __init__(self, engine):
        """
        初始化原生屏幕管理器
        :param engine: 当前模组运行时
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self.engine = engine
        self.registry = {}
        self.proxies = []
        self.node = None

    @staticmethod
    def instance():
        """
        获取本次运行的屏幕管理器
        :return: 屏幕管理器
        :rtype: NativeScreenManager
        """
        return runtime.engine().screens

    def RegisterScreenProxy(self, screenName, proxyClassName):
        """
        注册原生界面代理，创建界面时生效
        :param screenName: 完整界面名，目前支持 ha.main
        :type screenName: str
        :param proxyClassName: 以行为包为根的代理类路径
        :type proxyClassName: str
        :return: 重复注册、类无效或界面名未知时返回 False
        :rtype: bool
        """
        folder = self.engine.active_pack
        key = (folder, screenName, proxyClassName)
        if not folder or screenName != "ha.main" or key in self.registry:
            return False
        try:
            cls = self.engine.loader.resolve(folder, proxyClassName)
        except (ImportError, AttributeError, TypeError, ValueError):
            return False
        if not isinstance(cls, type) or not issubclass(cls, CustomUIScreenProxy):
            return False
        self.registry[key] = cls
        return True

    def UnRegisterScreenProxy(self, screenName, proxyClassName):
        """
        取消注册，下一次创建界面时生效
        :param screenName: 完整界面名
        :type screenName: str
        :param proxyClassName: 代理类路径
        :type proxyClassName: str
        :return: 无返回值
        :rtype: None
        """
        self.registry.pop((self.engine.active_pack, screenName, proxyClassName), None)

    def Open(self):
        """
        加载原生布局并创建所有已注册的代理
        :return: 无返回值
        :rtype: None
        """
        NativeUI(0)
        self.node = ScreenNode()
        for (folder, screen, _), cls in tuple(self.registry.items()):
            with self.engine.scope(folder):
                proxy = cls(screen, self.node)
                self.proxies.append((folder, proxy))
                proxy.OnCreate()

    def Tick(self):
        """
        提交界面前派发代理更新
        :return: 无返回值
        :rtype: None
        """
        for folder, proxy in self.proxies:
            with self.engine.scope(folder):
                proxy.OnTick()

    def Close(self):
        """
        销毁当前界面的代理并让旧控件失效
        :return: 无返回值
        :rtype: None
        """
        for folder, proxy in reversed(self.proxies):
            with self.engine.scope(folder):
                proxy.OnDestroy()
        self.proxies.clear()
        if self.node:
            NativeUI(7)
            self.node.active = False
            self.node = None
