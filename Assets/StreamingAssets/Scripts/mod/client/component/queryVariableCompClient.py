# -*- coding: utf-8 -*-
"""客户端渲染变量组件"""
import pvz.engine


class QueryVariableComponentClient:
    """客户端渲染变量，注册表由本关共享，每个实体独立保存数值"""

    def __init__(self, slots, entityId):
        """
        绑定注册表和实例
        :param slots: 已注册的变量名与原生槽位
        :type slots: dict
        :param entityId: 实例编号，零代表关卡
        :type entityId: int
        :return: 无返回值
        :rtype: None
        """
        self.slots = slots
        self.entityId = entityId

    def Register(self, variableName, defaultValue):
        """
        以关卡组件注册 query.mod. 变量，同名注册保留首个默认值
        :param variableName: 渲染变量名
        :type variableName: str
        :param defaultValue: 默认数值
        :type defaultValue: float
        :return: 是否注册成功
        :rtype: bool
        """
        from mod.client.ui.nativeUI import NativeUI
        from math import isfinite
        if self.entityId or not isinstance(variableName, str) or not isfinite(defaultValue):
            return False
        slot = NativeUI(9, name=variableName, value=float(defaultValue))
        if slot:
            self.slots[variableName] = slot
        return bool(slot)

    def Set(self, variableName, value):
        """
        设置本实体的变量
        :param variableName: 已注册变量名
        :type variableName: str
        :param value: 新数值
        :type value: float
        :return: 是否设置成功
        :rtype: bool
        """
        from mod.common.entities import QUERY
        slot = self.slots.get(variableName)
        return bool(slot and self.entityId and pvz.engine.EntityCommand(QUERY, self.entityId, slot, 1, value))

    def Get(self, variableName):
        """
        获取变量当前值，未设置时返回注册默认值
        :param variableName: 变量名
        :type variableName: str
        :return: 数值，未注册或实体不存在时为 None
        :rtype: float|None
        """
        from mod.common.entities import QUERY
        slot = self.slots.get(variableName)
        result = slot and pvz.engine.EntityCommand(QUERY, self.entityId, slot)
        return result[0] if result else None
