# -*- coding: utf-8 -*-
"""服务端二维位置组件"""
import pvz.serverentity
from mod.common.component.entity import Position


class PosComponentServer(Position):
    """服务端二维位置组件"""

    def SetPos(self, pos):
        """
        将实体移动到指定位置，植物不能占用其他植物所在的格子
        :param pos: 画布位置 (x, y)
        :type pos: tuple[float, float]
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.SetPos(self.entityId, pos)
