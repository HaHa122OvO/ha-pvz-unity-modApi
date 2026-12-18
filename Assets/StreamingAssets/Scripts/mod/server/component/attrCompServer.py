# -*- coding: utf-8 -*-
"""服务端属性组件"""
import pvz.engine
from mod.common.engineEnum import AttrType
from .entity import BattleEntityComponent


class AttrCompServer(BattleEntityComponent):
    """管理实体的属性操作"""

    def GetAttrValue(self, attrType):
        """
        获取实体当前的属性值
        :param attrType: 属性枚举，目前支持 AttrType.HEALTH
        :type attrType: int
        :return: 属性值，实体或属性不存在时返回 None
        :rtype: int|float|None
        """
        entity = self.world.entities.get(self.entity_id) if self.world else None
        if entity is None or attrType != AttrType.HEALTH:
            return None
        return entity.components.get("ha:health", {}).get("value")

    def GetAttrMaxValue(self, attrType):
        """
        获取实体属性的最大值
        :param attrType: 属性枚举，目前支持 AttrType.HEALTH
        :type attrType: int
        :return: 属性上限，实体或属性不存在时返回 None
        :rtype: int|float|None
        """
        if self.GetAttrValue(attrType) is None:
            return None
        return self.world.entities[self.entity_id].max_hp

    def SetAttrMaxValue(self, attrType, value):
        """
        修改本实例血量上限，必要时同时降低当前生命值
        :param attrType: 属性类型，目前仅支持 HEALTH
        :type attrType: int
        :param value: 新上限
        :type value: int|float
        :return: 被监听器取消或参数无效时返回 False
        :rtype: bool
        """
        from mod.common.entities import MAX_HEALTH
        if self.GetAttrValue(attrType) is None:
            return False
        unit = self.world.entities[self.entity_id]
        if not pvz.engine.EntityCommand(MAX_HEALTH, unit.id, value)[0]:
            return False
        unit.max_hp = value
        return True

    def SetAttrValue(self, attrType, value):
        """
        设置实体当前血量，最高为血量上限，降至零时移除实体
        :param attrType: 属性枚举，目前支持 AttrType.HEALTH
        :type attrType: int
        :param value: 要设置的当前值
        :type value: int|float
        :return: 设置成功返回 True，实体或属性不存在时返回 False
        :rtype: bool
        """
        limit = self.GetAttrMaxValue(attrType)
        if limit is None:
            return False
        entity = self.world.entities[self.entity_id]
        from math import isfinite
        if not isfinite(value):
            return False
        hp = self.world.runtime.SetHealth(entity.id, value)
        return hp == max(0, min(limit, value))
