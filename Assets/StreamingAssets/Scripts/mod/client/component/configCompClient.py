# -*- coding: utf-8 -*-
"""客户端本地配置组件"""
import pvz.clientui


class ConfigCompClient:
    """本机配置，按全局和存档分别保存"""

    def GetConfigData(self, configName, isGlobal=False):
        """
        读取本机配置
        :param configName: 由字母、数字和下划线组成的配置名
        :type configName: str
        :param isGlobal: 是否为全局配置
        :type isGlobal: bool
        :return: 缺失时返回空字典
        :rtype: dict
        """
        return pvz.clientui.GetConfigData(configName, isGlobal)

    def SetConfigData(self, configName, value, isGlobal=False):
        """
        保存本机配置
        :param configName: 由字母、数字和下划线组成的配置名
        :type configName: str
        :param value: 配置字典
        :type value: dict
        :param isGlobal: 是否为全局配置
        :type isGlobal: bool
        :return: 是否成功
        :rtype: bool
        """
        return pvz.clientui.SetConfigData(configName, isGlobal, value)
