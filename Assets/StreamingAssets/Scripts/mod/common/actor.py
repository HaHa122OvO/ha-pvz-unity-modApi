# -*- coding: utf-8 -*-
"""实体组件和额外数据的宿主接口"""
from .bridge import Call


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
        return Call("GetEngineTypeStr", self.entityId, self.client)


class Position(Actor):
    """读取画布位置"""

    def GetPos(self):
        """
        获取实体所在的二维坐标
        :return: (x, y)，实体失效时返回 None
        :rtype: tuple[float, float]|None
        """
        value = Call("GetPos", self.entityId, self.client)
        return tuple(value) if value is not None else None

    def GetRow(self):
        """
        获取实体所在的草坪行号
        :return: 从 0 开始的行号，实体不存在时返回 None
        :rtype: int|None
        """
        return Call("GetRow", self.entityId, self.client)


class ServerPosition(Position):
    """由宿主校验目标位置并同步棋盘占位"""

    def SetPos(self, pos):
        """
        将实体移动到指定位置，植物不能占用其他植物所在的格子
        :param pos: 画布位置 (x, y)
        :type pos: tuple[float, float]
        :return: 是否成功
        :rtype: bool
        """
        return Call("SetPos", self.entityId, pos)


class Tags(Actor):
    """管理本局实例标签"""

    def AddEntityTag(self, tag):
        """
        添加标签
        :param tag: 标签名称
        :type tag: str
        :return: 是否成功
        :rtype: bool
        """
        return Call("AddEntityTag", self.entityId, tag)

    def EntityHasTag(self, tag):
        """
        判断是否拥有标签
        :param tag: 标签名称
        :type tag: str
        :return: 是否拥有
        :rtype: bool
        """
        return Call("EntityHasTag", self.entityId, tag)

    def GetEntityTags(self):
        """
        获取所有标签
        :return: 标签副本
        :rtype: list[str]
        """
        return Call("GetEntityTags", self.entityId)

    def RemoveEntityTag(self, tag):
        """
        删除标签
        :param tag: 标签名称
        :type tag: str
        :return: 是否成功
        :rtype: bool
        """
        return Call("RemoveEntityTag", self.entityId, tag)


class ControlAi(Actor):
    """控制宿主内置行为"""

    def SetBlockControlAi(self, isBlock, freezeAnim=False):
        """
        设置是否保留原生 AI
        :param isBlock: True 恢复原生 AI，False 暂停
        :type isBlock: bool
        :param freezeAnim: 暂停时同时冻结动画
        :type freezeAnim: bool
        :return: 是否成功
        :rtype: bool
        """
        return Call("SetBlockControlAi", self.entityId, isBlock, freezeAnim)

    def GetBlockControlAi(self):
        """
        查询原生 AI 是否保留
        :return: True 表示保留
        :rtype: bool
        """
        return Call("GetBlockControlAi", self.entityId)


class EntityEvent(Actor):
    """修改单个实例的原生组件"""

    def AddActorComponent(self, componentName, componentValue):
        """
        添加或覆盖组件
        :param componentName: 行为组件名称
        :type componentName: str
        :param componentValue: 组件配置的 JSON 对象字符串
        :type componentValue: str
        :return: 是否成功
        :rtype: bool
        """
        return Call("AddActorComponent", self.entityId, componentName, componentValue)

    def RemoveActorComponent(self, componentName):
        """
        移除组件
        :param componentName: 行为组件名称
        :type componentName: str
        :return: 是否成功
        :rtype: bool
        """
        return Call("RemoveActorComponent", self.entityId, componentName)

    def GetComponents(self):
        """
        获取生效组件
        :return: 当前实例的组件副本
        :rtype: dict|None
        """
        return Call("GetComponents", self.entityId)

    def AddActorComponentGroup(self, groupName):
        """
        添加组件组
        :param groupName: 实体定义中的组件组名
        :type groupName: str
        :return: 是否成功
        :rtype: bool
        """
        return Call("AddActorComponentGroup", self.entityId, groupName)

    def RemoveActorComponentGroup(self, groupName):
        """
        移除组件组
        :param groupName: 实体定义中的组件组名
        :type groupName: str
        :return: 是否成功
        :rtype: bool
        """
        return Call("RemoveActorComponentGroup", self.entityId, groupName)


class ExtraData(Actor):
    """实体数据随实体释放，关卡数据写入本机存档"""

    def SetExtraData(self, key, value, autoSave=True):
        """
        写入额外数据
        :param key: 自定义数据键名
        :type key: str
        :param value: 可序列化为 JSON 的值
        :type value: object
        :param autoSave: 是否立即保存
        :type autoSave: bool
        :return: 是否成功
        :rtype: bool
        """
        return Call("SetExtraData", self.entityId, key, value, autoSave)

    def GetExtraData(self, key):
        """
        按键读取
        :param key: 自定义数据键名
        :type key: str
        :return: 值，缺失时返回 None
        :rtype: object
        """
        return Call("GetExtraData", self.entityId, key)

    def GetWholeExtraData(self):
        """
        获取所有额外数据
        :return: 数据副本
        :rtype: dict|None
        """
        return Call("GetWholeExtraData", self.entityId)

    def SaveExtraData(self):
        """
        提交批量修改
        :return: 是否成功
        :rtype: bool
        """
        return Call("SaveExtraData", self.entityId)

    def CleanExtraData(self, key):
        """
        清除指定数据
        :param key: 自定义数据键名
        :type key: str
        :return: 是否成功
        :rtype: bool
        """
        return Call("CleanExtraData", self.entityId, key)


class ConfigClient:
    """本机配置，按全局和存档分别保存"""

    def GetConfigData(self, configName, isGlobal=False):
        """
        读取本机配置
        :param configName: 由字母、数字和下划线组成的配置名
        :type configName: str
        :param isGlobal: 是否为全局配置
        :type isGlobal: bool
        :return: 缺失时返回空字典
        :rtype: dict
        """
        return Call("GetConfigData", configName, isGlobal)

    def SetConfigData(self, configName, value, isGlobal=False):
        """
        保存本机配置
        :param configName: 由字母、数字和下划线组成的配置名
        :type configName: str
        :param value: 配置字典
        :type value: dict
        :param isGlobal: 是否为全局配置
        :type isGlobal: bool
        :return: 是否成功
        :rtype: bool
        """
        return Call("SetConfigData", configName, isGlobal, value)
