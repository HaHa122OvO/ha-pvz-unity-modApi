# -*- coding: utf-8 -*-
"""服务端关卡规则与操作校验"""
from sdk import ReadJson, TICK_SECONDS
import mod.server.extraServerApi as serverApi
from .battle import Battle


CompFactory = serverApi.GetEngineCompFactory()
levelId = serverApi.GetLevelId()
ServerSystem = serverApi.GetServerSystemCls()


class Game(ServerSystem):
    """管理对局进度、选卡和种植操作"""

    def __init__(self, namespace, systemName):
        """
        读取关卡定义并获取组件
        :param namespace: 模组命名空间
        :type namespace: str
        :param systemName: 系统名称
        :type systemName: str
        :return: 无返回值
        :rtype: None
        """
        super().__init__(namespace, systemName)
        self.config = CompFactory.CreateGame(levelId)
        self.ListenForEvent("core", "display", "GardenActionEvent", self, self.OnAction)
        self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                            "GameStateSyncEvent", self, self.Sync)
        day = self.config.GetDay()
        root = self.folder / "behavior_pack"
        self.level = ReadJson(root / "day.json")[day - 1] if day else ReadJson(root / "morning.json")

    def Start(self):
        """
        开始第一局并播放背景音乐
        :return: 无返回值
        :rtype: None
        """
        self.Reset(first=True)

    def Reset(self, first=False):
        """
        创建新对局并重置操作状态
        :param first: 是否为场景加载后的第一局
        :type first: bool
        :return: 无返回值
        :rtype: None
        """
        self.world = Battle(self.level, self.PlaySound)
        self.config.LevelReady(first)
        self.Sync()

    def Input(self, x, y, key):
        """
        处理一次用户输入
        :param x: 画布横坐标
        :type x: float
        :param y: 画布纵坐标
        :type y: float
        :param key: 本帧游戏按键编号
        :type key: int
        :return: 无返回值
        :rtype: None
        """
        w = self.world
        if w.status in ("lost", "won", "paused"):
            if key in (3, 5):
                if w.status == "paused":
                    w.status = self.resume_status
                else:
                    self.Reset()
                self.PlaySound("buttonClick")
            elif key == 8 and w.status == "paused":
                self.Reset()
            return
        if key == 3:
            self.resume_status = w.status
            w.status = "paused"
            self.PlaySound("buttonClick")
            return
        if key == 6:
            w.speed = 3 - w.speed
            self.PlaySound("buttonClick")
            return
        if key == 5:
            w.status = "playing"
            return
        if key == 1:
            for drop in reversed(w.drops):
                if (x - drop.x)**2 + (y - drop.y)**2 < 34**2:
                    self.config.AddSun(drop.amount)
                    w.drops.remove(drop)
                    self.PlaySound("sunCollected")
                    return
        if w.Mirror(w.runtime.Board(key, x, y, w.time)):
            w.status = "playing"

    def Update(self):
        """
        推进一个固定的战斗逻辑步
        :return: 无返回值
        :rtype: None
        """
        self.world.Step(TICK_SECONDS)


    def OnAction(self, args):
        """
        校验客户端指令并由服务端重新计算目标格子
        :param args: 操作码、逻辑坐标和引擎填写的玩家 ID
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        key, x, y = args.get("key"), args.get("x"), args.get("y")
        if type(key) is not int or key not in (1, 2, 3, 4, 5, 6, 7, 8, 10, 11, 12, 13, 14):
            return
        if not all(type(v) in (int, float) and -1000000 < v < 1000000 for v in (x, y)):
            return
        self.Input(x, y, key)

    def PlaySound(self, name, volume=.4):
        """
        广播需要客户端播放的音效
        :param name: 音效名
        :type name: str
        :param volume: 音量
        :type volume: float
        :return: 无返回值
        :rtype: None
        """
        self.BroadcastToAllClient("PlaySoundEvent", {"name": name, "volume": volume})

    def Sync(self):
        """
        同步客户端绘制所需的数据，保留服务端的真实战斗对象
        :return: 无返回值
        :rtype: None
        """
        w = self.world
        units = []
        for u in w.entities.values():
            item = dict(name=u.name, id=u.id, kind=u.kind, row=u.row, col=u.col, x=u.x,
                        y=getattr(u, "y", 128 + 99*u.row), frozen=getattr(u, "frozen", None),
                        age=u.age, slow=getattr(u, "slow", 0), jump=getattr(u, "jump", 0),
                        attack=u.attack, flash=u.flash, max_hp=u.max_hp,
                        hp=u.components.get("ha:health", {}).get("value", 0))
            if hasattr(u, "landing"):
                item["landing"] = u.landing
            units.append(item)
        self.BroadcastToAllClient("GardenStateEvent", dict(
            status=w.status, time=w.time, level=self.level["name"], speed=w.speed,
            wave=w.wave + 1, waves=w.wave_count, count=w.spawned, total=w.total,
            sun=self.config.GetSun(),
            units=units, effects=w.effects, drops=[vars(drop) for drop in w.drops]))
