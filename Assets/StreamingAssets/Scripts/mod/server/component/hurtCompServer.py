# -*- coding: utf-8 -*-
"""服务端受伤组件"""
import pvz.serverentity
from mod.common.engineEnum import AttrType
from .entity import BattleEntityComponent
from .attrCompServer import AttrCompServer


class HurtCompServer(BattleEntityComponent):
    """管理实体的受伤操作"""

    def ImmuneDamage(self, immune):
        """
        设置实例的伤害免疫状态，不影响脚本直接设置生命值
        :param immune: 是否免疫伤害
        :type immune: bool
        :return: 设置是否成功
        :rtype: bool
        """
        return pvz.serverentity.ImmuneDamage(self.entity_id, immune)

    def Hurt(self, damage, cause, attackerId=None, childAttackerId=None, knocked=False, customTag=""):
        """
        请求 C# 进行一次带来源的伤害结算
        :param damage: 原始伤害值
        :type damage: int|float
        :param cause: 伤害类型
        :type cause: str
        :param attackerId: 攻击者 ID
        :type attackerId: int|str|None
        :param childAttackerId: 弹体 ID
        :type childAttackerId: int|str|None
        :param knocked: 预留的击退参数，当前棋盘没有击退物理
        :type knocked: bool
        :param customTag: 在伤害与死亡事件中透传的自定义标签
        :type customTag: str
        :return: 实际扣血时为 True
        :rtype: bool
        """
        from math import isfinite
        before = AttrCompServer(self.world, self.entity_id).GetAttrValue(AttrType.HEALTH)
        if before is None or not isfinite(damage) or damage < 0:
            return False
        unit = self.world.entities[self.entity_id]
        hp = pvz.serverentity.Hurt(dict(entityId=self.entity_id, damage=damage, cause=cause,
            attackerId=int(attackerId or -1), childId=int(childAttackerId or -1), customTag=customTag))
        if hp >= before:
            return False
        unit.flash = .1
        return True
