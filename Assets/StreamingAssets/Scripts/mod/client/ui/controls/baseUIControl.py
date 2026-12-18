# -*- coding: utf-8 -*-
"""原生界面基础控件"""
from ..nativeUI import NativeUI


class BaseUIControl:
    """绑定到当前原生界面的控件"""

    def __init__(self, screen, name):
        """
        记录所属界面和控件名
        :param screen: 当前原生界面
        :type screen: ScreenNode
        :param name: 控件名
        :type name: str
        :return: 无返回值
        :rtype: None
        """
        self.screen = screen
        self.name = name

    def _Change(self, prop, **data):
        """
        界面销毁后，旧控件不可修改新界面
        :param prop: 原生控件属性名
        :type prop: str
        :param data: 命令参数
        :type data: dict
        :return: 是否修改成功
        :rtype: bool
        """
        return self.screen.active and bool(NativeUI(3, name=self.name, prop=prop, **data))

    def SetVisible(self, visible):
        """
        设置控件是否参与绘制和点击检测
        :param visible: True 表示按界面条件显示
        :type visible: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("visible", value="1" if visible else "0")

    def SetPosition(self, position):
        """
        移动控件中心和点击区域
        :param position: 从画布左上角起算的横纵坐标
        :type position: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("offset", pair=position)

    def SetSize(self, size):
        """
        修改控件尺寸
        :param size: 宽、高
        :type size: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return len(size) == 2 and min(size) > 0 and self._Change("size", pair=size)

    def SetText(self, text):
        """
        覆盖标签或按钮的文本
        :param text: 新文字，传 None 恢复动态文字
        :type text: str|None
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("text", value=text)

    def SetSprite(self, texture):
        """
        修改图片或按钮贴图
        :param texture: 原生资源包 textures 下不含扩展名的图片名
        :type texture: str
        :return: 操作是否成功
        :rtype: bool
        """
        return self._Change("texture", value=texture)
