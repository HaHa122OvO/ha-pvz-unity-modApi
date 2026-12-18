# -*- coding: utf-8 -*-
"""客户端输入组件"""


class InputComponentClient:
    """读取 Unity 最近一次传入的画布坐标、按键和帧间隔"""

    def __init__(self):
        """
        初始化输入状态
        :return: 无返回值
        :rtype: None
        """
        self.position = (0.0, 0.0)
        self.key = 0
        self.dt = 0.0

    def GetMousePosition(self):
        """
        获取鼠标在逻辑画布中的位置
        :return: 左上角为原点的横、纵坐标
        :rtype: tuple[float, float]
        """
        return self.position

    def GetKeyDown(self):
        """
        获取本渲染帧按下的游戏按键
        :return: 0 无输入，1 左键，2 右键，3 空格或 Esc，4 铲子，5 回车，10 至 14 对应数字键 1 至 5
        :rtype: int
        """
        return self.key

    def GetDeltaTime(self):
        """
        获取 Unity 本次渲染的帧间隔
        :return: 帧间隔，单位为秒
        :rtype: float
        """
        return self.dt
