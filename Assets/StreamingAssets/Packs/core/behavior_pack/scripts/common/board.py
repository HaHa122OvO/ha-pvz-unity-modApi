# -*- coding: utf-8 -*-
"""双端共用的棋盘坐标计算"""
LEFT, TOP = 174, 78


def Center(row, col):
    """
    计算指定格子的中心位置
    :param row: 行号，从 0 到 4
    :type row: int
    :param col: 列号，从 0 到 8
    :type col: int
    :return: 逻辑画布上的横、纵坐标
    :rtype: tuple[int, int]
    """
    return LEFT + 40 + 80 * col, TOP + 50 + 99 * row



def GetCell(x, y):
    """
    将逻辑坐标转换为棋盘格
    :param x: 横坐标
    :type x: float
    :param y: 纵坐标
    :type y: float
    :return: 行号和列号，棋盘外返回 None
    :rtype: tuple[int, int]|None
    """
    row, col = int((y - TOP) // 99), int((x - LEFT) // 80)
    return (row, col) if 0 <= row < 5 and 0 <= col < 9 else None
