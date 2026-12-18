# -*- coding: utf-8 -*-
"""测试宿主的启动入口，验证真实 C# 到 CPython 的同步回调"""
from pathlib import Path
import sys, runpy
def Start():
    try:
        return Verify()
    except BaseException:
        import _unity
        error = sys.exception()
        tb = error.__traceback__
        while tb.tb_next:
            tb = tb.tb_next
        _unity.emit(4, f"{tb.tb_frame.f_code.co_filename}:{tb.tb_lineno} {error!r}", 0, 0, 0, 0, 0, 0)
        from mod import runtime
        if runtime._current:
            runtime._current.shutdown()
        raise


def Verify():
    root=Path(__file__).resolve().parents[2]/"Assets"/"StreamingAssets"
    packs=root/"Packs"
    sys.path.insert(0,str(root/'Scripts'))
    # 仅在离线逐步回归中使用双端夹具，真实进程、导入边界与回环连接另由 -Tcp 验证
    from types import SimpleNamespace
    sys.modules["_garden_side"] = SimpleNamespace(SIDE="Client")
    load=runpy.run_path(str(root/'Scripts'/'boot.py'))['Start']
    from pvz import net, servernet, clientnet, serverlevel
    import json
    queues = {True: [], False: []}

    def receive(server):
        """
        取走目标端本轮待处理的模拟消息
        :param server: 是否读取服务端队列
        :type server: bool
        :return: 尚未处理的消息列表
        :rtype: list
        """
        batch, queues[server] = queues[server], []
        return batch

    def read_battle(state):
        """
        为离线快照补齐客户端渲染字段
        :param state: 服务端战斗快照
        :type state: dict
        :return: 补齐字段的快照
        :rtype: dict
        """
        for u in state["units"]:
            u.update(tint=0xffffffff, particles=[])
        return state

    net.PostPacket = lambda server, packet: queues[not server].append(json.loads(json.dumps(packet)))
    net.ReceivePackets = receive
    servernet.SyncBattle = lambda data: net.PostPacket(True, ["battle", dict(data, **serverlevel.GetWaveState())])
    clientnet.ReadBattle = read_battle
    clientnet.ReadNative = lambda name, data: None
    import sdk
    from mod.server.entityRuntime import EntityRuntime
    from mod.server.component.engineCompFactoryServer import EngineCompFactoryServer
    sdk.PackLoader.ScriptRoot=lambda self,mod:Path(mod["behaviorPack"])
    stop=sdk.Engine.shutdown
    def shutdown(engine):
        if not engine.closed:
            engine.DestroySide("Server")
        stop(engine)
    sdk.Engine.shutdown=shutdown
    received=set()
    expected=set()
    events=[]
    modify={}
    def record(name,*args):
        data=args[0] if args else None
        if name in ("ServerSpawnMobEvent", "AddEntityServerEvent", "AddEntityClientEvent", "ProjectileDoHitEffectEvent"):
            assert {"x", "y"} <= data.keys(), (name, data)
            assert not {"dimensionId", "posZ", "z", "blockPosZ"}.intersection(data), (name, data)
        received.add(name)
        events.append((name,data))
        if name in modify: modify[name](data)
    def register(engine):
        engine.native = EntityRuntime(engine)
        engine.factory = EngineCompFactoryServer(engine)
        engine.side_systems["Server"]={}
        engine.InitSide("Server")
        engine.InitSide("Client")
        for side,names in [
          ("Client","AddEntityClientEvent LeaveEntityClientEvent GameRenderTickEvent LoadClientAddonScriptsAfter HealthChangeClientEvent PopScreenAfterClientEvent PopScreenEvent PushScreenEvent ScreenSizeChangedClientEvent UiInitFinished OnMusicStopClientEvent PlayMusicClientEvent PlaySoundClientEvent TapBeforeClientEvent HoldBeforeClientEvent TapOrHoldReleaseClientEvent GetEntityByCoordEvent GetEntityByCoordReleaseClientEvent"),
          ("Server","AddEntityServerEvent EntityRemoveEvent ServerSpawnMobEvent LoadServerAddonScriptsAfter PlantBeforeEvent PlantAfterEvent SunChangeEvent EntityAttackEvent DamageEvent ActorHurtServerEvent ActuallyHurtServerEvent HealthChangeServerEvent MobDieEvent EntityTickServerEvent ProjectileDoHitEffectEvent SpawnProjectileServerEvent HealthChangeBeforeServerEvent")]:
            expected.update(names.split())
            for name in names.split():
                engine.listen(side,'pvz','engine',name,engine,lambda *a,n=name:record(n,*a),10)
            expected.add("LevelFinishedEvent")
            def finished(data, current=side):
                received.add("LevelFinishedEvent")
                events.append((current+"Finished",data))
            engine.listen(side,"pvz","engine","LevelFinishedEvent",engine,finished,10)
        engine.engine_event("Client","LoadClientAddonScriptsAfter")
        engine.StartBattle()
        engine.Receive(False)
    sdk.Engine.initialize=register
    def seen(name):return [data for key,data in events if key==name]
    live=load()
    engine=live.__self__
    if any(pack["namespace"]=="ha_fist" for pack in engine.mods):
        return CheckRadish(engine,live,seen)
    def probe():
        import sqlite3
        from mod.common.sqlite import Open
        assert sqlite3.Open is Open and "_sqlite3" not in sys.modules
        with engine.scope(packs / "core"):
            db = Open()
            try:
                with db:
                    db.execute("create table if not exists probe(id integer primary key, msg text)")
                    db.execute("insert or replace into probe values(1,?)", ("中文",))
                assert db.execute("select msg from probe").fetchone()[0]=="中文"
                assert db.Query("select ? as msg, ? as n, ? as f, ? as x, ? as b, ? as flag",
                                "中文", 2**54+1, 1.5, None, b"\x00\xff", True)==[
                    dict(msg="中文", n=2**54+1, f=1.5, x=None, b=b"\x00\xff", flag=1)]
                try:
                    with db:
                        assert db.Execute("update probe set msg=?", "rollback")==1
                        db.Execute("insert into probe values(1,?)","duplicate")
                except ValueError:
                    pass
                else:
                    raise AssertionError("expected constraint failure")
                assert db.ExecuteScalar("select msg from probe")=="中文"
                assert db.ExecuteScalar("select ?", b"")==b""
                assert "_sqlite3" not in sys.modules
            finally:
                db.close()
    probe()
    import sqlite3
    with engine.scope(packs / "core"):
        db = sqlite3.Open()
        try:
            assert db.ExecuteScalar("select msg from probe")=="中文"
            assert db.Query("select '中文' as 名称;")==[{"名称":"中文"}]
            try:
                db.Execute("delete from probe; select 1")
            except ValueError:
                assert db.ExecuteScalar("select msg from probe")=="中文"
            else:
                raise AssertionError("multiple statements accepted")
            try:
                db.ExecuteScalar("select ?")
            except ValueError as error:
                assert "参数数量不匹配" in str(error)
            else:
                raise AssertionError("unbound query parameter")
        finally:
            db.Close()
    def flush():
        engine.ServerFrame(0)
        engine.Receive(False)
    def f(dt,x,y,key):
        if key==-1:
            return live(dt,x,y,key)
        live(dt,x,y,key)
        flush()
    f.__self__=engine
    import mod.server.extraServerApi as server
    import mod.client.extraClientApi as client
    for api in (server, client):
        gameComp = api.GetEngineCompFactory().CreateGame(api.GetLevelId())
        assert gameComp.GetChinese("entity.core:pea.name") == "豌豆射手"
        assert gameComp.GetChinese("level.day.1.tip") != "level.day.1.tip"
        assert gameComp.GetChinese("missing.key") == "missing.key"
    current = server.GetSystem("core","game")
    if current.config.GetDay():
        return CheckDay(f, current)
    plants = server.GetEngineCompFactory().CreatePlant(server.GetLevelId())
    assert server.GetEngineCompFactory().CreatePlant("other") is None
    assert not plants.UnlockPlant("missing:plant") and not plants.IsPlantUnlocked("core:walker")
    already = plants.IsPlantUnlocked("core:mine")
    assert plants.UnlockPlant("core:mine") == (not already)
    assert plants.IsPlantUnlocked("core:mine") and not plants.UnlockPlant("core:mine")
    assert plants.GetUnlockedPlants() == ["core:pea", "core:mine"]
    assert [x["namespace"] for x in server.GetModList()]==["core","sun_bonus"]
    mods = server.GetModList()
    assert "texts" not in mods[0]
    mods[0]["entries"].clear()
    assert client.GetModList()[0]["entries"]==["scripts.modMain"]
    assert not hasattr(server.GetEngineCompFactory(),"CreateInput")
    assert not hasattr(client.GetEngineCompFactory(),"CreateAttr")
    e=f.__self__
    CheckNativeValues()
    # 两端根据当前模组独立解析配置目录
    from tempfile import TemporaryDirectory
    with TemporaryDirectory() as temp, e.scope(Path(temp)):
        for pack, api in (("behavior_pack", server), ("resource_pack", client)):
            config = Path(temp) / pack / "modconfigs"
            (config / "monster").mkdir(parents=True)
            (config / "monster.json").write_text('{"pack":"' + pack + '"}', encoding="utf-8-sig")
            (config / "monster/walker.json").write_text('{"hp":100}', encoding="utf-8")
            (config / "list.json").write_text('[]', encoding="utf-8")
            (config / "bad.json").write_text('{', encoding="utf-8")
            (config.parent / "outside.json").write_text('{"private":true}', encoding="utf-8")
            assert api.GetModConfigJson("monster") == {"pack":pack}
            for key in ("monster/walker", "monster/walker.json", r"monster\walker"):
                assert api.GetModConfigJson(key) == {"hp":100}
            for key in ("", None, "monster/", "../outside", r"..\outside.json",
                        str(config / "monster.json"), "list", "bad", "unknown", "walker.txt"):
                assert api.GetModConfigJson(key) == {}
        assert server.GetModConfigJson("monster.json") == {"pack":"behavior_pack"}
        assert client.GetModConfigJson("monster") == {"pack":"resource_pack"}
    from pvz import serverlevel
    assert serverlevel.GetWaveState()["count"] == 3
    g=e.side_systems['Server']['core','game']
    disp=client.GetSystem("core","display")
    assert disp is not None and server.GetSystem("core","display") is None
    from mod.common.system.baseSystem import BaseSystem
    for cls in (server.GetServerSystemCls(), client.GetClientSystemCls()):
        first, second = cls("probe","first"), cls("probe","second")
        assert isinstance(first, BaseSystem)
        calls = []
        for listener in (first, second):
            listener.ListenForEvent("probe","first","A",calls,calls.append)
            listener.ListenForEvent("probe","first","B",calls,calls.append,5)
        first.UnListenAllEvents()
        first.UnListenAllEvents()
        first.BroadcastEvent("A", {"a":1})
        first.BroadcastEvent("B", {"b":2})
        assert len(calls) == 2
        second.UnListenAllEvents()
        first.BroadcastEvent("B", {})
        assert len(calls) == 2
    results=[]
    g.ListenForEvent("core","display","Probe",g,lambda args:results.append(args))
    disp.ListenForEvent("core","game","Reply",disp,lambda args:results.append(args))
    send={"playerId":"fake","items":[1]}
    disp.NotifyToServer("Probe",send)
    send["items"].append(2)
    flush()
    assert results==[{"playerId":client.GetLocalPlayerId(),"items":[1]}]
    g.NotifyToClient("unconnected","Reply",{})
    assert len(results)==1
    g.NotifyToClient(client.GetLocalPlayerId(),"Reply",{"ok":True})
    flush()
    assert len(results)==2 and results[-1]["ok"]
    w=g.world
    assert w.sun==225
    data=g.config.GetPythonBehaviors("core:flower")
    assert len(data)==1 and data[0]['name']=='python:producer'
    data[0]['arg_dict']['value']=99
    assert g.config.GetPythonBehaviors("core:flower")[0]['arg_dict']['value']==25
    assert not g.config.GetPythonBehaviors("core:pea")
    fac=client.GetEngineCompFactory()
    cfg=fac.CreateGame(client.GetLevelId()).GetClientEntityConfig("core:pea")
    assert cfg["display_name"]=="豌豆射手" and cfg["description"]
    assert cfg["scripts"]["animate"]==["main"] and cfg["render_controllers"]
    level=fac.CreateQueryVariable(client.GetLevelId())
    assert not level.Register("bad",1) and level.Register("query.mod.probe",0)
    query=fac.CreateQueryVariable(w.grid[0,0].id)
    other=fac.CreateQueryVariable(w.grid[0,1].id)
    assert query.Get("query.mod.unknown") is None and not query.Set("query.mod.unknown",1)
    assert query.Set("query.mod.probe",1.5) and query.Get("query.mod.probe")==1.5
    assert other.Get("query.mod.probe")==0
    flower=w.grid[0,0]
    goal=e.native.goals[flower.id].nodes[0][2]
    assert goal.GetEntityId()==flower.id and goal.GetArgs()=={'interval':12,'value':25}
    f(0,412,232,1)
    assert w.sun==250
    f(0,184,34,1)
    f(0,294,227,1)
    assert w.sun==150 and not w.Purchase("core:pea",True)[0] and w.sun==150
    for _ in range(179):e.tick()
    assert not any(d.x==248 and d.amount==25 for d in w.drops)
    e.tick()
    assert any(d.x==248 and d.amount==25 for d in w.drops)
    f(0,184,34,1)
    f(0,294,425,1)
    for _ in range(6000):
        if w.status!='playing':break
        e.tick()
    assert w.status=='won',w.status
    from mod.common import entities as commands
    import _unity
    assert g.config.GetBattleResult()=="won" and len(seen("ServerFinished"))==1
    _unity.entity(commands.RESOLVE_BATTLE)
    assert len(seen("ServerFinished"))==1
    g.Sync()
    f(0,533,304,1)
    assert g.world.status=='ready' and g.world.sun==225
    f(0,0,0,5)
    for _ in range(6000):
        if g.world.status!='playing':break
        e.tick()
    assert g.world.status=='lost' and g.config.GetBattleResult()=="lost"
    assert seen("ClientFinished")==seen("ServerFinished")==[
        dict(result=result, day=0, levelId=server.GetLevelId()) for result in ("won","lost")]
    g.Reset()
    assert g.config.GetBattleResult() is None
    e.logger.Log("C# balance, cooldown, production, win/lose, restart OK")
    from mod import runtime
    import mod.client.extraClientApi as client
    from mod.common import entities as native
    from mod.server.gamePlay.AI.customGoal import CustomGoal
    from mod.server.gamePlay.AI.customGoalMgr import Goals
    import types
    class Proxy(client.GetUIScreenProxyCls()):
        def OnCreate(self):
            self.button=self.GetScreenNode().GetBaseUIControl('/start')
            assert self.button.SetText('Launch')
            assert self.button.SetSize((120,52))
            assert self.button.SetPosition((600,540))
            self.frames=0
        def OnTick(self):
            self.frames+=1
        def OnDestroy(self):
            self.gone=True
    folder=Path(packs)/'core'
    mod=types.ModuleType("pack_core.fake_proxy")
    mod.Proxy=Proxy
    sys.modules[mod.__name__]=mod
    manager=client.GetNativeScreenManagerCls().instance()
    with e.scope(folder):
        assert manager.RegisterScreenProxy("ha.main","fake_proxy.Proxy")
        assert not manager.RegisterScreenProxy("ha.main","fake_proxy.Proxy")
    g.Reset()
    flush()
    proxy=manager.proxies[0][1]
    f(0,966,553,1)
    assert g.world.status=='ready'
    assert proxy.button.SetVisible(False)
    f(0,600,540,1)
    assert g.world.status=='ready'
    assert proxy.button.SetVisible(True)
    f(0,600,540,1)
    assert g.world.status=='playing' and proxy.frames==3
    with e.scope(folder):
        manager.UnRegisterScreenProxy("ha.main","fake_proxy.Proxy")
    g.Reset()
    flush()
    assert proxy.gone and not proxy.button.SetVisible(True)
    assert not manager.proxies
    class TestGoal(CustomGoal):
        def CanUse(self):return self.GetArgs()['can']
        def Start(self): self.count=0
        def Tick(self):self.count+=1
        def Stop(self):self.stopped=True
        def CanBeInterrupted(self):return self.GetArgs().get('interrupt',True)
    for can_interrupt in (True,False):
        goals=Goals(e,folder,100,[(1,{'move'},TestGoal,dict(can=False)), (2,{'move'},TestGoal,dict(can=True,interrupt=can_interrupt)),(3,{'jump'},TestGoal,dict(can=True))])
        goals.Update()
        assert goals.running=={1,2}
        goals.nodes[0][2].GetArgs()['can']=True
        goals.Update()
        assert goals.running==({0,2} if can_interrupt else {1,2})
        goals.Close()
        assert not goals.running
    w=g.world
    u=w.grid[2,1]
    enemy=w.Create('core:walker',2,165)
    attr=e.factory.CreateAttr(enemy.id)
    assert attr.GetAttrValue(0)==160
    assert attr.SetAttrValue(0,250) and attr.GetAttrValue(0)==160
    shot=e.factory.CreateProjectile(u.id).Fire("core:seed","left")
    z=w.entities[shot]
    assert z.direction==-1
    w.Apply(z,*w.runtime.Step(z,1.0))
    assert shot not in w.entities and attr.GetAttrValue(0)==125
    w.Plant('core:torch',2,2)
    shot=e.factory.CreateProjectile(u.id).Fire("core:seed")
    z=w.entities[shot]
    w.Apply(z,*w.runtime.Step(z,1.0))
    assert shot not in w.entities
    z=next(z for z in w.entities.values() if z.name=='core:ember')
    assert z.direction==1
    before=next(z for z in w.entities.values() if z.name=='core:cone')
    w.Apply(z,*w.runtime.Step(z,3.0))
    assert before.components['ha:health']['value']==250
    assert attr.SetAttrValue(0,0) and attr.GetAttrValue(0) is None
    g.Reset()
    e.logger.Log("C# shots, ignition, collision, attr, UI proxy, goal scheduling OK")
    assert len(seen("LoadServerAddonScriptsAfter"))==1
    assert len(seen("LoadClientAddonScriptsAfter"))==1
    assert len(seen("UiInitFinished"))==1
    assert seen("AddEntityServerEvent") and seen("AddEntityClientEvent")
    assert seen("ServerSpawnMobEvent") and seen("MobDieEvent")
    assert seen("PopScreenEvent") and seen("PopScreenAfterClientEvent") and seen("PushScreenEvent")
    assert seen("ActorHurtServerEvent") and seen("EntityRemoveEvent") and seen("LeaveEntityClientEvent")
    assert seen("EntityAttackEvent") and seen("HealthChangeClientEvent")
    assert not seen("EntityTickServerEvent")
    assert server.AddEntityTickEventWhiteList("core:pea")
    assert not server.AddEntityTickEventWhiteList("core:pea")
    assert not server.AddEntityTickEventWhiteList("core:no_such_type")
    g.Reset()
    w=g.world
    for _ in range(30):e.tick()
    assert len(seen("EntityTickServerEvent"))==60
    assert set(a['identifier'] for a in seen("EntityTickServerEvent"))=={'core:pea'}
    events.clear()
    def cancel(a):a['cancel']=True
    modify['PlantBeforeEvent']=cancel
    assert not w.Plant("core:pea",1,1,True)
    assert w.sun==225 and w.Purchase('core:pea')[0] and not seen('PlantAfterEvent')
    modify.pop('PlantBeforeEvent')
    assert w.Plant("core:pea",1,1,True)
    assert w.sun==125 and seen('PlantAfterEvent') and seen('SunChangeEvent')[-1]['delta']==-100
    src=w.grid[1,1]
    victim=w.Create("core:walker",1,400)
    attr=e.factory.CreateAttr(str(victim.id))
    modify["HealthChangeBeforeServerEvent"]=cancel
    attr.SetAttrValue(0,1)
    assert attr.GetAttrValue(0)==160 and not seen('HealthChangeServerEvent')
    modify.clear()
    attr.SetAttrValue(0,145)
    assert seen('HealthChangeServerEvent')[-1]['byScript']
    def edit(a):
        a['damage']=7.5
        g.config.AddSun(3)
    modify['ActuallyHurtServerEvent']=edit
    shotId=e.factory.CreateProjectile(src.id).Fire("core:seed")
    assert seen('SpawnProjectileServerEvent')[-1]['spawnerId']==str(src.id)
    shot=w.entities[shotId]
    modify['ProjectileDoHitEffectEvent']=cancel
    w.Apply(shot,*w.runtime.Step(shot,.5))
    assert shotId in w.entities and attr.GetAttrValue(0)==145
    assert seen('ProjectileDoHitEffectEvent')[-1]['srcId']==str(src.id)
    modify.pop('ProjectileDoHitEffectEvent')
    shotId=e.factory.CreateProjectile(src.id).Fire("core:seed")
    shot=w.entities[shotId]
    w.Apply(shot,*w.runtime.Step(shot,.5))
    assert attr.GetAttrValue(0)==137.5 and w.sun==128
    assert seen('ActorHurtServerEvent')[-1]['damage']==7.5
    assert seen('ActuallyHurtServerEvent')[-1]['projectileId']==str(shotId)
    assert seen('ActuallyHurtServerEvent')[-1]['srcId']==str(src.id)
    assert not seen('HealthChangeServerEvent')[-1]['byScript']
    modify.clear()
    modify["ServerSpawnMobEvent"]=cancel
    assert w.Create("core:cone",1,450) is None
    modify.clear()
    assert attr.SetAttrMaxValue(0,125) and attr.GetAttrValue(0)==125
    assert attr.GetAttrMaxValue(0)==125
    hurt=e.factory.CreateHurt(str(victim.id))
    assert g.config.SetHurtCD(3)
    assert hurt.Hurt(12,"custom",src.id,customTag="unit-test")
    assert not hurt.Hurt(11,"custom",src.id)
    assert hurt.Hurt(15,"custom",src.id)
    assert attr.GetAttrValue(0)==110
    assert seen("ActuallyHurtServerEvent")[-1]["invulnerableTime"]==3
    assert g.config.SetHurtCD(0)
    assert hurt.Hurt(999,"custom",src.id,customTag="unit-test")
    assert seen("MobDieEvent")[-1]['customTag']=='unit-test'
    game = server.GetEngineCompFactory().CreateGame(server.GetLevelId())
    assert not hasattr(client.GetEngineCompFactory().CreateGame(client.GetLevelId()), "KillEntity")
    for invalid in (None, False, True, 0, -1, 1.0, "", "-1", "core:pea", "9"*5000, 2**64):
        assert not game.IsEntityAlive(invalid)
        assert not game.KillEntity(invalid) and not game.DestroyEntity(invalid)

    # 无生命值的抛射物在场时仍存活，直接销毁只派发移除事件
    bullet = e.factory.CreateProjectile(src.id).Fire("core:seed")
    events.clear()
    assert game.IsEntityAlive(str(bullet)) and not game.KillEntity(bullet)
    assert game.DestroyEntity(str(bullet)) and not game.IsEntityAlive(bullet)
    assert not game.DestroyEntity(bullet) and not game.KillEntity(bullet)
    assert [name for name, data in events] == ["EntityRemoveEvent", "LeaveEntityClientEvent"]

    # 植物被销毁后，移除事件内就可以在同一个位置补种
    flower = w.grid[0,0]
    assert flower.id in w.runtime.goals
    states = []
    def replant(data):
        states.append((game.IsEntityAlive(data["id"]), (0,0) in w.grid, w.Plant("core:pea",0,0)))
    modify["EntityRemoveEvent"] = replant
    events.clear()
    assert game.DestroyEntity(flower.id)
    modify.clear()
    assert states == [(False, False, True)] and w.grid[0,0].name == "core:pea"
    assert flower.id not in w.runtime.goals and not seen("MobDieEvent")

    target = w.Create("core:walker", 1, 820)
    uid = str(target.id)
    events.clear()
    modify["HealthChangeBeforeServerEvent"] = cancel
    assert not game.KillEntity(uid) and game.IsEntityAlive(uid)
    assert not seen("MobDieEvent") and not seen("EntityRemoveEvent")
    modify.clear()
    states.clear()
    def probe(data):
        states.append((game.IsEntityAlive(uid), game.DestroyEntity(uid), game.KillEntity(uid)))
    for name in ("HealthChangeBeforeServerEvent", "MobDieEvent", "EntityRemoveEvent"):
        modify[name] = probe
    events.clear()
    assert game.KillEntity(uid)
    modify.clear()
    assert states == [(True,False,False), (False,False,False), (False,False,False)], states
    assert [name for name, data in events] == [
        "HealthChangeBeforeServerEvent", "HealthChangeServerEvent", "HealthChangeClientEvent",
        "MobDieEvent", "EntityRemoveEvent", "LeaveEntityClientEvent"]
    assert seen("MobDieEvent")[0]["id"] == uid and seen("MobDieEvent")[0]["cause"] == "script"
    assert not game.IsEntityAlive(uid) and not game.KillEntity(uid) and not game.DestroyEntity(uid)
    assert game.KillEntity(w.grid[0,0].id) and (0,0) not in w.grid
    # 在命中回调里销毁弹体或在攻击回调里销毁来源，不应继续造成伤害或生成新子弹
    w.Create("core:walker",1,410)
    shotId = e.factory.CreateProjectile(src.id).Fire("core:seed")
    modify["ProjectileDoHitEffectEvent"] = lambda data: game.DestroyEntity(data["id"])
    assert w.runtime.Step(w.entities[shotId], .6) is None
    assert not game.IsEntityAlive(shotId)
    modify.clear()
    modify["EntityAttackEvent"] = lambda data: game.DestroyEntity(data["entityId"])
    assert e.factory.CreateProjectile(src.id).Fire("core:seed") is None
    assert not game.IsEntityAlive(src.id)
    modify.clear()
    old = w.grid[2,1].id
    g.Reset()
    assert not game.IsEntityAlive(old) and not game.DestroyEntity(old)
    assert game.IsEntityAlive(g.world.grid[2,1].id)
    # 直接调用原生桥，跳过组件工厂，即使无移除监听器，宿主也应同步清理行为和占格
    import _unity
    from mod.common import entities as native
    w = g.world
    key = ("Server", "pvz", "engine", "EntityRemoveEvent")
    listeners = e.listeners.pop(key)
    removed = []
    def onRemoved(data):
        removed.append(data["entity_id"])
    e.listen("Server","pvz","engine","core:removed",e,onRemoved,10)
    try:
        flowerId = w.grid[0,0].id
        assert flowerId in w.runtime.goals
        assert _unity.entity(native.IS_ENTITY_ALIVE, flowerId) == (1,)
        assert _unity.entity(native.DESTROY_ENTITY, flowerId) == (1,)
        assert flowerId not in w.entities and flowerId not in w.runtime.goals and (0,0) not in w.grid
        assert _unity.entity(native.DESTROY_ENTITY, flowerId) == (0,)
        assert w.Plant("core:pea",0,0)
        peaId = w.grid[0,0].id
        assert _unity.entity(native.KILL_ENTITY, peaId) == (1,)
        assert _unity.entity(native.IS_ENTITY_ALIVE, peaId) == (0,)
        assert peaId not in w.entities and (0,0) not in w.grid
        assert removed == [flowerId, peaId]
    finally:
        e.listeners[key] = listeners
        e.unlisten("Server","pvz","engine","core:removed",e,onRemoved,10)
    runpy.run_path(str(Path(__file__).with_name("components_check.py")))["Check"](g,disp)
    print("PASS: entity lifetime, cancellation, reentry, replant, stale IDs and native-only removal")
    events.clear()
    modify['PlayMusicClientEvent']=modify['PlaySoundClientEvent']=modify['TapBeforeClientEvent']=cancel
    def checkFrame(dt,x,y,key):
        if key==-1:
            for event in ('ScreenSizeChangedClientEvent','OnMusicStopClientEvent','PlayMusicClientEvent','PlaySoundClientEvent','TapBeforeClientEvent','HoldBeforeClientEvent','TapOrHoldReleaseClientEvent','GetEntityByCoordEvent','GetEntityByCoordReleaseClientEvent'):
                if not seen(event):raise AssertionError(event)
            assert len(seen('HoldBeforeClientEvent'))==1 and len(seen('GameRenderTickEvent'))==6
            missing=expected-received
            assert len(expected)==36
            assert not missing,missing
            print("VERIFIED",len(received),"distinct event callbacks")
            print("PASS: native events, cancellation, nested calls, tick rate, lifecycle, UI, input and sound")
        return f(dt,x,y,key)
    return checkFrame


