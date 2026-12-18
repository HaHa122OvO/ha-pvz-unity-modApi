# -*- coding: utf-8 -*-
"""客户端常驻图形，由 C# 绘制并管理生命周期"""
from mod.common.bridge import Call


class ShapeType:
    """二维画布上的形状枚举"""

    Box, Line, Arrow, Circle, Sphere, Text = range(6)


class Drawing:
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
        :rtype: DrawingShape|None
        """
        uid = Call("Draw", "AddBoxShape", (pos, scale, color))
        return DrawingShape(uid) if uid else None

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
        :rtype: DrawingShape|None
        """
        uid = Call("Draw", "AddLineShape", (startPos, endPos, color))
        return DrawingShape(uid) if uid else None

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
        :rtype: DrawingShape|None
        """
        uid = Call("Draw", "AddArrowShape", (startPos, endPos, color, headSegmentsNum, arrowHeadLength, radius))
        return DrawingShape(uid) if uid else None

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
        :rtype: DrawingShape|None
        """
        uid = Call("Draw", "AddCircleShape", (pos, radius, color, segmentsNum))
        return DrawingShape(uid) if uid else None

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
        :rtype: DrawingShape|None
        """
        uid = Call("Draw", "AddSphereShape", (pos, radius, color, segmentsNum))
        return DrawingShape(uid) if uid else None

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
        :rtype: DrawingShape|None
        """
        uid = Call("Draw", "AddTextShape", (pos, text, color))
        return DrawingShape(uid) if uid else None

    def RemoveAll(self):
        """
        清除本局全部绘图
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "RemoveAll", ())


class DrawingShape:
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
        value = Call("Draw", "GetBoxScale", (self.uid,))
        return tuple(value) if value is not None else None

    def SetBoxScale(self, scale):
        """
        设置图形的矩形大小
        :param scale: 宽和高
        :type scale: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetBoxScale", (self.uid, scale))

    def GetColor(self):
        """
        读取图形的颜色
        :return: 颜色，图形失效或不适用时返回 None
        :rtype: tuple[float, float, float]|None
        """
        value = Call("Draw", "GetColor", (self.uid,))
        return tuple(value) if value is not None else None

    def SetColor(self, color):
        """
        设置图形的颜色
        :param color: RGB 颜色，分量范围 0 到 1
        :type color: tuple[float, float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetColor", (self.uid, color))

    def GetEndPos(self):
        """
        读取图形的终点
        :return: 终点，图形失效或不适用时返回 None
        :rtype: tuple[float, float]|None
        """
        value = Call("Draw", "GetEndPos", (self.uid,))
        return tuple(value) if value is not None else None

    def SetEndPos(self, endPos):
        """
        设置图形的终点
        :param endPos: 画布坐标 (x, y)
        :type endPos: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetEndPos", (self.uid, endPos))

    def GetLength(self):
        """
        读取图形的箭头长度
        :return: 箭头长度，图形失效或不适用时返回 None
        :rtype: float|None
        """
        return Call("Draw", "GetLength", (self.uid,))

    def SetLength(self, length):
        """
        设置图形的箭头长度
        :param length: 箭头长度
        :type length: float
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetLength", (self.uid, length))

    def GetPos(self):
        """
        读取图形的位置或起点
        :return: 位置或起点，图形失效或不适用时返回 None
        :rtype: tuple[float, float]|None
        """
        value = Call("Draw", "GetPos", (self.uid,))
        return tuple(value) if value is not None else None

    def SetPos(self, pos):
        """
        设置图形的位置或起点
        :param pos: 画布坐标 (x, y)
        :type pos: tuple[float, float]
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetPos", (self.uid, pos))

    def GetPriority(self):
        """
        读取图形的优先级
        :return: 优先级，图形失效或不适用时返回 None
        :rtype: int|None
        """
        return Call("Draw", "GetPriority", (self.uid,))

    def SetPriority(self, priority):
        """
        设置图形的优先级
        :param priority: 越大越靠前
        :type priority: int
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetPriority", (self.uid, priority))

    def GetRadius(self):
        """
        读取图形的半径
        :return: 半径，图形失效或不适用时返回 None
        :rtype: float|None
        """
        return Call("Draw", "GetRadius", (self.uid,))

    def SetRadius(self, radius):
        """
        设置图形的半径
        :param radius: 半径
        :type radius: float
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetRadius", (self.uid, radius))

    def GetSegments(self):
        """
        读取图形的分段数
        :return: 分段数，图形失效或不适用时返回 None
        :rtype: int|None
        """
        return Call("Draw", "GetSegments", (self.uid,))

    def SetSegments(self, segments):
        """
        设置图形的分段数
        :param segments: 分段数，上限 512
        :type segments: int
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetSegments", (self.uid, segments))

    def GetText(self):
        """
        读取图形的文字
        :return: 文字，图形失效或不适用时返回 None
        :rtype: str|None
        """
        return Call("Draw", "GetText", (self.uid,))

    def SetText(self, text):
        """
        设置图形的文字
        :param text: 文本内容
        :type text: str
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetText", (self.uid, text))

    def GetType(self):
        """
        读取图形的类型
        :return: 类型，图形失效或不适用时返回 None
        :rtype: int|None
        """
        return Call("Draw", "GetType", (self.uid,))

    def GetVisible(self):
        """
        读取图形的可见性
        :return: 可见性，图形失效或不适用时返回 None
        :rtype: bool|None
        """
        return Call("Draw", "GetVisible", (self.uid,))

    def SetVisible(self, visible):
        """
        设置图形的可见性
        :param visible: 是否显示
        :type visible: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "SetVisible", (self.uid, visible))

    def Remove(self):
        """
        删除当前图形
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Draw", "Remove", (self.uid,))


