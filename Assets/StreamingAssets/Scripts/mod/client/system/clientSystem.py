# -*- coding: utf-8 -*-
"""客户端模组系统"""
import pvz.clientlevel
from mod import runtime
from mod.common.system.baseSystem import BaseSystem


class ClientSystem(BaseSystem):
    """所有客户端模组系统的基类"""

    side = "Client"

    def CreateClientEntityByTypeStr(self, engineTypeStr, pos, rot=0):
        """
        创建仅当前客户端显示的实体，不占格、不参加战斗
        :param engineTypeStr: 已注册实体标识符
        :type engineTypeStr: str
        :param pos: 画布位置 (x, y)
        :type pos: tuple[float, float]
        :param rot: 顺时针旋转角度
        :type rot: float
        :return: 客户端实体 ID，创建失败返回 None
        :rtype: str|None
        """
        return pvz.clientlevel.CreateClientEntityByTypeStr(engineTypeStr, pos, rot)

    def DestroyClientEntity(self, entityId):
        """
        销毁客户端实体，传战斗实体 ID 时不执行操作
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 无返回值，不删除服务端战斗实体
        :rtype: None
        """
        pvz.clientlevel.DestroyClientEntity(entityId)

    def NotifyToServer(self, eventName, eventData):
        """
        向服务端发送操作，发送者 ID 由引擎填写
        :param eventName: 事件名
        :type eventName: str
        :param eventData: 可序列化为 JSON 的事件字典
        :type eventData: dict
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().SendEvent(self, None, eventName, eventData)