def CheckNativeValues():
    """
    禁用 Python 文本编解码，验证宿主对象往返、类型检查与异常后的恢复
    :return: 无返回值
    :rtype: None
    """
    import json
    import pvz.engine
    import pvz.serverentity
    import pvz.serverlevel
    import pvz.clientui
    from mod.client.ui.nativeUI import NativeUI

    def reject(*args, **kwargs):
        """
        检测进程内不应发生的文本转换
        :param args: 位置参数
        :type args: tuple
        :param kwargs: 关键字参数
        :type kwargs: dict
        :return: 调用时直接抛出断言错误
        :rtype: None
        """
        raise AssertionError("本地接口调用了 JSON 文本编解码")

    dumps, loads = json.dumps, json.loads
    json.dumps = json.loads = reject
    try:
        assert pvz.serverlevel.GetBattleResult() is None
        assert pvz.engine.GetModList()[0]["namespace"] == "core"
        assert pvz.serverlevel.GetEntityConfig("core:walker")["description"]["kind"] == "enemy"
        assert pvz.serverlevel.GetEntityIdentifier(pvz.serverlevel.GetEntityTypeId("core:walker")) == "core:walker"
        assert NativeUI(1, x=-10, y=-10, status="ready") == 1
        owner = pvz.engine.GetLevelId()
        entity = pvz.serverentity
        value = {"中文\0键": ["", "字\0符🌱", None, True, False, -2**63, 2**64-1, 1.25],
                 "": {"empty": [], "object": {}, "pair": (3, 4)}}
        assert entity.SetExtraData(owner, "native_probe", value, False)
        result = entity.GetExtraData(owner, "native_probe")
        value[""]["pair"] = [3, 4]
        assert result == value and result["中文\0键"][3] is True
        result[""]["pair"].append(5)
        assert entity.GetExtraData(owner, "native_probe") == value
        assert entity.CleanExtraData(owner, "native_probe")
        circular = []
        circular.append(circular)
        for invalid, error in ((circular, ValueError), (float("nan"), ValueError),
                               (2**65, OverflowError), ({1: "key"}, TypeError), (object(), TypeError)):
            try:
                entity.SetExtraData(owner, "native_probe", invalid, False)
            except error:
                continue
            raise AssertionError("未拦截无效脚本参数")
        assert pvz.engine.GetLevelId() == owner
    finally:
        json.dumps, json.loads = dumps, loads
    print("PASS: typed host calls, nested values, Unicode, numeric limits and exception recovery")


