# -*- coding: utf-8 -*-
"""原生界面代理基类"""


class CustomUIScreenProxy:
    """原生界面创建后收到回调，重开关卡时创建新代理"""

    def __init__(self, screenName, screenNode):
        """
        保存界面名称和节点
        :param screenName: 完整界面名
        :type screenName: str
        :param screenNode: 界面节点
        :type screenNode: ScreenNode
        :return: 无返回值
        :rtype: None
        """
        self.screenName = screenName
        self.screenNode = screenNode

    def GetScreenNode(self):
        """
        获取原生界面
        :return: 当前代理绑定的界面节点
        :rtype: ScreenNode
        """
        return self.screenNode

    def OnCreate(self):
        """
        界面创建时执行
        :return: 无返回值
        :rtype: None
        """

    def OnTick(self):
        """
        原生界面每次渲染前执行，包括暂停期间
        :return: 无返回值
        :rtype: None
        """

    def OnDestroy(self):
        """
        界面销毁前执行
        :return: 无返回值
        :rtype: None
        """
