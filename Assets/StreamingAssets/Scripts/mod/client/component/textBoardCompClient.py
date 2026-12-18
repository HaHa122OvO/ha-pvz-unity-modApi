# -*- coding: utf-8 -*-
"""客户端文字面板组件"""
import pvz.clientui


class TextBoardComponentClient:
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
        return pvz.clientui.TextBoard("CreateTextBoardInWorld", (text, textColor, boardColor, faceCamera,))

    def RemoveTextBoard(self, boardId):
        """
        删除文字面板
        :param boardId: 面板编号
        :type boardId: int
        :return: 设置是否成功
        :rtype: bool
        """
        return pvz.clientui.TextBoard("RemoveTextBoard", (boardId,))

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
        return pvz.clientui.TextBoard("SetBoardBackgroundColor", (boardId, backgroundColor,))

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
        return pvz.clientui.TextBoard("SetBoardBindEntity", (boardId, bindEntityId, offset, rot,))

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
        return pvz.clientui.TextBoard("SetBoardDepthTest", (boardId, depthTest,))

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
        return pvz.clientui.TextBoard("SetBoardFaceCamera", (boardId, faceCamera,))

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
        return pvz.clientui.TextBoard("SetBoardPos", (boardId, pos,))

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
        return pvz.clientui.TextBoard("SetBoardRot", (boardId, rot,))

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
        return pvz.clientui.TextBoard("SetBoardScale", (boardId, scale,))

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
        return pvz.clientui.TextBoard("SetBoardTextColor", (boardId, textColor,))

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
        return pvz.clientui.TextBoard("SetText", (boardId, text,))
