# -*- coding: utf-8 -*-
"""按实体创建和调度 Python 行为节点"""
from copy import deepcopy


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


class Goals:
    """同一实体的行为使用同一个调度器"""

    def __init__(self, engine, folder, entityId, descriptors):
        """
        根据定义创建独立的行为实例，按优先级升序排列
        :param engine: 当前模组运行时
        :type engine: Engine
        :param folder: 所属模组根目录
        :type folder: Path
        :param entityId: 本局实体 ID
        :type entityId: int
        :param descriptors: 按优先级排列的行为定义
        :type descriptors: list
        :return: 无返回值
        :rtype: None
        """
        self.engine, self.folder = engine, folder
        self.nodes = []
        self.running = set()
        self.closed = False
        with engine.scope(folder):
            for priority, flags, cls, args in descriptors:
                instance_args = deepcopy(args)
                goal = cls(entityId, instance_args)
                if getattr(goal, "mEntityId", None) != entityId or getattr(goal, "mArgsJson", None) is not instance_args:
                    raise TypeError(f"{cls.__name__} 必须调用父类 __init__(entityId, argsJson)")
                self.nodes.append((priority, flags, goal))

    def Update(self):
        """
        先检查运行条件和抢占，再分配控制权，返回占用的 C# 控制位
        :return: 本步占用的控制标志位
        :rtype: int
        """
        with self.engine.scope(self.folder):
            interrupted = {}
            stopped = set()
            for i in sorted(self.running):
                if self.closed:
                    return 0
                goal = self.nodes[i][2]
                if not goal.CanContinueToUse():
                    self.Stop(i)
                    stopped.add(i)
                else:
                    interrupted[i] = goal.CanBeInterrupted()
            for i, (priority, flags, goal) in enumerate(self.nodes):
                if self.closed:
                    return 0
                if i in self.running or i in stopped or not goal.CanUse():
                    continue
                busy = [j for j in sorted(self.running) if flags & self.nodes[j][1]]
                if any(self.nodes[j][0] <= priority or not interrupted[j] for j in busy):
                    continue
                if self.closed:
                    continue
                for j in busy:
                    self.Stop(j)
                    stopped.add(j)
                if self.closed:
                    return 0
                self.running.add(i)
                goal.Start()
            taken = set()
            for i in sorted(self.running):
                if self.closed:
                    break
                taken.update(self.nodes[i][1])
                self.nodes[i][2].Tick()
            return int("move" in taken)

    def Stop(self, index):
        """
        停止指定行为，先注销以避免回调再次触发停止
        :param index: 行为序号
        :type index: int
        :return: 无返回值
        :rtype: None
        """
        if index in self.running:
            self.running.remove(index)
            self.nodes[index][2].Stop()

    def Close(self):
        """
        在所属模组作用域销毁运行中的行为
        :return: 无返回值
        :rtype: None
        """
        self.closed = True
        with self.engine.scope(self.folder):
            for i in sorted(self.running):
                self.Stop(i)
