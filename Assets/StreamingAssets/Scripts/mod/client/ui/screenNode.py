# -*- coding: utf-8 -*-
"""原生界面节点"""
import pvz.clientui
from .controls.baseUIControl import BaseUIControl


class ScreenNode:
    """当前对局的 ha.main 界面"""
    active = True

    def GetBaseUIControl(self, path):
        """
        按路径获取原生控件
        :param path: 例如 /pause 或 /sun
        :type path: str
        :return: 控件不存在或界面已关闭时返回 None
        :rtype: BaseUIControl|None
        """
        name = path.strip("/")
        if self.active and pvz.clientui.Screen(4, name):
            return BaseUIControl(self, name)
        return None