def CheckDay(frame, game):
    """在嵌入解释器内验证本关的开场、原生输入、胜负和行为"""
    day = game.config.GetDay()
    w = game.world
    from pvz import serverlevel
    assert "waves" not in game.level
    rows = game.level['rows']
    deck = game.config.GetCardList()
    import mod.server.extraServerApi as server
    plants = server.GetEngineCompFactory().CreatePlant(server.GetLevelId())
    assert game.level["identifier"] == "core:day_%d" % day
    order = ["core:" + name for name in "pea flower cherry nut mine squash snow chomper repeater torch".split()]
    assert plants.GetUnlockedPlants() == order[:day], (day, plants.GetUnlockedPlants())
    assert deck == order[:min(day,5)], (day, deck)
    assert w.status == 'ready' and not w.grid
    frame(0,0,0,10)
    if 0 not in rows:
        frame(0,214,128,1)
        assert not w.grid
    y = 128 + 99 * rows[0]
    frame(0,214,y,1)
    assert w.grid[rows[0],0].name == "core:pea"
    before = w.sun
    frame(0,0,0,3)
    frame(.1,460,40,1)
    assert w.status == 'paused' and w.time == 0
    frame.__self__.ServerFrame(5)
    assert serverlevel.GetWaveState()["count"] == 0
    frame(0,533,304,1)
    assert w.status == 'playing'
    frame(0,460,40,1)
    frame(0,214,y,1)
    assert not w.grid and w.sun == before
    frame(0,0,0,3)
    frame(0,533,364,1)
    assert game.world is not w and not game.world.grid
    w = game.world
    w.status = "playing"
    assert serverlevel.GetWaveState()["count"] == 0
    if day == 1:
        blocked = []

        def cancel_first(args):
            """
            取消关卡生成并记录被拦截的实体
            :param args: 出怪事件参数
            :type args: dict
            :return: 无返回值
            :rtype: None
            """
            blocked.append(args["entityId"])
            args["cancel"] = True

        game.ListenForEvent("pvz", "engine", "ServerSpawnMobEvent", game, cancel_first)
        for _ in range(120):
            frame.__self__.tick()
        assert len(blocked) == 1 and not w.entities
        assert serverlevel.GetWaveState() == dict(wave=1, waves=2, count=1, total=5)
        game.UnListenForEvent("pvz", "engine", "ServerSpawnMobEvent", game, cancel_first)
        game.Reset()
        w = game.world
        w.status = "playing"
    for step in range(3600):
        frame.__self__.tick()
        if step == 118:
            assert serverlevel.GetWaveState()["count"] == 0
        if step == 119:
            assert serverlevel.GetWaveState()["count"] == 1
            assert any(u.kind == "enemy" for u in w.entities.values())
        if w.status != "playing":
            break
    assert w.status == "lost"
    assert plants.GetUnlockedPlants() == order[:day]
    game.Reset()
    w = game.world
    w.status = "playing"
    # 使用正常阳光和冷却，通过原生接口种植，先覆盖威胁最大的行
    for step in range(8100):
        if step % 15 == 0:
            for drop in w.drops[:]:
                game.Input(drop.x,drop.y,1)
            # 僵尸进入后排时，按阳光和冷却限制尝试用樱桃炸弹解围
            if day>=7:
                for r in rows:
                    if any(z.x<354 for z in w.GetLane(r,"enemy")):
                        if any(w.Plant("core:cherry",r,c,True) for c in (1,0,2) if (r,c) not in w.grid):
                            break
            # 提速后第七关起在前排用坚果消耗撑杆
            if day >= 7:
                for enemy in list(w.entities.values()):
                    if enemy.name == 'core:pole' and enemy.x > 650 and (enemy.row,5) not in w.grid:
                        w.Plant('core:nut',enemy.row,5,True)
                for r in rows:
                    if any(z.name == 'core:pole' for z in w.GetLane(r,'enemy')) and (r,1) not in w.grid:
                        w.Plant("core:pea",r,1,True)
            if day >= 2 and w.time < 50:
                for r in rows:
                    if (r,0) not in w.grid and w.Plant("core:flower",r,0,True):
                        break
            targets = sorted(rows,key=lambda r:(sum((r,c) in w.grid for c in range(1,7)),
                             min((u.x for u in w.GetLane(r,"enemy")),default=1100)))
            for r in targets:
                if not w.GetLane(r,"enemy"):
                    continue
                c = next((c for c in range(1,7) if (r,c) not in w.grid),None)
                if c is not None and w.Plant("core:pea",r,c,True):
                    break
        frame.__self__.tick()
        if w.status != "playing":
            break
    assert w.status == "won",(day,w.time,list(w.grid),[(z.name,z.row,z.x) for z in w.entities.values() if z.kind=="enemy" and z.x<310])
    assert plants.GetUnlockedPlants() == order[:day+1]
    assert game.config.GetCardList() == deck
    game.Sync()
    frame(0,0,0,0)
    if day == 10:
        CheckCombat(game,frame)
    print("PASS day",day)
    return frame


