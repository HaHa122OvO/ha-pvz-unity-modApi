# -*- coding: utf-8 -*-
"""模组系统与事件监听"""
from mod import runtime
from mod.common.bridge import Call


class BaseSystem:
    """两端系统共用的事件接口和生命周期方法"""

    def __init__(self, namespace, systemName):
        """
        初始化系统，子类重写时需要先调用父类构造方法
        :param namespace: 模组命名空间
        :type namespace: str
        :param systemName: 系统名称
        :type systemName: str
        :return: 无返回值
        :rtype: None
        """
        self.namespace = namespace
        self.systemName = systemName
        self.folder = runtime.engine().active_pack

    def ListenForEvent(self, namespace, systemName, eventName, instance, func, priority=0):
        """
        监听当前端指定来源的事件
        :param namespace: 事件来源的命名空间
        :type namespace: str
        :param systemName: 发出事件的系统名称
        :type systemName: str
        :param eventName: 事件名称
        :type eventName: str
        :param instance: 回调所属的实例，通常传 self
        :type instance: object
        :param func: 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典
        :type func: Callable
        :param priority: 回调优先级，默认 0，值越大越先执行
        :type priority: int
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().listen(self.side, namespace, systemName, eventName, instance, func, priority, self)

    def UnListenForEvent(self, namespace, systemName, eventName, instance, func, priority=0):
        """
        取消事件监听，参数需与注册时一致
        :param namespace: 事件来源的命名空间
        :type namespace: str
        :param systemName: 发出事件的系统名称
        :type systemName: str
        :param eventName: 事件名称
        :type eventName: str
        :param instance: 回调所属的实例，通常传 self
        :type instance: object
        :param func: 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典
        :type func: Callable
        :param priority: 回调优先级，默认 0，值越大越先执行
        :type priority: int
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().unlisten(self.side, namespace, systemName, eventName, instance, func, priority, self)

    def UnListenAllEvents(self):
        """
        取消当前系统在本端注册的全部事件监听，包括委托给其他实例的回调
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().unlisten_all(self.side, self)

    def CreateEventData(self):
        """
        创建新的事件参数字典
        :return: 独立的空字典
        :rtype: dict
        """
        return {}

    def BroadcastEvent(self, eventName, eventData):
        """
        向当前端广播本系统的自定义事件
        :param eventName: 事件名称
        :type eventName: str
        :param eventData: 传给各监听器的同一个参数字典
        :type eventData: dict
        :return: 所有回调处理后的事件参数
        :rtype: dict
        """
        return runtime.engine().dispatch(self.side, self.namespace, self.systemName, eventName, eventData)

    def Update(self):
        """
        每 1/30 游戏秒调用一次，暂停、等待开局和结算期间停止调用
        :return: 无返回值
        :rtype: None
        """
        pass

    def Destroy(self):
        """
        离开场景销毁系统时调用，用于释放本系统持有的资源
        :return: 无返回值
        :rtype: None
        """
        pass


class ServerSystem(BaseSystem):
    """所有服务端模组系统的基类"""

    side = "Server"

    def NotifyToClient(self, targetId, eventName, eventData):
        """
        向指定玩家的客户端发送事件
        :param targetId: 玩家 ID
        :type targetId: str
        :param eventName: 事件名
        :type eventName: str
        :param eventData: 可序列化为 JSON 的事件字典
        :type eventData: dict
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().SendEvent(self, targetId, eventName, eventData)

    def BroadcastToAllClient(self, eventName, eventData):
        """
        将事件发给所有已连接客户端
        :param eventName: 事件名
        :type eventName: str
        :param eventData: 可序列化为 JSON 的事件字典
        :type eventData: dict
        :return: 无返回值
        :rtype: None
        """
        runtime.engine().SendEvent(self, None, eventName, eventData)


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
        return Call("CreateClientEntityByTypeStr", engineTypeStr, pos, rot)

    def DestroyClientEntity(self, entityId):
        """
        销毁客户端实体，传战斗实体 ID 时不执行操作
        :param entityId: 当前对局的实体实例 ID，支持整数或数字字符串
        :type entityId: int|str
        :return: 无返回值，不删除服务端战斗实体
        :rtype: None
        """
        Call("DestroyClientEntity", entityId)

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
