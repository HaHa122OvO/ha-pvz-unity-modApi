# -*- coding: utf-8 -*-
"""向 C# 原生界面提交绘制和点击操作"""
import pvz.clientui


def NativeUI(op, **data):
    """
    在主线程提交一条界面命令
    :param op: 界面命令编号
    :type op: int
    :param data: 命令参数
    :type data: dict
    :return: 原生命令执行结果
    :rtype: int
    """
    return pvz.clientui.Screen(op, data)


def Click(state, x, y):
    """
    通过客户端快照和指针坐标查询原生控件
    :param state: 客户端关卡快照
    :type state: SimpleNamespace
    :param x: 画布横坐标
    :type x: float
    :param y: 画布纵坐标
    :type y: float
    :return: 命中控件对应的操作码
    :rtype: int
    """
    return NativeUI(1, x=x, y=y, status=state.status)


def DrawScreen(state, x, y):
    """
    根据客户端快照绘制 HUD、鼠标提示和弹窗
    :param state: 客户端关卡快照
    :type state: SimpleNamespace
    :param x: 画布横坐标
    :type x: float
    :param y: 画布纵坐标
    :type y: float
    :return: 无返回值
    :rtype: None
    """
    NativeUI(2, x=x, y=y, status=state.status, level=state.level, wave=state.wave, waves=state.waves,
             count=state.count, total=state.total, speed=state.speed, time=state.time, sun=state.sun,
             hint=state.hint, elapsed=state.elapsed)
