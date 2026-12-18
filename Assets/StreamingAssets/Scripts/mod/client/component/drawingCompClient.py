# -*- coding: utf-8 -*-
"""客户端绘图组件"""
import pvz.clientui
from .drawingShapeCompClient import DrawingShapeCompClient


class DrawingCompClient:
    """在战场上方绘制可修改的图形"""

    def AddBoxShape(self, pos, scale=(1, 1), color=(1, 1, 1)):
        """
        新建矩形
        :param pos: 画布坐标 (x, y)
        :type pos: tuple[float, float]
        :param scale: 宽和高
        :type scale: tuple[float, float]
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :return: 可继续修改的图形，参数无效时返回 None
        :rtype: DrawingShapeCompClient|None
        """
        uid = pvz.clientui.Draw("AddBoxShape", (pos, scale, color))
        return DrawingShapeCompClient(uid) if uid else None

    def AddLineShape(self, startPos, endPos, color=(1, 1, 1)):
        """
        新建线段
        :param startPos: 画布坐标 (x, y)
        :type startPos: tuple[float, float]
        :param endPos: 画布坐标 (x, y)
        :type endPos: tuple[float, float]
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :return: 可继续修改的图形，参数无效时返回 None
        :rtype: DrawingShapeCompClient|None
        """
        uid = pvz.clientui.Draw("AddLineShape", (startPos, endPos, color))
        return DrawingShapeCompClient(uid) if uid else None

    def AddArrowShape(self, startPos, endPos, color=(1, 1, 1), headSegmentsNum=20, arrowHeadLength=1, radius=.5):
        """
        新建箭头
        :param startPos: 画布坐标 (x, y)
        :type startPos: tuple[float, float]
        :param endPos: 画布坐标 (x, y)
        :type endPos: tuple[float, float]
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :param headSegmentsNum: 分段数，上限 512
        :type headSegmentsNum: int
        :param arrowHeadLength: 箭头长度
        :type arrowHeadLength: float
        :param radius: 半径
        :type radius: float
        :return: 可继续修改的图形，参数无效时返回 None
        :rtype: DrawingShapeCompClient|None
        """
        uid = pvz.clientui.Draw("AddArrowShape", (startPos, endPos, color, headSegmentsNum, arrowHeadLength, radius))
        return DrawingShapeCompClient(uid) if uid else None

    def AddCircleShape(self, pos, radius, color=(1, 1, 1), segmentsNum=20):
        """
        新建圆
        :param pos: 画布坐标 (x, y)
        :type pos: tuple[float, float]
        :param radius: 半径
        :type radius: float
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :param segmentsNum: 分段数，上限 512
        :type segmentsNum: int
        :return: 可继续修改的图形，参数无效时返回 None
        :rtype: DrawingShapeCompClient|None
        """
        uid = pvz.clientui.Draw("AddCircleShape", (pos, radius, color, segmentsNum))
        return DrawingShapeCompClient(uid) if uid else None

    def AddSphereShape(self, pos, radius, color=(1, 1, 1), segmentsNum=20):
        """
        新建球体线框投影
        :param pos: 画布坐标 (x, y)
        :type pos: tuple[float, float]
        :param radius: 半径
        :type radius: float
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :param segmentsNum: 分段数，上限 512
        :type segmentsNum: int
        :return: 可继续修改的图形，参数无效时返回 None
        :rtype: DrawingShapeCompClient|None
        """
        uid = pvz.clientui.Draw("AddSphereShape", (pos, radius, color, segmentsNum))
        return DrawingShapeCompClient(uid) if uid else None

    def AddTextShape(self, pos, text, color=(1, 1, 1)):
        """
        新建文字
        :param pos: 画布坐标 (x, y)
        :type pos: tuple[float, float]
        :param text: 文本内容
        :type text: str
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :return: 可继续修改的图形，参数无效时返回 None
        :rtype: DrawingShapeCompClient|None
        """
        uid = pvz.clientui.Draw("AddTextShape", (pos, text, color))
        return DrawingShapeCompClient(uid) if uid else None

    def RemoveAll(self):
        """
        清除本局全部绘图
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Draw("RemoveAll", ())
