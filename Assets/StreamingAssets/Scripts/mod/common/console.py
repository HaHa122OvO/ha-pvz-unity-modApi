# -*- coding: utf-8 -*-
"""仅供本机对局调试的 Python 控制台"""
import io
import linecache
import logging
import sys
import time
import traceback
from contextlib import redirect_stderr, redirect_stdout


class _Output(io.StringIO):
    """限制一次运行的输出，避免大量打印耗尽界面内存"""

    def write(self, value):
        """
        仅保留前 8192 个字符并标识截断位置
        :param value: 本次输出的文本
        :type value: str
        :return: 调用方写入的字符数
        :rtype: int
        """
        room = 8192 - self.tell()
        if room >= 0:
            super().write(value[:room])
            if len(value) > room:
                super().write("\n[输出已截断]")
        return len(value)


def _FormatError(exc, filename):
    """
    堆栈格式化失败时仍保留原始异常和控制台行号
    :param exc: 执行时捕获的异常
    :type exc: BaseException
    :param filename: 本端控制台的虚拟文件名
    :type filename: str
    :return: 可直接显示的错误信息
    :rtype: str
    """
    tb = exc.__traceback__.tb_next
    try:
        return "".join(traceback.format_exception(type(exc), exc, tb, limit=-12))
    except BaseException:
        # 精简运行时可能缺少计算中文显示宽度的扩展，降级时不再调用 traceback
        line = exc.lineno if isinstance(exc, SyntaxError) else None
        while tb:
            if tb.tb_frame.f_code.co_filename == filename:
                line = tb.tb_lineno
            tb = tb.tb_next
        location = f"{filename} 第 {line} 行\n" if line else ""
        try:
            message = str(exc)
        except BaseException:
            message = "无法读取异常详情"
        return f"{location}{type(exc).__name__}: {message}"


def Execute(scope, side, source):
    """
    在本端维持独立变量，捕捉标准流、日志和 Python 异常
    :param scope: 当前对局的变量字典
    :type scope: dict
    :param side: Client 或 Server
    :type side: str
    :param source: 手动输入的多行代码
    :type source: str
    :return: 执行是否成功及显示文本
    :rtype: tuple[bool, str]
    """
    output = _Output()
    logger = logging.getLogger()
    handler = logging.StreamHandler(output)
    filename = "<" + side + " console>"
    previous = sys.gettrace()
    deadline = time.monotonic() + 3

    def CheckTime(frame, event, arg):
        """在脚本字节码执行期间检测超时，无法抢占阻塞的原生函数"""
        if event == "call" and frame.f_code.co_filename == filename:
            frame.f_trace_opcodes = True
        if time.monotonic() > deadline:
            raise TimeoutError("脚本执行超过 3 秒")
        return CheckTime

    ok, error = True, ""
    try:
        logger.addHandler(handler)
        with redirect_stdout(output), redirect_stderr(output):
            if side == "Client":
                import mod.client.extraClientApi as api
            else:
                import mod.server.extraServerApi as api
            scope[side.lower() + "Api"] = api
            linecache.cache[filename] = (len(source), None, source.splitlines(True), filename)
            try:
                code = compile(source, filename, "eval")
            except SyntaxError:
                code = None
            if code is None:
                code = compile(source, filename, "exec")
            try:
                sys.settrace(CheckTime)
                result = eval(code, scope)
                if result is not None:
                    print(repr(result))
            finally:
                sys.settrace(previous)
    except BaseException as exc:
        ok = False
        error = _FormatError(exc, filename)
    finally:
        logger.removeHandler(handler)
        linecache.cache.pop(filename, None)
    text = output.getvalue()
    if error:
        text += ("\n" if text and not text.endswith("\n") else "") + error[-4096:]
    return ok, (text or "执行成功，无输出").replace("\x00", "\\0").encode("utf-8", "replace").decode("utf-8")
