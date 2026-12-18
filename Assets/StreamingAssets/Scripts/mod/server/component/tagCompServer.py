# -*- coding: utf-8 -*-
"""服务端标签组件"""
import pvz.serverentity
from mod.common.component.entity import Actor


class TagComponentServer(Actor):
    """管理本局实例标签"""

    def AddEntityTag(self, tag):
        """
        添加标签
        :param tag: 标签名称
        :type tag: str
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.AddEntityTag(self.entityId, tag)

    def EntityHasTag(self, tag):
        """
        判断是否拥有标签
        :param tag: 标签名称
        :type tag: str
        :return: 是否拥有
        :rtype: bool
        """
        return pvz.serverentity.EntityHasTag(self.entityId, tag)

    def GetEntityTags(self):
        """
        获取所有标签
        :return: 标签副本
        :rtype: list[str]
        """
        return pvz.serverentity.GetEntityTags(self.entityId)

    def RemoveEntityTag(self, tag):
        """
        删除标签
        :param tag: 标签名称
        :type tag: str
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.RemoveEntityTag(self.entityId, tag)
