# -*- coding: utf-8 -*-
"""按优先级调度实体的行为节点"""
from copy import deepcopy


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
