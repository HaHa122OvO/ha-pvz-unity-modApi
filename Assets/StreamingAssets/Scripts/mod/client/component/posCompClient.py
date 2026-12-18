# -*- coding: utf-8 -*-
"""客户端二维位置组件"""
from mod.common.component.entity import Position


class PosComponentClient(Position):
    """客户端二维位置组件"""

    def __init__(self, entityId):
        """
        绑定客户端可见的实体
        :param entityId: 当前实体 ID
        :type entityId: str|int
        :return: 无返回值
        :rtype: None
        """
        super().__init__(entityId, True)
