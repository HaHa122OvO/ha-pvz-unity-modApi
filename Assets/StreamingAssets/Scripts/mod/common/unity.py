# -*- coding: utf-8 -*-
"""Unity 画布、音频、输入与日志组件"""
import _unity
from . import log
from .bridge import Call


class UIComponent:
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
        _unity.emit(0, str(path), x, y, width, height, angle, color)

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
        from mod.client.screen import NativeUI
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
        _unity.emit(1, str(value), x, y, 320, 60, size, color)


class CustomAudioComponent:
    """控制 Unity 内置音频播放"""

    def PlaySound(self, name, volume=.4):
        """
        播放一次音效
        :param name: Resources/Garden 下不带扩展名的音频名称
        :type name: str
        :param volume: 音量，默认 0.4，负数按 0 处理
        :type volume: float
        :return: 无返回值
        :rtype: None
        """
        _unity.emit(2, name, 0, 0, 0, 0, max(0, volume), 0)

    def PlayMusic(self, name):
        """
        切换并循环播放背景音乐
        :param name: Resources/Garden 下不带扩展名的音频名称
        :type name: str
        :return: 无返回值
        :rtype: None
        """
        _unity.emit(2, name, 0, 0, 0, 0, -1, 0)


    def DisableOriginMusic(self, disable):
        """
        控制原生背景音乐
        :param disable: True 暂停，False 恢复
        :type disable: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Audio", "DisableOriginMusic", (disable,))

    def PlayCustomMusic(self, name, pos, volume, pitch, loop, entityId=None):
        """
        播放场景音效
        :param name: 声音资源名称
        :type name: str
        :param pos: 画布位置，绑定时为相对偏移
        :type pos: tuple[float, float]
        :param volume: 音量倍率，范围 0 到 1
        :type volume: float
        :param pitch: 音高和速度倍率，Unity 最大为 3
        :type pitch: float
        :param loop: 是否循环播放
        :type loop: bool
        :param entityId: 绑定的实体 ID
        :type entityId: int|str|None
        :return: 播放实例编号或负数错误码字符串
        :rtype: str
        """
        return Call("Audio", "PlayCustomMusic", (name, pos, volume, pitch, loop, entityId,))

    def PlayCustomUIMusic(self, name, volume, pitch, loop):
        """
        播放不受距离影响的界面音效
        :param name: 声音资源名称
        :type name: str
        :param volume: 音量倍率，范围 0 到 1
        :type volume: float
        :param pitch: 音高和速度倍率，Unity 最大为 3
        :type pitch: float
        :param loop: 是否循环播放
        :type loop: bool
        :return: 播放实例编号或负数错误码字符串
        :rtype: str
        """
        return Call("Audio", "PlayCustomUIMusic", (name, volume, pitch, loop,))

    def PlayGlobalCustomMusic(self, name, volume, loop):
        """
        切换全局背景音乐
        :param name: 声音资源名称
        :type name: str
        :param volume: 音量倍率，范围 0 到 1
        :type volume: float
        :param loop: 是否循环播放
        :type loop: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Audio", "PlayGlobalCustomMusic", (name, volume, loop,))

    def SetCustomMusicLoop(self, name, loop):
        """
        按名称设置循环
        :param name: 声音资源名称
        :type name: str
        :param loop: 是否循环播放
        :type loop: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Audio", "SetCustomMusicLoop", (name, loop,))

    def SetCustomMusicLoopById(self, musicId, loop):
        """
        按播放编号设置循环
        :param musicId: 播放实例编号
        :type musicId: str
        :param loop: 是否循环播放
        :type loop: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Audio", "SetCustomMusicLoopById", (musicId, loop,))

    def StopCustomMusic(self, name=None, fadeOutTime=0):
        """
        按资源名称停止播放
        :param name: 资源名称，省略时停止原生背景音乐
        :type name: str|None
        :param fadeOutTime: 淡出秒数，0 表示立即停止
        :type fadeOutTime: float
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Audio", "StopCustomMusic", (name, fadeOutTime,))

    def StopCustomMusicById(self, musicId, fadeOutTime=0):
        """
        停止指定的播放实例
        :param musicId: 播放实例编号
        :type musicId: str
        :param fadeOutTime: 淡出秒数，0 表示立即停止
        :type fadeOutTime: float
        :return: 操作是否成功
        :rtype: bool
        """
        return Call("Audio", "StopCustomMusicById", (musicId, fadeOutTime,))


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


class InputComponent:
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
