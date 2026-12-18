from mod.common.mod import Mod


@Mod.Binding(name="probe", version="1.0.0")
class Probe:
    @Mod.InitServer()
    def Server(self):
        import mod.server.extraServerApi as api
        api.RegisterSystem("probe", "server", "scripts.server.S")

    @Mod.InitClient()
    def Client(self):
        import mod.client.extraClientApi as api
        api.RegisterSystem("probe", "client", "scripts.client.C")
