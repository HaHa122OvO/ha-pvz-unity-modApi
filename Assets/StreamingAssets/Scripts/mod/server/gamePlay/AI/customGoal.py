# -*- coding: utf-8 -*-
"""自定义行为基类"""


class CustomGoal:
    """通过 serverApi.GetCustomGoalCls() 获取的服务端行为基类"""

    def __init__(self, entityId, argsJson):
        """
        记录所属实体和本实例的配置
        :param entityId: 本局实体 ID
        :type entityId: int
        :param argsJson: 当前行为的 arg_dict，未填写时为空字典
        :type argsJson: dict
        :return: 无返回值
        :rtype: None
        """
        self.mEntityId = entityId
        self.mArgsJson = argsJson

    def GetEntityId(self):
        """
        获取行为所属的实体
        :return: 实体实例 ID
        :rtype: int
        """
        return self.mEntityId

    def GetArgs(self):
        """
        获取此行为实例专属的参数，不含调度和模块字段
        :return: JSON 中的 arg_dict
        :rtype: dict
        """
        return self.mArgsJson

    def CanUse(self):
        """
        判断是否允许启动
        :return: 允许启动时返回 True
        :rtype: bool
        """
        return True

    def CanContinueToUse(self):
        """
        判断下一逻辑步能否继续执行
        :return: 能继续执行时返回 True
        :rtype: bool
        """
        return self.CanUse()

    def CanBeInterrupted(self):
        """
        判断高优先级行为能否抢占当前行为
        :return: 允许抢占时返回 True
        :rtype: bool
        """
        return True

    def Start(self):
        """
        行为开始时执行一次
        :return: 无返回值
        :rtype: None
        """

    def Tick(self):
        """
        行为运行期间每秒执行 30 次
        :return: 无返回值
        :rtype: None
        """

    def Stop(self):
        """
        行为停止、实体移除或对局释放时执行一次
        :return: 无返回值
        :rtype: None
        """
