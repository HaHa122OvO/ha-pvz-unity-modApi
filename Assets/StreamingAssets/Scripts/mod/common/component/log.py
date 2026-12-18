# -*- coding: utf-8 -*-
"""两端的引擎日志接口"""
from mod.common import log


class LogComponent:
    """向 Unity 输出日志"""

    def Log(self, message):
        """
        向 Unity 控制台及玩家日志输出消息
        :param message: 日志内容
        :type message: str
        :return: 无返回值
        :rtype: None
        """
        log.WriteLog(log.INFO, message)

    def LogWarning(self, message):
        """
        向 Unity 输出警告
        :param message: 警告内容
        :type message: str
        :return: 无返回值
        :rtype: None
        """
        log.WriteLog(log.WARNING, message)

    def LogError(self, message):
        """
        记录错误，不会暂停当前对局
        :param message: 错误内容
        :type message: str
        :return: 无返回值
        :rtype: None
        """
        log.WriteLog(log.ERROR, message)
