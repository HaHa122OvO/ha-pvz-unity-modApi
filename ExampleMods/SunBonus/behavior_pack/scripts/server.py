# -*- coding: utf-8 -*-
"""阳光奖励模组服务端逻辑"""
import mod.server.extraServerApi as serverApi

ServerSystem = serverApi.GetServerSystemCls()
levelId = serverApi.GetLevelId()
CompFactory = serverApi.GetEngineCompFactory()


class SunBonus(ServerSystem):
    """按弹体累计命中次数掉落阳光"""

    def __init__(self, namespace, systemName):
        """
        读取奖励配置，监听关卡就绪和命中事件
        :param namespace: 模组命名空间
        :type namespace: str
        :param systemName: 系统名称
        :type systemName: str
        :return: 无返回值
        :rtype: None
        """
        super().__init__(namespace, systemName)
        config = serverApi.GetModConfigJson("bonus")
        self.interval = max(1, int(config.get("hits", 5)))
        self.amount = int(config.get("sun", 25))
        self.game = CompFactory.CreateGame(levelId)
        self.logger = CompFactory.CreateLog(levelId)
        ns = serverApi.GetEngineNamespace()
        engine = serverApi.GetEngineSystemName()
        self.ListenForEvent(ns, engine, "LevelModLoadedEvent", self, self.Reset)
        self.ListenForEvent(ns, engine, "core:hit", self, self.OnHit)

    def Reset(self, args):
        """
        每局重新统计命中次数
        :param args: 关卡就绪事件参数，包含 levelId
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        self.hits = 0

    def OnHit(self, args):
        """
        命中次数达到配置的间隔时在目标附近掉落阳光
        :param args: 命中事件参数，target 为目标实体 ID，projectile 为弹体 ID
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        self.hits += 1
        if self.hits % self.interval == 0:
            pos = CompFactory.CreatePos(args["target"]).GetPos()
            if pos:
                x, y = pos
                self.game.DropSun(x, y - 33, self.amount, y + 10)
                self.logger.Log(f"SunBonus: +{self.amount}")
