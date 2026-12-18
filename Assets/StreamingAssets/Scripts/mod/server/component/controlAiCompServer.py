# -*- coding: utf-8 -*-
"""服务端行为控制组件"""
import pvz.serverentity
from mod.common.component.entity import Actor


class ControlAiCompServer(Actor):
    """控制宿主内置行为"""

    def SetBlockControlAi(self, isBlock, freezeAnim=False):
        """
        设置是否保留原生 AI
        :param isBlock: True 恢复原生 AI，False 暂停
        :type isBlock: bool
        :param freezeAnim: 暂停时同时冻结动画
        :type freezeAnim: bool
        :return: 是否成功
        :rtype: bool
        """
        return pvz.serverentity.SetBlockControlAi(self.entityId, isBlock, freezeAnim)

    def GetBlockControlAi(self):
        """
        查询原生 AI 是否保留
        :return: True 表示保留
        :rtype: bool
        """
        return pvz.serverentity.GetBlockControlAi(self.entityId)
