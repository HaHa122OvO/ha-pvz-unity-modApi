# -*- coding: utf-8 -*-
"""客户端画布组件"""
import pvz.engine


class UIComponentClient:
    """向 Unity 画布提交当前渲染帧的绘制指令"""

    def DrawImage(self, path, x, y, width, height, angle=0, color=0xffffffff):
        """
        在本帧绘制一张图片
        :param path: PNG 或 JPG 文件的完整路径
        :type path: str|Path
        :param x: 中心点横坐标，向右为正
        :type x: float
        :param y: 中心点纵坐标，向下为正
        :type y: float
        :param width: 画布宽度
        :type width: float
        :param height: 画布高度
        :type height: float
        :param angle: 顺时针旋转角度，默认为 0
        :type angle: float
        :param color: 颜色值，格式为 0xRRGGBBAA
        :type color: int
        :return: 无返回值
        :rtype: None
        """
        pvz.engine.Emit(0, str(path), x, y, width, height, angle, color)

    def DrawEntity(self, entityId, x, y, width, height, angle=0, color=0xffffffff, previewTime=0):
        """
        用 C# 渲染控制器绘制当前逻辑帧
        :param entityId: 实体编号
        :type entityId: int
        :param x: 中心横坐标
        :type x: float
        :param y: 中心纵坐标
        :type y: float
        :param width: 宽度
        :type width: float
        :param height: 高度
        :type height: float
        :param angle: 顺时针角度
        :type angle: float
        :param color: 颜色值，格式为 0xRRGGBBAA
        :type color: int
        :param previewTime: 开战前额外播放待机动画的秒数
        :type previewTime: float
        :return: 实体存在并提交绘制时为 True
        :rtype: bool
        """
        from mod.client.ui.nativeUI import NativeUI
        return bool(NativeUI(8, entityId=int(entityId), x=x, y=y, width=width, height=height,
                             angle=angle, color=color, previewTime=previewTime))

    def DrawRect(self, x, y, width, height, color):
        """
        在本帧绘制纯色矩形
        :param x: 中心点横坐标，向右为正
        :type x: float
        :param y: 中心点纵坐标，向下为正
        :type y: float
        :param width: 画布宽度
        :type width: float
        :param height: 画布高度
        :type height: float
        :param color: 颜色值，格式为 0xRRGGBBAA
        :type color: int
        :return: 无返回值
        :rtype: None
        """
        self.DrawImage("", x, y, width, height, color=color)

    def DrawText(self, value, x, y, size=21, color=0xfff6cdff):
        """
        在本帧绘制居中的文字
        :param value: 需要显示的内容
        :type value: str|int|float
        :param x: 中心点横坐标，向右为正
        :type x: float
        :param y: 中心点纵坐标，向下为正
        :type y: float
        :param size: 字号，默认 21
        :type size: int
        :param color: 颜色值，格式为 0xRRGGBBAA
        :type color: int
        :return: 无返回值
        :rtype: None
        """
        pvz.engine.Emit(1, str(value), x, y, 320, 60, size, color)
