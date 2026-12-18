# -*- coding: utf-8 -*-
"""服务端附加数据组件"""
import pvz.serverentity
from mod.common.component.entity import Actor


class ExDataCompServer(Actor):
    """实体数据随实体释放，关卡数据写入本机存档"""

    def SetExtraData(self, key, value, autoSave=True):
        """
        写入额外数据
        :param key: 自定义数据键名
        :type key: str
        :param value: 可序列化为 JSON 的值
        :type value: object
        :param autoSave: 是否立即保存
        :type autoSave: bool
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.SetExtraData(self.entityId, key, value, autoSave)

    def GetExtraData(self, key):
        """
        按键读取
        :param key: 自定义数据键名
        :type key: str
        :return: 值，缺失时返回 None
        :rtype: object
        """
        return pvz.serverentity.GetExtraData(self.entityId, key)

    def GetWholeExtraData(self):
        """
        获取所有额外数据
        :return: 数据副本
        :rtype: dict|None
        """
        return pvz.serverentity.GetWholeExtraData(self.entityId)

    def SaveExtraData(self):
        """
        提交批量修改
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.SaveExtraData(self.entityId)

    def CleanExtraData(self, key):
        """
        清除指定数据
        :param key: 自定义数据键名
        :type key: str
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.CleanExtraData(self.entityId, key)
