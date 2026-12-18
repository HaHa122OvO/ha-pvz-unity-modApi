# -*- coding: utf-8 -*-
"""服务端模组系统"""
from mod import runtime
from mod.common.system.baseSystem import BaseSystem


class ServerSystem(BaseSystem):
    """所有服务端模组系统的基类"""

    side = "Server"

    def NotifyToClient(self, targetId, eventName, eventData):
        """
        向指定玩家的客户端发送事件
        :param targetId: 玩家 ID
        :type targetId: str
        :param eventName: 事件名
        :type eventName: str
        :param eventData: 可序列化为 JSON 的事件字典
        :type eventData: dict
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().SendEvent(self, targetId, eventName, eventData)

    def BroadcastToAllClient(self, eventName, eventData):
        """
        将事件发给所有已连接客户端
        :param eventName: 事件名
        :type eventName: str
        :param eventData: 可序列化为 JSON 的事件字典
        :type eventData: dict
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().SendEvent(self, None, eventName, eventData)
