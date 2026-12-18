import mod.server.extraServerApi as api
from ..checks import Check, Record

factory = api.GetEngineCompFactory()


class S(api.GetServerSystemCls()):
    def __init__(self, *args):
        super().__init__(*args)
        Check(self, "server")
        self.ListenForEvent("probe", "client", "Ack", self, self.Ack)
        self.ListenForEvent("probe", "client", "MirrorSeen", self, self.MirrorSeen)
        self.mirrored = False
        self.events = []
        self.ticks = 0
        for name in ("AddServerPlayerEvent", "ClientLoadAddonsFinishServerEvent", "PlayerIntendLeaveServerEvent",
                     "DelServerPlayerEvent", "WillAddEffectServerEvent", "AddEffectServerEvent", "RefreshEffectServerEvent",
                     "RemoveEffectServerEvent", "OnMobHitMobServerEvent", "LevelFinishedEvent"):
            self.ListenForEvent("pvz", "engine", name, self, lambda data, n=name: self.On(n, data))

    def Ack(self, data):
        assert data["playerId"] == "local:1" and data["message"] == "响应"
        Record(self, "roundtrip")

    def MirrorSeen(self, data):
        """
        等客户端完成状态快照断言再移除目标，避免服务端追帧跳过可见窗口
        :param data: 访客以外的本机客户端回传的实体编号和玩家编号
        :type data: dict
        :return: 无返回值
        :rtype: None
        """
        assert data["playerId"] == "local:1" and data["entityId"] == str(self.target.id)
        self.mirrored = True

    def On(self, name, data):
        self.events.append(name)
        if name == "WillAddEffectServerEvent" and data["effectAmplifier"] == 9:
            data["cancel"] = True
        if name == "AddServerPlayerEvent":
            assert [data["id"]] == api.GetPlayerList()
            assert factory.CreatePlayer(data["id"]).OpenPlayerHitMobDetection()
        if name == "ClientLoadAddonsFinishServerEvent":
            self.world = api.GetSystem("core", "game").world
            self.target = self.world.Create("core:bucket", 0, 255)
            self.comp = comp = factory.CreateEffect(self.target.id)
            assert comp.GetAllEffects() is None
            assert "ha:frost" in comp.GetLoadEffects()
            assert not comp.AddEffectToEntity("speed", 1, 9)
            assert not comp.AddEffectToEntity("speed", 1, 256)
            assert comp.AddEffectToEntity("speed", 3, 1)
            assert not comp.AddEffectToEntity("speed", 5, 0, False)
            assert not comp.AddEffectToEntity("speed", 2, 1)
            assert comp.AddEffectToEntity("speed", 4, 1)
            assert comp.AddEffectToEntity("speed", 1, 2)
            assert self.events.count("RefreshEffectServerEvent") == 2
            assert comp.RemoveEffectFromEntity("speed") and not comp.HasEffect("speed")
            assert comp.AddEffectToEntity("instant_damage", 0)
            assert not comp.HasEffect("instant_damage")
            assert comp.AddEffectToEntity("speed", .2)
            self.world.Create("core:frost", 0, 247)
            self.BroadcastToAllClient("Probe", {"message": "请求"})
        if name == "AddEffectServerEvent" and data["effectName"] == "instant_damage":
            assert data["damage"] == 6
            Record(self, "instant")
        if name == "RemoveEffectServerEvent" and data["effectDuration"] == 0:
            Record(self, "expired")
        if name == "OnMobHitMobServerEvent":
            assert data["hittedMobList"] and factory.CreatePlayer(data["mobId"]).ClosePlayerHitMobDetection()
        if name == "PlayerIntendLeaveServerEvent":
            assert api.GetPlayerList() == [data["playerId"]]
        if name == "DelServerPlayerEvent":
            assert api.GetPlayerList() == []
        Record(self, name)

    def Update(self):
        self.ticks += 1
        if self.ticks == 12:
            assert self.comp.HasEffect("ha:frost")
            assert not self.comp.HasEffect("speed")
            Record(self, "projectile")
        if self.ticks >= 12 and self.mirrored:
            self.mirrored = False
            self.world.Remove(self.target)
            from pvz import serverlevel
            serverlevel.ClearPendingWaves()
            for unit in list(self.world.entities.values()):
                if unit.kind == "enemy":
                    self.world.Remove(unit)
