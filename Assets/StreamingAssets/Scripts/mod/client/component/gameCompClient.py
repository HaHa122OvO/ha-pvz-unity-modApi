# -*- coding: utf-8 -*-
"""客户端关卡组件"""
import pvz.clientlevel
from mod.common.component.game import GameServices


class GameComponentClient(GameServices):
    """访问客户端资源定义、区域查询和本地服务"""

    client = True

    def __init__(self, engine):
        """
        关联当前资源包
        :param engine: 当前模组运行时
        :type engine: Engine
        :return: 无返回值
        :rtype: None
        """
        self._engine = engine

    def GetClientEntityConfig(self, identifier):
        """
        读取实体的显示定义，display_name 和 description 来自当前资源包语言表
        :param identifier: 实体标识符
        :type identifier: str
        :return: 包含贴图路径和动画定义的字典，未找到返回 None
        :rtype: dict|None
        """
        return pvz.clientlevel.GetClientEntityConfig(identifier)

    def GetEntitiesAroundForClientEntity(self, entityId, radius, filters=None):
        """
        只查找附近的客户端实体
        :param entityId: 中心实体实例 ID
        :type entityId: int|str
        :param radius: 画布半径
        :type radius: float
        :param filters: 组合过滤器，省略时不过滤
        :type filters: dict|None
        :return: 命中的实体 ID 列表
        :rtype: list[str]
        """
        return pvz.clientlevel.GetEntitiesAroundForClientEntity(True, entityId, radius, filters)

    def GetFps(self):
        """
        获取当前每秒帧数
        :return: 当前每秒帧数
        :rtype: float
        """
        return pvz.clientlevel.GetFps()

    def GetClipboardContent(self):
        """
        获取系统剪贴板文本
        :return: 系统剪贴板文本
        :rtype: str|None
        """
        return pvz.clientlevel.GetClipboardContent()

    def SetClipboardContent(self, content):
        """
        设置系统剪贴板文本
        :param content: 要写入的文本
        :type content: str
        :return: 是否写入剪贴板成功
        :rtype: bool
        """
        return pvz.clientlevel.SetClipboardContent(content)
