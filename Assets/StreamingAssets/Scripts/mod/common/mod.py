# -*- coding: utf-8 -*-
"""模组入口和生命周期装饰器"""


def _hook(phase):
    """
    创建指定生命周期阶段的装饰器
    :param phase: 生命周期名称
    :type phase: str
    :return: 用于标记方法的装饰器
    :rtype: Callable
    """
    def mark(method):
        """
        记录方法所属的生命周期阶段
        :param method: 模组入口类的方法
        :type method: Callable
        :return: 标记后的原方法
        :rtype: Callable
        """
        method.__mod_phase__ = phase
        return method
    return mark


class Mod:
    """声明模组入口及两端的初始化和销毁方法"""

    @staticmethod
    def Binding(name, version):
        """
        绑定 modMain.py 中的顶层模组入口类
        :param name: 模组名称
        :type name: str
        :param version: 模组版本号，例如 1.0.0
        :type version: str
        :return: 用于绑定入口类的装饰器
        :rtype: Callable
        """
        def bind(cls):
            """
            为入口类记录模组名称和版本
            :param cls: 模组入口类
            :type cls: type
            :return: 绑定后的原入口类
            :rtype: type
            """
            cls.__mod_binding__ = (name, version)
            return cls
        return bind

    @staticmethod
    def InitServer():
        """
        标记服务端初始化时调用的方法
        :return: 生命周期方法装饰器
        :rtype: Callable
        """
        return _hook("InitServer")

    @staticmethod
    def DestroyServer():
        """
        标记服务端销毁时调用的方法
        :return: 生命周期方法装饰器
        :rtype: Callable
        """
        return _hook("DestroyServer")

    @staticmethod
    def InitClient():
        """
        标记客户端初始化时调用的方法
        :return: 生命周期方法装饰器
        :rtype: Callable
        """
        return _hook("InitClient")

    @staticmethod
    def DestroyClient():
        """
        标记客户端销毁时调用的方法
        :return: 生命周期方法装饰器
        :rtype: Callable
        """
        return _hook("DestroyClient")
