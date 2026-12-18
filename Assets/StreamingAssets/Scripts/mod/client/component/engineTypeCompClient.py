# -*- coding: utf-8 -*-
"""客户端实体类型组件"""
from mod.common.component.entity import Actor


class EngineTypeComponentClient(Actor):
    """客户端实体类型组件"""

    def __init__(self, entityId):
        """
        绑定客户端可见的实体
        :param entityId: 当前实体 ID
        :type entityId: str|int
        :return: 无返回值
        :rtype: None
        """
        super().__init__(entityId, True)