class TextBoard:
    """可设置颜色、层次、旋转和实体绑定的文字面板"""

    def CreateTextBoardInWorld(self, text, textColor, boardColor=None, faceCamera=True):
        """
        创建文字面板
        :param text: 面板文字
        :type text: str
        :param textColor: RGBA 分量，范围 0 到 1
        :type textColor: tuple[float, float, float, float]
        :param boardColor: 背景 RGBA，省略时为黑色
        :type boardColor: tuple|None
        :param faceCamera: 是否始终面向屏幕
        :type faceCamera: bool
        :return: 面板编号，失败返回 None
        :rtype: int|None
        """
        return Call("TextBoard", "CreateTextBoardInWorld", (text, textColor, boardColor, faceCamera,))

    def RemoveTextBoard(self, boardId):
        """
        删除文字面板
        :param boardId: 面板编号
        :type boardId: int
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "RemoveTextBoard", (boardId,))

    def SetBoardBackgroundColor(self, boardId, backgroundColor):
        """
        设置面板背景色
        :param boardId: 面板编号
        :type boardId: int
        :param backgroundColor: RGBA 分量，范围 0 到 1
        :type backgroundColor: tuple[float, float, float, float]
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardBackgroundColor", (boardId, backgroundColor,))

    def SetBoardBindEntity(self, boardId, bindEntityId, offset=(0, 0), rot=0):
        """
        绑定实体或本地指针
        :param boardId: 面板编号
        :type boardId: int
        :param bindEntityId: 目标实例，传 None 解除绑定
        :type bindEntityId: int|str|None
        :param offset: 偏移或解绑后的绝对坐标
        :type offset: tuple[float, float]
        :param rot: 顺时针角度
        :type rot: float
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardBindEntity", (boardId, bindEntityId, offset, rot,))

    def SetBoardDepthTest(self, boardId, depthTest):
        """
        设置遮挡关系
        :param boardId: 面板编号
        :type boardId: int
        :param depthTest: 开启时绘制在实体后方
        :type depthTest: bool
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardDepthTest", (boardId, depthTest,))

    def SetBoardFaceCamera(self, boardId, faceCamera=True):
        """
        设置是否保持正向
        :param boardId: 面板编号
        :type boardId: int
        :param faceCamera: 是否始终面向屏幕
        :type faceCamera: bool
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardFaceCamera", (boardId, faceCamera,))

    def SetBoardPos(self, boardId, pos):
        """
        设置面板位置，已绑定时为相对偏移
        :param boardId: 面板编号
        :type boardId: int
        :param pos: 二维画布坐标
        :type pos: tuple[float, float]
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardPos", (boardId, pos,))

    def SetBoardRot(self, boardId, rot):
        """
        设置旋转角，关闭朝向屏幕后生效
        :param boardId: 面板编号
        :type boardId: int
        :param rot: 顺时针角度
        :type rot: float
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardRot", (boardId, rot,))

    def SetBoardScale(self, boardId, scale):
        """
        设置面板缩放
        :param boardId: 面板编号
        :type boardId: int
        :param scale: 横纵缩放，均需大于零
        :type scale: tuple[float, float]
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardScale", (boardId, scale,))

    def SetBoardTextColor(self, boardId, textColor):
        """
        设置文字颜色
        :param boardId: 面板编号
        :type boardId: int
        :param textColor: RGBA 分量，范围 0 到 1
        :type textColor: tuple[float, float, float, float]
        :return: 设置是否成功
        :rtype: bool
        """
        return Call("TextBoard", "SetBoardTextColor", (boardId, textColor,))

    def SetText(self, boardId, text):
        """
        修改文字面板内容
        :param boardId: 文字面板 ID
        :type boardId: int
        :param text: 文字内容
        :type text: str
        :return: 是否修改成功
        :rtype: bool
        """
        return Call("TextBoard", "SetText", (boardId, text,))
