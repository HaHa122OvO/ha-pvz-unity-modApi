# -*- coding: utf-8 -*-
"""按实体查询本端状态效果"""
import pvz.entity


class EffectQuery:
    """提供服务端状态和客户端镜像的只读查询"""

    def __init__(self, entityId):
        """
        绑定实体
        :param entityId: 本局实体 ID
        :type entityId: str|int
        :return: 无返回值
        :rtype: None
        """
        self._id = entityId

    def GetAllEffects(self):
        """
        获取当前所有状态效果
        :return: 含 effectName、duration、duration_f 和 amplifier 的列表，没有效果时返回 None
        :rtype: list[dict]|None
        """
        return pvz.entity.GetAllEffects(self._id)

    def HasEffect(self, effectName):
        """
        判断实体是否拥有状态效果
        :param effectName: 状态效果标识符
        :type effectName: str
        :return: 是否存在该效果
        :rtype: bool
        """
        return pvz.entity.HasEffect(self._id, effectName)
