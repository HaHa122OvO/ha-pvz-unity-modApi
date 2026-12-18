# -*- coding: utf-8 -*-
"""阳光生产由 Python 行为控制，余额由 C# 保存"""
import mod.server.extraServerApi as serverApi

CompFactory = serverApi.GetEngineCompFactory()


class Producer(serverApi.GetCustomGoalCls()):
    """定时在植物旁边投放阳光"""

    def Start(self):
        """
        按行号错开首轮生产时间
        :return: 无返回值
        :rtype: None
        """
        self.pos = CompFactory.CreatePos(self.GetEntityId())
        self.game = CompFactory.CreateGame(serverApi.GetLevelId())
        row = self.pos.GetRow()
        self.remaining = round(30 * (6 + row))
        self.interval = max(1, round(self.GetArgs()["interval"] * 30))

    def Tick(self):
        """
        等待计时结束后生成一颗可收集的阳光
        :return: 无返回值
        :rtype: None
        """
        self.remaining -= 1
        if self.remaining <= 0:
            self.remaining = self.interval
            x, y = self.pos.GetPos()
            self.game.DropSun(x + 34, y - 43, self.GetArgs()["value"], y + 16)
