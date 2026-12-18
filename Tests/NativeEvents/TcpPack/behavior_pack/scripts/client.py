import mod.client.extraClientApi as api
from ..checks import Check, Record

factory = api.GetEngineCompFactory()


class C(api.GetClientSystemCls()):
    def __init__(self, *args):
        super().__init__(*args)
        Check(self, "client")
        self.ListenForEvent("probe", "server", "Probe", self, self.Reply)
        self.ListenForEvent("pvz", "engine", "LevelFinishedEvent", self, self.Finished)
        self.checked = False
        self.target = None
        self.ListenForEvent("core", "game", "GardenStateEvent", self, self.State)
        self.ListenForEvent("pvz", "engine", "LoadClientAddonScriptsAfter", self, self.Start)
        self.ListenForEvent("pvz", "engine", "OnMobHitMobClientEvent", self, self.Hit)
        self.ListenForEvent("pvz", "engine", "RemoveEntityClientEvent", self, self.Removed)

    def Reply(self, data):
        assert data["message"] == "请求"
        self.NotifyToServer("Ack", {"message": "响应", "playerId": "fake"})

    def Finished(self, data):
        assert data["result"] == "won"
        Record(self, "won")

    def Start(self):
        assert api.GetPlayerList() == [api.GetLocalPlayerId()]
        assert factory.CreatePlayer(api.GetLocalPlayerId()).OpenPlayerHitMobDetection()
        Record(self, "joined")

    def Hit(self, data):
        assert data["hittedMobList"] and factory.CreatePlayer(data["mobId"]).ClosePlayerHitMobDetection()
        Record(self, "hit")

    def State(self, data):
        for u in data["units"]:
            if u["name"] == "core:bucket" and not self.checked:
                self.target = str(u["id"])
                comp = factory.CreateEffect(self.target)
                assert not hasattr(comp, "AddEffectToEntity")
                if comp.HasEffect("ha:frost") and not comp.HasEffect("speed"):
                    assert comp.GetAllEffects()[0]["duration_f"] > 0
                    assert u["tint"] == 0x83dfffff and u["particles"] == [[0x83dfffff, 6]]
                    self.checked = True
                    Record(self, "mirror")
                    self.NotifyToServer("MirrorSeen", {"entityId": self.target})

    def Removed(self, data):
        if data["id"] == self.target:
            assert factory.CreateEffect(self.target).GetAllEffects() is None
            Record(self, "removed")
