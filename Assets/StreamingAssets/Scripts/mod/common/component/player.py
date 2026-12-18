# -*- coding: utf-8 -*-
"""玩家和生物碰撞检测"""
import pvz.engine


class PlayerComponent:
    """按实例订阅二维碰撞"""

    def __init__(self, playerId):
        """
        绑定玩家或生物
        :param playerId: 玩家或生物 ID
        :type playerId: str|int
        :return: 无返回值
        :rtype: None
        """
        self._id = str(playerId)

    def OpenPlayerHitMobDetection(self):
        """
        开启本端碰撞检测
        :return: 是否成功，实例不存在或为抛射物时返回 False
        :rtype: bool
        """
        return pvz.engine.WatchHits(self._id, True)

    def ClosePlayerHitMobDetection(self):
        """
        关闭本端碰撞检测
        :return: 是否成功，已移除的实例返回 False
        :rtype: bool
        """
        return pvz.engine.WatchHits(self._id, False)