def CheckCombat(game,frame):
    """关卡之外独立验证特殊攻击"""
    def arena(plant,enemy,x):
        game.Reset()
        w = game.world
        from pvz import serverlevel
        serverlevel.ClearPendingWaves()
        assert w.Plant("core:"+plant,2,1)
        z = w.Create("core:"+enemy,2,x)
        game.Sync()
        frame(0,0,0,0)
        return w,z
    w,z = arena("nut","bucket",338)
    before=w.grid[2,1].components["ha:health"]["value"]
    start=w.sun
    w.DropSun(685,300,25,300)
    game.Input(685,300,1)
    game.Input(685,300,1)
    assert w.sun==start+25
    for i in range(18):
        w.Step(1/30)
        if i in (0,5,12,17):
            game.Sync()
            frame(1/30,0,0,0)
    assert z.bite>.5 and z.x==338
    assert w.grid[2,1].components["ha:health"]["value"]<before
    print("PASS: sun collection once, chew clock, bite damage and client poses")
    w,z = arena("repeater","bucket",810)
    for _ in range(20):
        w.Step(1/30)
    assert len(w.GetLane(2,"projectile")) == 2
    w,z = arena("snow","bucket",510)
    for _ in range(35):
        w.Step(1/30)
    import mod.server.extraServerApi as api
    assert api.GetEngineCompFactory().CreateEffect(z.id).HasEffect("ha:frost")
    w,z = arena("nut","pole",355)
    for _ in range(45):
        w.Step(1/30)
    assert z.jump < 0 and z.x < 294
    w,z = arena("cherry","bucket",390)
    other = w.Create("core:cone",3,345)
    safe = w.Create("core:flag",4,345)
    for _ in range(26):
        w.Step(1/30)
    assert z.id not in w.entities and other.id not in w.entities and safe.id in w.entities
    game.Sync()
    frame(0,0,0,0)
    w,z = arena("mine","walker",440)
    for _ in range(310):
        w.Step(1/30)
        if z.id not in w.entities:
            break
    assert z.id not in w.entities and not w.grid
    w,z = arena("chomper","bucket",355)
    w.Step(1/30)
    assert z.id not in w.entities and w.grid[2,1].attack > 0
    print("PASS: burst, freeze, vault, blast, mine, chomp")


