# -*- coding: utf-8 -*-
"""阳光奖励模组入口"""
from mod.common.mod import Mod
import mod.server.extraServerApi as serverApi


@Mod.Binding(name="sun_bonus", version="1.0.0")
class SunBonusMod:
    """注册阳光奖励系统"""

    @Mod.InitServer()
    def InitServer(self):
        """
        在服务端初始化时注册奖励系统
        :return: 无返回值
        :rtype: None
        """
        serverApi.RegisterSystem("sun_bonus", "bonus", "scripts.server.SunBonus")
