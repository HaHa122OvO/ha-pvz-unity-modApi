# -*- coding: utf-8 -*-
"""服务端状态效果组件"""
import pvz.serverentity
from mod.common.component.effect import EffectQuery


class EffectComponentServer(EffectQuery):
    """通过 C# 管理实体状态效果"""

    def GetLoadEffects(self):
        """
        获取所有行为包已加载的状态效果
        :return: 状态效果标识符列表
        :rtype: list[str]
        """
        return pvz.serverentity.GetLoadEffects()

    def AddEffectToEntity(self, effectName, duration, amplifier=0, showParticles=True):
        """
        添加或刷新效果，低等级或同等级且时间不更长时仅更新粒子开关
        :param effectName: 状态效果标识符
        :type effectName: str
        :param duration: 持续秒数，零表示瞬时效果
        :type duration: float
        :param amplifier: 额外等级，范围为 0 至 255
        :type amplifier: int
        :param showParticles: 是否显示粒子
        :type showParticles: bool
        :return: 是否新增、刷新或触发瞬时效果
        :rtype: bool
        """
        return pvz.serverentity.AddEffectToEntity(self._id, effectName, duration, amplifier, showParticles)

    def RemoveEffectFromEntity(self, effectName):
        """
        移除指定的状态效果
        :param effectName: 状态效果标识符
        :type effectName: str
        :return: 是否移除成功
        :rtype: bool
        """
        return pvz.serverentity.RemoveEffectFromEntity(self._id, effectName)
