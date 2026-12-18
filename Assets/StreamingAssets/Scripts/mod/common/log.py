# -*- coding: utf-8 -*-
"""将 Python 标准流和 logging 记录转发到 Unity 主线程"""
import pvz.engine
import io
import logging
from queue import Empty, SimpleQueue
import sys
from threading import RLock, get_ident

_main = get_ident()
_pending = SimpleQueue()
_installed = False
INFO, WARNING, ERROR = 3, 5, 6


def WriteLog(operation, message):
    """
    按日志级别提交消息，工作线程只负责入队
    :param operation: 3 普通、5 警告、6 错误
    :type operation: int
    :param message: 完整消息或异常堆栈
    :type message: str
    :return: 无返回值
    :rtype: None
    """
    text = str(message).replace("\x00", "\\0")
    if get_ident() == _main:
        pvz.engine.Emit(operation, text, 0, 0, 0, 0, 0, 0)
    else:
        _pending.put((operation, text))


class _UnityStream(io.TextIOBase):
    """按行拼接 print 多次写入的文本，各线程分别缓冲"""
    encoding = "utf-8"
    errors = "replace"

    def __init__(self, operation):
        """
        绑定标准流的默认日志级别
        :param operation: 对应的 Unity 操作编号
        :type operation: int
        :return: 无返回值
        :rtype: None
        """
        super().__init__()
        self.operation = operation
        self.parts = {}
        self.lock = RLock()

    def writable(self):
        """
        声明此流支持写入
        :return: 固定返回 True
        :rtype: bool
        """
        return True

    def write(self, text):
        """
        实现 Python 标准文本流的写入协议
        :param text: 待写入的文本片段
        :type text: str
        :return: 写入字符数
        :rtype: int
        """
        with self.lock:
            thread = get_ident()
            lines = (self.parts.pop(thread, "") + text).split("\n")
            tail = lines.pop()
            if tail:
                self.parts[thread] = tail
            for line in lines:
                WriteLog(self.operation, line.rstrip("\r"))
        return len(text)

    def flush(self):
        """
        提交尚未换行的文本
        :return: 无返回值
        :rtype: None
        """
        with self.lock:
            for part in self.parts.values():
                WriteLog(self.operation, part)
            self.parts.clear()


class _UnityHandler(logging.Handler):
    """将一条记录和附带的异常堆栈作为一条 Unity 消息发送"""

    def emit(self, record):
        """
        实现标准 logging 处理器接口
        :param record: 原始日志记录
        :type record: logging.LogRecord
        :return: 无返回值
        :rtype: None
        """
        operation = ERROR if record.levelno >= logging.ERROR else WARNING if record.levelno >= logging.WARNING else INFO
        try:
            WriteLog(operation, self.format(record))
        except Exception:
            self.handleError(record)


def Install():
    """
    在模组入口导入前安装转发，同一解释器只执行一次
    :return: 无返回值
    :rtype: None
    """
    global _installed
    if _installed:
        return
    sys.stdout = _UnityStream(INFO)
    sys.stderr = _UnityStream(ERROR)
    handler = _UnityHandler()
    handler.setFormatter(logging.Formatter("[%(levelname)s] %(name)s - %(message)s"))
    root = logging.getLogger()
    root.setLevel(logging.DEBUG)
    root.addHandler(handler)
    _installed = True


def Drain():
    """
    在 Unity 主线程转发工作线程日志
    :return: 无返回值
    :rtype: None
    """
    while True:
        try:
            operation, message = _pending.get_nowait()
        except Empty:
            return
        WriteLog(operation, message)


def Flush():
    """
    关闭解释器前提交所有缓冲消息
    :return: 无返回值
    :rtype: None
    """
    if _installed:
        sys.stdout.flush()
        sys.stderr.flush()
        Drain()
