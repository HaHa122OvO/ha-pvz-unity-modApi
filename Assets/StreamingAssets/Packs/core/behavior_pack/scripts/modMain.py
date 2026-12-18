# -*- coding: utf-8 -*-
"""内置模组入口"""
from mod.common.mod import Mod


@Mod.Binding(name="core", version="1.0.0")
class GardenMod:
    """注册关卡逻辑与画面显示系统"""

    @Mod.InitServer()
    def InitServer(self):
        """
        注册服务端关卡系统
        :return: 无返回值
        :rtype: None
        """
        import mod.server.extraServerApi as serverApi
        serverApi.RegisterSystem("core", "game", "scripts.server.game.Game")

    @Mod.InitClient()
    def InitClient(self):
        """
        注册客户端显示系统
        :return: 无返回值
        :rtype: None
        """
        import mod.client.extraClientApi as clientApi
        clientApi.RegisterSystem("core", "display", "scripts.client.display.Display")
