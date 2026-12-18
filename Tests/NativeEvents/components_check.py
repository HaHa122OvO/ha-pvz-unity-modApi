# -*- coding: utf-8 -*-
"""对嵌入式 CPython 和 C# 的公开组件做端到端回归"""
import _unity
import mod.server.extraServerApi as server
import mod.client.extraClientApi as client
from mod.common.entities import CLIENT_FRAME, START_TICK, END_TICK


def Check(system, display):
    """在独立的测试关卡上验证组件状态、两端隔离和清场"""
    system.Reset()
    levelId = server.GetLevelId()
    sf, cf = server.GetEngineCompFactory(), client.GetEngineCompFactory()
    game, view = sf.CreateGame(levelId), cf.CreateGame(levelId)
    assert server.GetPlatform() == client.GetPlatform() == 0
    assert client.GetLocalPlayerId() == "local:1"
    world = system.world
    plant = world.grid[0, 0].id
    walker = world.Create("core:walker", 1, 725)
    uid = str(walker.id)
    pos = sf.CreatePos(uid)
    assert pos.GetPos() == (725, 227) and not pos.SetPos((1, 2, 3))
    assert not sf.CreatePos(plant).SetPos((294, 128))
    assert sf.CreatePos(plant).SetPos((454, 227)) and world.grid[1, 3].id == plant
    assert (0, 0) not in world.grid
    assert pos.SetPos((515, 227)) and cf.CreatePos(uid).GetPos() == (515, 227)
    assert not hasattr(cf.CreatePos(uid), "SetPos")
    player = client.GetLocalPlayerId()
    assert len(cf.CreatePos(player).GetPos()) == 2
    assert uid in view.GetEntitiesAround(player, 10000)
    assert server.GetEngineActor()[uid] == client.GetEngineActor()[uid] == dict(identifier="core:walker")
    assert cf.CreateEngineType(uid).GetEngineTypeStr() == sf.CreateEngineType(uid).GetEngineTypeStr() == "core:walker"
    tags = sf.CreateTag(uid)
    assert tags.AddEntityTag("近战") and not tags.AddEntityTag("近战")
    assert tags.EntityHasTag("近战") and tags.GetEntityTags() == ["近战"]
    filters = {"all_of": [{"test":"is_family","value":"enemy"},{"test":"has_tag","value":"近战"}]}
    assert sf.CreateGame(plant).GetEntitiesAround(plant, 62, filters) == [uid]
    assert cf.CreateGame(plant).GetEntitiesAroundByType(plant, 62, client.GetEngineEnum().EntityType.Enemy) == [uid]
    for comp in (game, view):
        assert uid in comp.GetEntitiesInSquareArea((490, 220), (540, 235))
        assert uid not in comp.GetEntitiesInSquareArea((540, 220), (560, 235))
        assert comp.GetEntitiesInSquareArea((540, 235), (490, 220)) == []
        assert comp.GetEntitiesInSquareArea((490, 220, 0), (540, 235)) == []
    assert tags.RemoveEntityTag("近战") and not tags.EntityHasTag("近战")
    assert game.GetEntityDamage(uid) == 72
    events = sf.CreateEntityEvent(uid)
    assert events.AddActorComponent("ha:attack", '{"damage":99}')
    assert game.GetEntityDamage(uid,plant) == 99 and events.GetComponents()["ha:attack"]["damage"] == 99
    other = world.Create("core:walker", 0, 700)
    assert game.GetEntityDamage(other.id) == 72
    assert not events.AddActorComponent("ha:walker", '{"speed":-1}')
    assert events.RemoveActorComponent("ha:attack") and game.GetEntityDamage(uid)==72
    ai = sf.CreateControlAi(uid)
    assert ai.SetBlockControlAi(False,True) and not ai.GetBlockControlAi()
    world.runtime.Step(walker, 1/30)
    assert walker.x == 515
    assert ai.SetBlockControlAi(True) and ai.GetBlockControlAi()
    world.runtime.Step(walker, 1/30)
    assert walker.x < 515
    hurt = sf.CreateHurt(uid)
    assert hurt.ImmuneDamage(True) and not hurt.Hurt(12,"test")
    assert hurt.ImmuneDamage(False) and hurt.Hurt(12,"test")
    data = sf.CreateExtraData(uid)
    assert data.SetExtraData("x",{"消息":["2020-10-10", 3]},False) and data.SaveExtraData()
    assert data.GetWholeExtraData()["x"] == data.GetExtraData("x") == {"消息":["2020-10-10",3]}
    assert data.CleanExtraData("x") and data.GetExtraData("x") is None
    level = sf.CreateExtraData(levelId)
    assert level.SetExtraData("test", 13)
    cfg = cf.CreateConfigClient(levelId)
    assert cfg.SetConfigData("test_1", {"a":1},True) and cfg.GetConfigData("test_1",True) == {"a":1}
    assert not cfg.SetConfigData("../bad",{}) and cfg.GetConfigData("test_1")=={}
    local = display.CreateClientEntityByTypeStr("core:pea", (460,227), 10)
    assert local and not game.IsEntityAlive(local) and local not in server.GetEngineActor()
    assert cf.CreatePos(local).GetPos() == (460,227) and sf.CreatePos(local).GetPos() is None
    assert view.GetEntitiesAroundForClientEntity(plant,20) == [local]
    display.DestroyClientEntity(uid)
    assert game.IsEntityAlive(uid)
    display.DestroyClientEntity(local)
    assert cf.CreatePos(local).GetPos() is None
    drawing = cf.CreateDrawing(levelId)
    box = drawing.AddBoxShape((100,100),(20,30))
    assert box.SetBoxScale((7,8)) and box.GetBoxScale()==(7,8)
    assert box.SetColor((.8,1,0)) and box.GetColor()==(.8,1,0)
    arrow = drawing.AddArrowShape((100,100),(140,120))
    assert arrow.SetLength(5) and arrow.GetLength()==5 and arrow.SetSegments(16)
    assert arrow.GetSegments()==16 and arrow.GetType()==client.GetEngineEnum().ShapeType.Arrow
    assert arrow.SetVisible(False) and not arrow.GetVisible()
    line = drawing.AddLineShape((2,3),(4,5))
    assert line.SetEndPos((6,7)) and line.GetEndPos()==(6,7)
    circle = drawing.AddCircleShape((30,50),12)
    assert circle.SetRadius(6) and circle.GetRadius()==6
    sphere = drawing.AddSphereShape((90,80),10)
    assert sphere.SetPriority(3) and sphere.GetPriority()==3
    label = drawing.AddTextShape((3,4),"文字")
    assert label.SetText("新") and label.GetText()=="新" and label.SetPos((1,1)) and label.GetPos()==(1,1)
    boards = cf.CreateTextBoard(levelId)
    b = boards.CreateTextBoardInWorld("头顶",(1,1,1,1))
    assert boards.SetBoardBindEntity(b,uid,(0,-40),15)
    assert boards.SetBoardScale(b,(1,2)) and not boards.SetBoardScale(b,(-1,2))
    assert boards.SetBoardFaceCamera(b,False) and boards.SetBoardDepthTest(b,False)
    assert boards.SetBoardTextColor(b,(1,1,0,1)) and boards.SetBoardBackgroundColor(b,(0,0,0,.5))
    assert boards.SetText(b,"测试") and boards.SetBoardRot(b,25) and boards.SetBoardPos(b,(2,-30))
    system.Sync()
    display.Render()
    assert boards.RemoveTextBoard(b) and not boards.RemoveTextBoard(b)
    assert label.Remove() and drawing.RemoveAll() and not box.Remove()
    received=[]
    assert game.AddTimer(0,None) is None
    game.AddTimer(.05,lambda v,n:received.append(v+n),2,n=3)
    timer=view.AddRepeatedTimer(.1,received.append,7)
    for _ in range(2):
        _unity.entity(START_TICK)
        _unity.entity(END_TICK)
        _unity.entity(CLIENT_FRAME,0,.1)
    assert received==[7,5,7] and server.GetServerTickTime()>=0
    view.CancelTimer(timer)
    _unity.entity(CLIENT_FRAME,0,.1)
    assert received==[7,5,7]
    system.Reset()
    assert level.GetExtraData("test")==13 and level.CleanExtraData("test")
    print("PASS: managed actor, AI, tags, data, client actors, drawing, text boards, timers")
