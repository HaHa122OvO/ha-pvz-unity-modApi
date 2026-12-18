# -*- coding: utf-8 -*-
"""服务端实体组件管理组件"""
import pvz.serverentity
from mod.common.component.entity import Actor


class EntityEventComponentServer(Actor):
    """修改单个实例的原生组件"""

    def AddActorComponent(self, componentName, componentValue):
        """
        添加或覆盖组件
        :param componentName: 行为组件名称
        :type componentName: str
        :param componentValue: 组件配置字典，直接传入字段和值
        :type componentValue: dict
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.AddActorComponent(self.entityId, componentName, componentValue)

    def RemoveActorComponent(self, componentName):
        """
        移除组件
        :param componentName: 行为组件名称
        :type componentName: str
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.RemoveActorComponent(self.entityId, componentName)

    def GetComponents(self):
        """
        获取生效组件
        :return: 当前实例的组件副本
        :rtype: dict|None
        """
        return pvz.serverentity.GetComponents(self.entityId)

    def AddActorComponentGroup(self, groupName):
        """
        添加组件组
        :param groupName: 实体定义中的组件组名
        :type groupName: str
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.AddActorComponentGroup(self.entityId, groupName)

    def RemoveActorComponentGroup(self, groupName):
        """
        移除组件组
        :param groupName: 实体定义中的组件组名
        :type groupName: str
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.RemoveActorComponentGroup(self.entityId, groupName)
