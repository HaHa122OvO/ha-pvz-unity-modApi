# -*- coding: utf-8 -*-
"""双端系统公用事件与生命周期"""
from mod import runtime


class BaseSystem:
    """两端系统共用的事件接口和生命周期方法"""

    def __init__(self, namespace, systemName):
        """
        初始化系统，子类重写时需要先调用父类构造方法
        :param namespace: 模组命名空间
        :type namespace: str
        :param systemName: 系统名称
        :type systemName: str
        :return: 无返回值
        :rtype: None
        """
        self.namespace = namespace
        self.systemName = systemName
        self.folder = runtime.engine().active_pack

    def ListenForEvent(self, namespace, systemName, eventName, instance, func, priority=0):
        """
        监听当前端指定来源的事件
        :param namespace: 事件来源的命名空间
        :type namespace: str
        :param systemName: 发出事件的系统名称
        :type systemName: str
        :param eventName: 事件名称
        :type eventName: str
        :param instance: 回调所属的实例，通常传 self
        :type instance: object
        :param func: 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典
        :type func: Callable
        :param priority: 回调优先级，默认 0，值越大越先执行
        :type priority: int
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().listen(self.side, namespace, systemName, eventName, instance, func, priority, self)

    def UnListenForEvent(self, namespace, systemName, eventName, instance, func, priority=0):
        """
        取消事件监听，参数需与注册时一致
        :param namespace: 事件来源的命名空间
        :type namespace: str
        :param systemName: 发出事件的系统名称
        :type systemName: str
        :param eventName: 事件名称
        :type eventName: str
        :param instance: 回调所属的实例，通常传 self
        :type instance: object
        :param func: 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典
        :type func: Callable
        :param priority: 回调优先级，默认 0，值越大越先执行
        :type priority: int
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().unlisten(self.side, namespace, systemName, eventName, instance, func, priority, self)

    def UnListenAllEvents(self):
        """
        取消当前系统在本端注册的全部事件监听，包括委托给其他实例的回调
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().unlisten_all(self.side, self)

    def CreateEventData(self):
        """
        创建新的事件参数字典
        :return: 独立的空字典
        :rtype: dict
        """
        return {}

    def BroadcastEvent(self, eventName, eventData):
        """
        向当前端广播本系统的自定义事件
        :param eventName: 事件名称
        :type eventName: str
        :param eventData: 传给各监听器的同一个参数字典
        :type eventData: dict
        :return: 所有回调处理后的事件参数
        :rtype: dict
        """
        return runtime.engine().dispatch(self.side, self.namespace, self.systemName, eventName, eventData)

    def Update(self):
        """
        每 1/30 游戏秒调用一次，暂停、等待开局和结算期间停止调用
        :return: 无返回值
        :rtype: None
        """
        pass

    def Destroy(self):
        """
        离开场景销毁系统时调用，用于释放本系统持有的资源
        :return: 无返回值
        :rtype: None
        """
        pass
