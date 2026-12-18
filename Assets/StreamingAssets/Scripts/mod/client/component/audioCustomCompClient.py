# -*- coding: utf-8 -*-
"""客户端音频组件"""
import pvz.clientui
import pvz.engine


class AudioCustomComponentClient:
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
        pvz.engine.Emit(2, name, 0, 0, 0, 0, max(0, volume), 0)

    def PlayMusic(self, name):
        """
        切换并循环播放背景音乐
        :param name: Resources/Garden 下不带扩展名的音频名称
        :type name: str
        :return: 无返回值
        :rtype: None
        """
        pvz.engine.Emit(2, name, 0, 0, 0, 0, -1, 0)


    def DisableOriginMusic(self, disable):
        """
        控制原生背景音乐
        :param disable: True 暂停，False 恢复
        :type disable: bool
        :return: 操作是否成功
        :rtype: bool
        """
        return pvz.clientui.Audio("DisableOriginMusic", (disable,))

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
        return pvz.clientui.Audio("PlayCustomMusic", (name, pos, volume, pitch, loop, entityId,))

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
        return pvz.clientui.Audio("PlayCustomUIMusic", (name, volume, pitch, loop,))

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
        return pvz.clientui.Audio("PlayGlobalCustomMusic", (name, volume, loop,))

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
        return pvz.clientui.Audio("SetCustomMusicLoop", (name, loop,))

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
        return pvz.clientui.Audio("SetCustomMusicLoopById", (musicId, loop,))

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
        return pvz.clientui.Audio("StopCustomMusic", (name, fadeOutTime,))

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
        return pvz.clientui.Audio("StopCustomMusicById", (musicId, fadeOutTime,))
