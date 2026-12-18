# -*- coding: utf-8 -*-
"""客户端图形组件"""
import pvz.clientui


class DrawingShapeCompClient:
    """只保存 C# 图形编号"""

    def __init__(self, uid):
        """
        绑定宿主分配的图形编号
        :param uid: 宿主分配的实例编号
        :type uid: int
        :return: 无返回值
        :rtype: None
        """
        self.uid = uid

    def GetBoxScale(self):
        """
        读取图形的矩形大小
        :return: 矩形大小，图形失效或不适用时返回 None
        :rtype: tuple[float, float]|None
        """
        value = pvz.clientui.Draw("GetBoxScale", (self.uid,))
        return tuple(value) if value is not None else None

    def SetBoxScale(self, scale):
        """
        设置图形的矩形大小
        :param scale: 宽和高
        :type scale: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetBoxScale", (self.uid, scale))

    def GetColor(self):
        """
        读取图形的颜色
        :return: 颜色，图形失效或不适用时返回 None
        :rtype: tuple[float, float, float]|None
        """
        value = pvz.clientui.Draw("GetColor", (self.uid,))
        return tuple(value) if value is not None else None

    def SetColor(self, color):
        """
        设置图形的颜色
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetColor", (self.uid, color))

    def GetEndPos(self):
        """
        读取图形的终点
        :return: 终点，图形失效或不适用时返回 None
        :rtype: tuple[float, float]|None
        """
        value = pvz.clientui.Draw("GetEndPos", (self.uid,))
        return tuple(value) if value is not None else None

    def SetEndPos(self, endPos):
        """
        设置图形的终点
        :param endPos: 画布坐标 (x, y)
        :type endPos: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetEndPos", (self.uid, endPos))

    def GetLength(self):
        """
        读取图形的箭头长度
        :return: 箭头长度，图形失效或不适用时返回 None
        :rtype: float|None
        """
        return pvz.clientui.Draw("GetLength", (self.uid,))

    def SetLength(self, length):
        """
        设置图形的箭头长度
        :param length: 箭头长度
        :type length: float
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetLength", (self.uid, length))

    def GetPos(self):
        """
        读取图形的位置或起点
        :return: 位置或起点，图形失效或不适用时返回 None
        :rtype: tuple[float, float]|None
        """
        value = pvz.clientui.Draw("GetPos", (self.uid,))
        return tuple(value) if value is not None else None

    def SetPos(self, pos):
        """
        设置图形的位置或起点
        :param pos: 画布坐标 (x, y)
        :type pos: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetPos", (self.uid, pos))

    def GetPriority(self):
        """
        读取图形的优先级
        :return: 优先级，图形失效或不适用时返回 None
        :rtype: int|None
        """
        return pvz.clientui.Draw("GetPriority", (self.uid,))

    def SetPriority(self, priority):
        """
        设置图形的优先级
        :param priority: 越大越靠前
        :type priority: int
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetPriority", (self.uid, priority))

    def GetRadius(self):
        """
        读取图形的半径
        :return: 半径，图形失效或不适用时返回 None
        :rtype: float|None
        """
        return pvz.clientui.Draw("GetRadius", (self.uid,))

    def SetRadius(self, radius):
        """
        设置图形的半径
        :param radius: 半径
        :type radius: float
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetRadius", (self.uid, radius))

    def GetSegments(self):
        """
        读取图形的分段数
        :return: 分段数，图形失效或不适用时返回 None
        :rtype: int|None
        """
        return pvz.clientui.Draw("GetSegments", (self.uid,))

    def SetSegments(self, segments):
        """
        设置图形的分段数
        :param segments: 分段数，上限 512
        :type segments: int
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetSegments", (self.uid, segments))

    def GetText(self):
        """
        读取图形的文字
        :return: 文字，图形失效或不适用时返回 None
        :rtype: str|None
        """
        return pvz.clientui.Draw("GetText", (self.uid,))

    def SetText(self, text):
        """
        设置图形的文字
        :param text: 文本内容
        :type text: str
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetText", (self.uid, text))

    def GetType(self):
        """
        读取图形的类型
        :return: 类型，图形失效或不适用时返回 None
        :rtype: int|None
        """
        return pvz.clientui.Draw("GetType", (self.uid,))

    def GetVisible(self):
        """
        读取图形的可见性
        :return: 可见性，图形失效或不适用时返回 None
        :rtype: bool|None
        """
        return pvz.clientui.Draw("GetVisible", (self.uid,))

    def SetVisible(self, visible):
        """
        设置图形的可见性
        :param visible: 是否显示
        :type visible: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("SetVisible", (self.uid, visible))

    def Remove(self):
        """
        删除当前图形
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("Remove", (self.uid,))