def CheckRadish(engine,frame,seen):
    """服务端每步后立即运行一次客户端更新，覆盖同帧写入和复位的出拳信号"""
    from pvz import serverlevel
    game=engine.side_systems["Server"]["core","game"]
    hits=[]
    def setup():
        world=game.world
        serverlevel.ClearPendingWaves()
        assert world.Plant("ha_fist:radish",1,3)
        plant=world.grid[1,3]
        enemy=world.Create("core:bucket",1,plant.x+55)
        world.status="playing"
        def hit(data):
            if int(data["entityId"])==enemy.id:
                hits.append(data)
        game.ListenForEvent("pvz","engine","ActorHurtServerEvent",game,hit)
    setup()
    for i in range(44):
        engine.ServerFrame(1/30)
        frame(1/30,0,0,0)
    assert [hit["damage"] for hit in hits]==[85,85],hits
    assert all(hit["customTag"]=="ha_fist:straight" for hit in hits)
    def finish():
        import mod.server.extraServerApi as api
        for unit in list(game.world.entities.values()):
            if unit.kind=="enemy":
                api.GetEngineCompFactory().CreateGame(api.GetLevelId()).KillEntity(unit.id)
        engine.ServerFrame(1/30)
    finish()
    assert len(seen("ServerFinished"))==1
    engine.Receive(False)
    assert seen("ClientFinished")==seen("ServerFinished")
    return frame
