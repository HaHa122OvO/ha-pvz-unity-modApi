# -*- coding: utf-8 -*-
"""两端通用的实体句柄与坐标查询"""
import pvz.entity


class Actor:
    """实体实例或关卡的组件句柄"""

    def __init__(self, entityId, client=False):
        """
        绑定实例 ID 和调用端
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :param client: 是否从客户端可见的实体中查询，默认为 False
        :type client: bool
        :return: 无返回值
        :rtype: None
        """
        self.entityId = entityId
        self.client = client

    def GetEngineTypeStr(self):
        """
        获取实体类型标识符
        :return: 带命名空间的实体类型名称，例如 core:walker，实体不存在时返回 None
        :rtype: str|None
        """
        return pvz.entity.GetEngineTypeStr(self.entityId, self.client)


class Position(Actor):
    """读取画布位置"""

    def GetPos(self):
        """
        获取实体所在的二维坐标
        :return: (x, y)，实体失效时返回 None
        :rtype: tuple[float, float]|None
        """
        value = pvz.entity.GetPos(self.entityId, self.client)
        return tuple(value) if value is not None else None

    def GetRow(self):
        """
        获取实体所在的草坪行号
        :return: 从 0 开始的行号，实体不存在时返回 None
        :rtype: int|None
        """
        return pvz.entity.GetRow(self.entityId, self.client)
