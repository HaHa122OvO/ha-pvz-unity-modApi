# API index

[简体中文](PvZ-Interfaces.md) · **English** · [Modding guide](PvZ-ModAPI.en.md) · [Event index](PvZ-Events.en.md)

Run each example inside a mod callback. Shared methods use the server import in examples. An entity ID is valid only within its battle. For coordinates, threads, startup and timers, see the [modding guide](PvZ-ModAPI.en.md#execution-model).

| Category | Side | API |
| :--- | :--- | :--- |
| Players and collisions | Server and client | [`GetPlayerList`](#getplayerlist) · [`CreatePlayer`](#createplayer) · [`OpenPlayerHitMobDetection`](#openplayerhitmobdetection) · [`ClosePlayerHitMobDetection`](#closeplayerhitmobdetection) |
| Effects | Server and client | [`CreateEffect`](#createeffect) · [`GetAllEffects`](#getalleffects) · [`HasEffect`](#haseffect) |
| Effects | Server | [`GetLoadEffects`](#getloadeffects) · [`AddEffectToEntity`](#addeffecttoentity) · [`RemoveEffectFromEntity`](#removeeffectfromentity) |
| Database | Server and client | [`Open`](#open) · [`Execute`](#execute) · [`Query`](#query) · [`ExecuteScalar`](#executescalar) · [`BeginTransaction`](#begintransaction) · [`Commit`](#commit) · [`Rollback`](#rollback) · [`Close`](#close) |
| Engine | Server and client | [`GetLevelId`](#getlevelid) · [`GetEngineCompFactory`](#getenginecompfactory) · [`GetEngineEnum`](#getengineenum) · [`GetEngineNamespace`](#getenginenamespace) · [`GetEngineSystemName`](#getenginesystemname) · [`GetModList`](#getmodlist) |
| Mod registration | Server and client | [`Binding`](#binding) · [`InitServer`](#initserver) · [`DestroyServer`](#destroyserver) · [`InitClient`](#initclient) · [`DestroyClient`](#destroyclient) |
| Server API | Server | [`GetServerSystemCls`](#getserversystemcls) · [`RegisterSystem`](#registersystem-server) · [`GetSystem`](#getsystem-server) · [`GetModConfigJson`](#getmodconfigjson-server) · [`GetCustomGoalCls`](#getcustomgoalcls) · [`AddEntityTickEventWhiteList`](#addentitytickeventwhitelist) · [`GetPvZVersion`](#getpvzversion-server) · [`GetPlatform`](#getplatform-server) · [`GetEngineActor`](#getengineactor-server) · [`GetServerTickTime`](#getserverticktime) |
| Client API | Client | [`GetLocalPlayerId`](#getlocalplayerid) · [`GetClientSystemCls`](#getclientsystemcls) · [`RegisterSystem`](#registersystem-client) · [`GetSystem`](#getsystem-client) · [`GetModConfigJson`](#getmodconfigjson-client) · [`GetNativeScreenManagerCls`](#getnativescreenmanagercls) · [`GetUIScreenProxyCls`](#getuiscreenproxycls) · [`GetPvZVersion`](#getpvzversion-client) · [`GetPlatform`](#getplatform-client) · [`GetEngineActor`](#getengineactor-client) · [`GetEngineVersion`](#getengineversion) · [`GetIP`](#getip) |
| Server factory | Server | [`CreateLog`](#createlog-server) · [`CreateGame`](#creategame-server) · [`CreatePos`](#createpos-server) · [`CreateEngineType`](#createenginetype-server) · [`CreateEntityEvent`](#createentityevent) · [`CreateControlAi`](#createcontrolai) · [`CreateTag`](#createtag) · [`CreateExtraData`](#createextradata) · [`CreatePlant`](#createplant) · [`CreateHurt`](#createhurt) · [`CreateAttr`](#createattr) · [`CreateProjectile`](#createprojectile) · [`CreateComponent`](#createcomponent) |
| Client factory | Client | [`CreateQueryVariable`](#createqueryvariable) · [`CreatePos`](#createpos-client) · [`CreateEngineType`](#createenginetype-client) · [`CreateConfigClient`](#createconfigclient) · [`CreateTextBoard`](#createtextboard) · [`CreateDrawing`](#createdrawing) · [`CreateUI`](#createui) · [`CreateCustomAudio`](#createcustomaudio) · [`CreateLog`](#createlog-client) · [`CreateInput`](#createinput) · [`CreateGame`](#creategame-client) |
| Shared systems | Server and client | [`ListenForEvent`](#listenforevent) · [`UnListenForEvent`](#unlistenforevent) · [`UnListenAllEvents`](#unlistenallevents) · [`CreateEventData`](#createeventdata) · [`BroadcastEvent`](#broadcastevent) · [`Update`](#update) · [`Destroy`](#destroy) |
| Server systems | Server | [`NotifyToClient`](#notifytoclient) · [`BroadcastToAllClient`](#broadcasttoallclient) |
| Client systems | Client | [`CreateClientEntityByTypeStr`](#createcliententitybytypestr) · [`DestroyClientEntity`](#destroycliententity) · [`NotifyToServer`](#notifytoserver) |
| Battle | Server | [`SetHurtCD`](#sethurtcd) · [`GetSun`](#getsun) · [`SetSun`](#setsun) · [`DropSun`](#dropsun) · [`GetTick`](#gettick) · [`GetDay`](#getday) · [`GetBattleResult`](#getbattleresult) · [`GetCardList`](#getcardlist) · [`GetEntityConfig`](#getentityconfig) · [`Notify`](#notify) · [`AddSun`](#addsun) · [`IsEntityAlive`](#isentityalive) · [`DestroyEntity`](#destroyentity) · [`KillEntity`](#killentity) · [`GetPythonBehaviors`](#getpythonbehaviors) |
| Client resources | Client | [`GetClientEntityConfig`](#getcliententityconfig) |
| Localization | Server and client | [`GetChinese`](#getchinese) |
| Search and timers | Server and client | [`AddTimer`](#addtimer) · [`AddRepeatedTimer`](#addrepeatedtimer) · [`CancelTimer`](#canceltimer) · [`GetEntitiesAround`](#getentitiesaround) · [`GetEntitiesAroundByType`](#getentitiesaroundbytype) · [`GetEntitiesInSquareArea`](#getentitiesinsquarearea) |
| Attack power | Server | [`GetEntityDamage`](#getentitydamage) |
| Client environment | Client | [`GetEntitiesAroundForClientEntity`](#getentitiesaroundforcliententity) · [`GetFps`](#getfps) · [`GetClipboardContent`](#getclipboardcontent) · [`SetClipboardContent`](#setclipboardcontent) |
| Plant unlocks | Server | [`UnlockPlant`](#unlockplant) · [`IsPlantUnlocked`](#isplantunlocked) · [`GetUnlockedPlants`](#getunlockedplants) |
| Attributes and damage | Server | [`Fire`](#fire) · [`GetAttrValue`](#getattrvalue) · [`GetAttrMaxValue`](#getattrmaxvalue) · [`ImmuneDamage`](#immunedamage) · [`Hurt`](#hurt) · [`SetAttrMaxValue`](#setattrmaxvalue) · [`SetAttrValue`](#setattrvalue) |
| Reading position | Server and client | [`GetPos`](#getpos-entity) · [`GetRow`](#getrow) |
| Moving entities | Server | [`SetPos`](#setpos-entity) |
| Types | Server and client | [`GetEngineTypeStr`](#getenginetypestr) |
| Tags | Server | [`AddEntityTag`](#addentitytag) · [`EntityHasTag`](#entityhastag) · [`GetEntityTags`](#getentitytags) · [`RemoveEntityTag`](#removeentitytag) |
| AI control | Server | [`SetBlockControlAi`](#setblockcontrolai) · [`GetBlockControlAi`](#getblockcontrolai) |
| Entity components | Server | [`AddActorComponent`](#addactorcomponent) · [`RemoveActorComponent`](#removeactorcomponent) · [`GetComponents`](#getcomponents) · [`AddActorComponentGroup`](#addactorcomponentgroup) · [`RemoveActorComponentGroup`](#removeactorcomponentgroup) |
| Extra data | Server | [`SetExtraData`](#setextradata) · [`GetExtraData`](#getextradata) · [`GetWholeExtraData`](#getwholeextradata) · [`SaveExtraData`](#saveextradata) · [`CleanExtraData`](#cleanextradata) |
| Client settings | Client | [`GetConfigData`](#getconfigdata) · [`SetConfigData`](#setconfigdata) |
| Custom goals | Server | [`GetEntityId`](#getentityid) · [`GetArgs`](#getargs) · [`CanUse`](#canuse) · [`CanContinueToUse`](#cancontinuetouse) · [`CanBeInterrupted`](#canbeinterrupted) · [`Start`](#start) · [`Tick`](#tick) · [`Stop`](#stop) |
| Render variables | Client | [`Register`](#register) · [`Set`](#set) · [`Get`](#get) |
| Input | Client | [`GetMousePosition`](#getmouseposition) · [`GetKeyDown`](#getkeydown) · [`GetDeltaTime`](#getdeltatime) |
| Canvas | Client | [`DrawImage`](#drawimage) · [`DrawEntity`](#drawentity) · [`DrawRect`](#drawrect) · [`DrawText`](#drawtext) |
| Audio | Client | [`PlaySound`](#playsound) · [`PlayMusic`](#playmusic) · [`DisableOriginMusic`](#disableoriginmusic) · [`PlayCustomMusic`](#playcustommusic) · [`PlayCustomUIMusic`](#playcustomuimusic) · [`PlayGlobalCustomMusic`](#playglobalcustommusic) · [`SetCustomMusicLoop`](#setcustommusicloop) · [`SetCustomMusicLoopById`](#setcustommusicloopbyid) · [`StopCustomMusic`](#stopcustommusic) · [`StopCustomMusicById`](#stopcustommusicbyid) |
| Logging | Server and client | [`Log`](#log) · [`LogWarning`](#logwarning) · [`LogError`](#logerror) |
| Text boards | Client | [`CreateTextBoardInWorld`](#createtextboardinworld) · [`RemoveTextBoard`](#removetextboard) · [`SetBoardBackgroundColor`](#setboardbackgroundcolor) · [`SetBoardBindEntity`](#setboardbindentity) · [`SetBoardDepthTest`](#setboarddepthtest) · [`SetBoardFaceCamera`](#setboardfacecamera) · [`SetBoardPos`](#setboardpos) · [`SetBoardRot`](#setboardrot) · [`SetBoardScale`](#setboardscale) · [`SetBoardTextColor`](#setboardtextcolor) · [`SetText`](#settext-text-board) |
| Drawing | Client | [`AddBoxShape`](#addboxshape) · [`AddLineShape`](#addlineshape) · [`AddArrowShape`](#addarrowshape) · [`AddCircleShape`](#addcircleshape) · [`AddSphereShape`](#addsphereshape) · [`AddTextShape`](#addtextshape) · [`RemoveAll`](#removeall) |
| Shapes | Client | [`GetBoxScale`](#getboxscale) · [`SetBoxScale`](#setboxscale) · [`GetColor`](#getcolor) · [`SetColor`](#setcolor) · [`GetEndPos`](#getendpos) · [`SetEndPos`](#setendpos) · [`GetLength`](#getlength) · [`SetLength`](#setlength) · [`GetPos`](#getpos-shape) · [`SetPos`](#setpos-shape) · [`GetPriority`](#getpriority) · [`SetPriority`](#setpriority) · [`GetRadius`](#getradius) · [`SetRadius`](#setradius) · [`GetSegments`](#getsegments) · [`SetSegments`](#setsegments) · [`GetText`](#gettext) · [`SetText`](#settext-shape) · [`GetType`](#gettype) · [`GetVisible`](#getvisible) · [`SetVisible`](#setvisible-shape) · [`Remove`](#remove) |
| Screen management | Client | [`instance`](#instance) · [`RegisterScreenProxy`](#registerscreenproxy) · [`UnRegisterScreenProxy`](#unregisterscreenproxy) |
| Screen proxies | Client | [`GetScreenNode`](#getscreennode) · [`OnCreate`](#oncreate) · [`OnTick`](#ontick) · [`OnDestroy`](#ondestroy) |
| Screen nodes | Client | [`GetBaseUIControl`](#getbaseuicontrol) |
| Controls | Client | [`SetVisible`](#setvisible-ui-control) · [`SetPosition`](#setposition) · [`SetSize`](#setsize) · [`SetText`](#settext-ui-control) · [`SetSprite`](#setsprite) |

## GetPlayerList

Server and client

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- Description

  List players that have joined on this side

- Parameters

  None

- Returns

| Type | Description |
| :--- | :--- |
| list[str] | Player IDs, currently local:1 in a local session |

- Example

```python
import mod.server.extraServerApi as serverApi

players = serverApi.GetPlayerList()
```

## CreatePlayer

Server and client

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- Description

  Bind collision detection to a player or mob

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| playerId | str or int | Player or mob ID |

- Returns

| Type | Description |
| :--- | :--- |
| PlayerCompServer / PlayerCompClient | Local component |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlayer(playerId)
```

## OpenPlayerHitMobDetection

Server and client

method in `mod.server.component.playerCompServer.PlayerCompServer`

method in `mod.client.component.playerCompClient.PlayerCompClient`

- Description

  Enable local overlap detection using a pointer for the player and 2D boxes for mobs

- Parameters

  None

- Returns

| Type | Description |
| :--- | :--- |
| bool | False for missing entities and projectiles |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlayer(playerId)
ok = comp.OpenPlayerHitMobDetection()
```

## ClosePlayerHitMobDetection

Server and client

method in `mod.server.component.playerCompServer.PlayerCompServer`

method in `mod.client.component.playerCompClient.PlayerCompClient`

- Description

  Disable local overlap detection using a pointer for the player and 2D boxes for mobs

- Parameters

  None

- Returns

| Type | Description |
| :--- | :--- |
| bool | False for missing entities and projectiles |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlayer(playerId)
ok = comp.ClosePlayerHitMobDetection()
```

## CreateEffect

Server and client

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- Description

  Bind an effect component

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| entityId | str or int | Battle entity ID |

- Returns

| Type | Description |
| :--- | :--- |
| EffectComponentServer / EffectComponentClient | Read only on the client |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
```

## GetAllEffects

Server and client

method in `mod.server.component.effectCompServer.EffectComponentServer`

method in `mod.client.component.effectCompClient.EffectComponentClient`

- Description

  Read active effects, using the latest TCP snapshot on the client

- Parameters

  None

- Returns

| Type | Description |
| :--- | :--- |
| list[dict] / None | None if missing or no effects |

| Field | Type | Description |
| :--- | :--- | :--- |
| effectName | str | Effect ID |
| duration | int | Remaining seconds, rounded up |
| duration_f | float | Remaining seconds |
| amplifier | int | Zero-based level |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
effects = comp.GetAllEffects()
```

## HasEffect

Server and client

method in `mod.server.component.effectCompServer.EffectComponentServer`

method in `mod.client.component.effectCompClient.EffectComponentClient`

- Description

  Check for a specific active effect

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| effectName | str | Loaded effect identifier |

- Returns

| Type | Description |
| :--- | :--- |
| bool | Whether present |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
active = comp.HasEffect("ha:frost")
```

## GetLoadEffects

Server

method in `mod.server.component.effectCompServer.EffectComponentServer`

- Description

  List effects registered by all packs

- Parameters

  None

- Returns

| Type | Description |
| :--- | :--- |
| list[str] | Loaded identifiers |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
names = comp.GetLoadEffects()
```

## AddEffectToEntity

Server

method in `mod.server.component.effectCompServer.EffectComponentServer`

- Description

  Higher levels replace level and time. Equal levels can extend time. Otherwise only particle visibility changes. Cancellable before application

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| effectName | str | Loaded effect identifier |
| duration | float | Seconds, zero for an instant effect |
| amplifier | int | Zero-based level, 0 to 255, default 0 |
| showParticles | bool | Show particles, default True |

- Returns

| Type | Description |
| :--- | :--- |
| bool | True on application or refresh, False for particle-only changes |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
ok = comp.AddEffectToEntity("speed", 30.0, 2, True)
```

## RemoveEffectFromEntity

Server

method in `mod.server.component.effectCompServer.EffectComponentServer`

- Description

  Remove the effect and dispatch its removal event synchronously

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| effectName | str | Loaded effect identifier |

- Returns

| Type | Description |
| :--- | :--- |
| bool | Whether removed |

- Example

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
ok = comp.RemoveEffectFromEntity("speed")
```

## GetLevelId

Server and client

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

Return the current level ID.

No parameters.

**Returns**  `str`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetLevelId()
```

[Back to index](#api-index)

## GetEngineCompFactory

Server and client

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

Return the component factory for this side.

No parameters.

**Returns**  `EngineCompFactoryServer / EngineCompFactoryClient`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineCompFactory()
```

[Back to index](#api-index)

## GetEngineEnum

Server and client

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

Access the engine's enum definitions.

No parameters.

**Returns**  `type[EngineEnum]`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineEnum()
```

[Back to index](#api-index)

## GetEngineNamespace

Server and client

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

Return the namespace used by engine events.

No parameters.

**Returns**  `str`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineNamespace()
```

[Back to index](#api-index)

## GetEngineSystemName

Server and client

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

Return the name of the engine event source.

No parameters.

**Returns**  `str`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineSystemName()
```

[Back to index](#api-index)

## GetModList

Server and client

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

List the packs accepted by C# in load order.

No parameters.

**Returns**  `list[dict]`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetModList()
```

[Back to index](#api-index)

## Binding

Server and client

method in `mod.common.mod.Mod`

Bind the entry class declared in modMain.py.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| version | str | Mod version |

**Returns**  `Callable`

```python
from mod.common.mod import Mod
@Mod.Binding("ha_demo", "1.0.0")
class Demo:
    pass
```

[Back to index](#api-index)

## InitServer

Server and client

method in `mod.common.mod.Mod`

Mark the server initialization hook.

No parameters.

**Returns**  `Callable`

```python
from mod.common.mod import Mod
@Mod.InitServer()
def on_event(self):
    pass
```

[Back to index](#api-index)

## DestroyServer

Server and client

method in `mod.common.mod.Mod`

Mark the server shutdown hook.

No parameters.

**Returns**  `Callable`

```python
from mod.common.mod import Mod
@Mod.DestroyServer()
def on_event(self):
    pass
```

[Back to index](#api-index)

## InitClient

Server and client

method in `mod.common.mod.Mod`

Mark the client initialization hook.

No parameters.

**Returns**  `Callable`

```python
from mod.common.mod import Mod
@Mod.InitClient()
def on_event(self):
    pass
```

[Back to index](#api-index)

## DestroyClient

Server and client

method in `mod.common.mod.Mod`

Mark the client shutdown hook.

No parameters.

**Returns**  `Callable`

```python
from mod.common.mod import Mod
@Mod.DestroyClient()
def on_event(self):
    pass
```

[Back to index](#api-index)

## GetServerSystemCls

Server

method in `mod.server.extraServerApi`

Get the base class required for server systems.

No parameters.

**Returns**  `type[ServerSystem]`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetServerSystemCls()
```

[Back to index](#api-index)

## RegisterSystem Server

Server

method in `mod.server.extraServerApi`

Register and instantiate the server system by dotted class path.

| Parameter | Type | Meaning |
| --- | --- | --- |
| nameSpace | str | Mod namespace |
| systemName | str | Registered system name |
| clsPath | str | Dotted class path from the behavior pack |

**Returns**  `ServerSystem`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.RegisterSystem("ha_demo", "Demo", "scripts.server.Demo")
```

[Back to index](#api-index)

## GetSystem Server

Server

method in `mod.server.extraServerApi`

Find a server system by namespace and registered name.

| Parameter | Type | Meaning |
| --- | --- | --- |
| nameSpace | str | Mod namespace |
| systemName | str | Registered system name |

**Returns**  `ServerSystem | None`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetSystem("ha_demo", "Demo")
```

[Back to index](#api-index)

## GetModConfigJson Server

Server

method in `mod.server.extraServerApi`

Read a JSON object under behavior_pack/modconfigs. Omit the extension if desired. A missing or invalid object returns an empty dictionary.

| Parameter | Type | Meaning |
| --- | --- | --- |
| path | str | Relative path |

**Returns**  `dict`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetModConfigJson("monster")
walker = serverApi.GetModConfigJson("monster/walker")
```

[Back to index](#api-index)

## GetCustomGoalCls

Server

method in `mod.server.extraServerApi`

Get the base class for Python entity goals.

No parameters.

**Returns**  `type[CustomGoal]`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetCustomGoalCls()
```

[Back to index](#api-index)

## AddEntityTickEventWhiteList

Server

method in `mod.server.extraServerApi`

Opt an entity type into EntityTickServerEvent at 20 Hz. Regular simulation continues at 30 Hz.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.AddEntityTickEventWhiteList("core:pea")
```

[Back to index](#api-index)

## GetPvZVersion Server

Server

method in `mod.server.extraServerApi`

Read the game version.

No parameters.

**Returns**  `str`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetPvZVersion()
```

[Back to index](#api-index)

## GetPlatform Server

Server

method in `mod.server.extraServerApi`

Identify the current platform.

No parameters.

**Returns**  `int`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetPlatform()
```

[Back to index](#api-index)

## GetEngineActor Server

Server

method in `mod.server.extraServerApi`

List loaded combat entities, excluding players and client-only actors.

No parameters.

**Returns**  `dict`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineActor()
```

[Back to index](#api-index)

## GetServerTickTime

Server

method in `mod.server.extraServerApi`

Read the duration of the last server tick in milliseconds.

No parameters.

**Returns**  `float`

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetServerTickTime()
```

[Back to index](#api-index)

## GetLocalPlayerId

Client

method in `mod.client.extraClientApi`

Return the local player ID.

No parameters.

**Returns**  `str`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetLocalPlayerId()
```

[Back to index](#api-index)

## GetClientSystemCls

Client

method in `mod.client.extraClientApi`

Get the base class required for client systems.

No parameters.

**Returns**  `type[ClientSystem]`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetClientSystemCls()
```

[Back to index](#api-index)

## RegisterSystem Client

Client

method in `mod.client.extraClientApi`

Register and instantiate the client system by dotted class path.

| Parameter | Type | Meaning |
| --- | --- | --- |
| nameSpace | str | Mod namespace |
| systemName | str | Registered system name |
| clsPath | str | Dotted class path from the behavior pack |

**Returns**  `ClientSystem`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.RegisterSystem("ha_demo", "Demo", "scripts.server.Demo")
```

[Back to index](#api-index)

## GetSystem Client

Client

method in `mod.client.extraClientApi`

Find a client system by namespace and registered name.

| Parameter | Type | Meaning |
| --- | --- | --- |
| nameSpace | str | Mod namespace |
| systemName | str | Registered system name |

**Returns**  `ClientSystem | None`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetSystem("ha_demo", "Demo")
```

[Back to index](#api-index)

## GetModConfigJson Client

Client

method in `mod.client.extraClientApi`

Read a JSON object under resource_pack/modconfigs. A missing or invalid object returns an empty dictionary.

| Parameter | Type | Meaning |
| --- | --- | --- |
| path | str | Relative path |

**Returns**  `dict`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetModConfigJson("monster")
walker = clientApi.GetModConfigJson("monster/walker")
```

[Back to index](#api-index)

## GetNativeScreenManagerCls

Client

method in `mod.client.extraClientApi`

Get the native screen manager class.

No parameters.

**Returns**  `type[NativeScreenManager]`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetNativeScreenManagerCls()
```

[Back to index](#api-index)

## GetUIScreenProxyCls

Client

method in `mod.client.extraClientApi`

Get the base class for native UI proxies.

No parameters.

**Returns**  `type[CustomUIScreenProxy]`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetUIScreenProxyCls()
```

[Back to index](#api-index)

## GetPvZVersion Client

Client

method in `mod.client.extraClientApi`

Read the game version.

No parameters.

**Returns**  `str`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetPvZVersion()
```

[Back to index](#api-index)

## GetPlatform Client

Client

method in `mod.client.extraClientApi`

Identify the current platform.

No parameters.

**Returns**  `int`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetPlatform()
```

[Back to index](#api-index)

## GetEngineActor Client

Client

method in `mod.client.extraClientApi`

List loaded combat entities, excluding players and client-only actors.

No parameters.

**Returns**  `dict`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetEngineActor()
```

[Back to index](#api-index)

## GetEngineVersion

Client

method in `mod.client.extraClientApi`

Read the Unity version string.

No parameters.

**Returns**  `str`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetEngineVersion()
```

[Back to index](#api-index)

## GetIP

Client

method in `mod.client.extraClientApi`

Get the local IPv4 address without contacting an external service.

No parameters.

**Returns**  `str`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetIP()
```

[Back to index](#api-index)

## CreateLog Server

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Access the server logger.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `LogComponentServer | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateLog(levelId)
```

[Back to index](#api-index)

## CreateGame Server

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Access the current level and battle.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | int&#124;str | Current level ID |

**Returns**  `GameComponentServer | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateGame(levelId)
```

[Back to index](#api-index)

## CreatePos Server

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Read or move an entity in two dimensions.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `PosComponentServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreatePos(entityId)
```

[Back to index](#api-index)

## CreateEngineType Server

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Inspect the server entity type.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `EngineTypeComponentServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateEngineType(entityId)
```

[Back to index](#api-index)

## CreateEntityEvent

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Manage components on one entity instance.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `EntityEventComponentServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateEntityEvent(entityId)
```

[Back to index](#api-index)

## CreateControlAi

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Control the built-in AI.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `ControlAiCompServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateControlAi(entityId)
```

[Back to index](#api-index)

## CreateTag

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Manage entity tags.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `TagComponentServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateTag(entityId)
```

[Back to index](#api-index)

## CreateExtraData

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Access entity data or persistent level data.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `ExDataCompServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateExtraData(entityId)
```

[Back to index](#api-index)

## CreatePlant

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Manage permanent plant unlocks.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `PlantComponentServer | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreatePlant(levelId)
```

[Back to index](#api-index)

## CreateHurt

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Apply damage to an entity.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `HurtCompServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateHurt(entityId)
```

[Back to index](#api-index)

## CreateAttr

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Inspect and modify health.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int | Entity instance ID in this battle |

**Returns**  `AttrCompServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateAttr(entityId)
```

[Back to index](#api-index)

## CreateProjectile

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Fire projectiles from this entity.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int | Entity instance ID in this battle |

**Returns**  `ProjectileComponentServer`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateProjectile(entityId)
```

[Back to index](#api-index)

## CreateComponent

Server

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

Access the entity component by name.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int | Entity instance ID in this battle |
| identifier | str | Namespaced entity type |

**Returns**  `dict | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateComponent(entityId, "ha:health")
```

[Back to index](#api-index)

## CreateQueryVariable

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Register level variables or set per-entity animation values.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `QueryVariableComponentClient`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateQueryVariable(entityId)
```

[Back to index](#api-index)

## CreatePos Client

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Read client coordinates.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `PosComponentClient`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreatePos(entityId)
```

[Back to index](#api-index)

## CreateEngineType Client

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Inspect the client entity type.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `EngineTypeComponentClient`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateEngineType(entityId)
```

[Back to index](#api-index)

## CreateConfigClient

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Store local settings.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `ConfigCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateConfigClient(levelId)
```

[Back to index](#api-index)

## CreateTextBoard

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Manage world-space text boards.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `TextBoardComponentClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateTextBoard(levelId)
```

[Back to index](#api-index)

## CreateDrawing

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Create shapes on the canvas.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `DrawingCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateDrawing(levelId)
```

[Back to index](#api-index)

## CreateUI

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Draw images, entities, rectangles and text.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `UIComponentClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateUI(levelId)
```

[Back to index](#api-index)

## CreateCustomAudio

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Control client music and sound effects.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `AudioCustomComponentClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateCustomAudio(levelId)
```

[Back to index](#api-index)

## CreateLog Client

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Access the client logger.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `LogComponentClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateLog(levelId)
```

[Back to index](#api-index)

## CreateInput

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Read pointer, button and frame data.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

**Returns**  `InputComponentClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateInput(levelId)
```

[Back to index](#api-index)

## CreateGame Client

Client

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

Access client game services.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | int&#124;str | Current level ID |

**Returns**  `GameComponentClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateGame(levelId)
```

[Back to index](#api-index)

## ListenForEvent

Server and client

method in `mod.common.system.baseSystem.BaseSystem`

Subscribe on this side. Higher priorities run first. A parameterless event calls the handler with no arguments.

| Parameter | Type | Meaning |
| --- | --- | --- |
| namespace | str | Mod or event source namespace |
| systemName | str | Registered system name |
| eventName | str | Event key |
| instance | object | Callback owner, typically self |
| func | Callable | Callback function |
| priority | int | Higher values take precedence (default `0`) |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
self.ListenForEvent("ha_demo", "Demo", "GardenEvent", self, self.OnEvent)
```

[Back to index](#api-index)

## UnListenForEvent

Server and client

method in `mod.common.system.baseSystem.BaseSystem`

Remove a subscription using the same arguments as registration.

| Parameter | Type | Meaning |
| --- | --- | --- |
| namespace | str | Mod or event source namespace |
| systemName | str | Registered system name |
| eventName | str | Event key |
| instance | object | Callback owner, typically self |
| func | Callable | Callback function |
| priority | int | Higher values take precedence (default `0`) |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
self.UnListenForEvent("ha_demo", "Demo", "GardenEvent", self, self.OnEvent)
```

[Back to index](#api-index)

## UnListenAllEvents

Server and client

method in `mod.common.system.baseSystem.BaseSystem`

Remove every listener owned by this system on this side, including callbacks on other objects. Repeated calls are safe.

No parameters.

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
self.UnListenAllEvents()
```

[Back to index](#api-index)

## CreateEventData

Server and client

method in `mod.common.system.baseSystem.BaseSystem`

Create an empty event dictionary.

No parameters.

**Returns**  `dict`

```python
import mod.server.extraServerApi as serverApi
result = self.CreateEventData()
```

[Back to index](#api-index)

## BroadcastEvent

Server and client

method in `mod.common.system.baseSystem.BaseSystem`

Broadcast a custom event on this side using this system as the source.

| Parameter | Type | Meaning |
| --- | --- | --- |
| eventName | str | Event key |
| eventData | dict | Event dictionary |

**Returns**  `dict`

```python
import mod.server.extraServerApi as serverApi
result = self.BroadcastEvent("GardenEvent", {"value": 1})
```

[Back to index](#api-index)

## Update

Server and client

method in `mod.common.system.baseSystem.BaseSystem`

Run once per 1/30 game second while playing. The ready, paused and finished states suspend updates.

No parameters.

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
def Update(self):
    pass
```

[Back to index](#api-index)

## Destroy

Server and client

method in `mod.common.system.baseSystem.BaseSystem`

Release resources during system shutdown.

No parameters.

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
def Destroy(self):
    pass
```

[Back to index](#api-index)

## NotifyToClient

Server

method in `mod.server.system.serverSystem.ServerSystem`

Send a message to the specified player's client.

| Parameter | Type | Meaning |
| --- | --- | --- |
| targetId | str | Target instance ID |
| eventName | str | Event key |
| eventData | dict | Event dictionary |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
self.NotifyToClient("local:1", "GardenEvent", {"value": 1})
```

[Back to index](#api-index)

## BroadcastToAllClient

Server

method in `mod.server.system.serverSystem.ServerSystem`

Send a message to all connected clients.

| Parameter | Type | Meaning |
| --- | --- | --- |
| eventName | str | Event key |
| eventData | dict | Event dictionary |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
self.BroadcastToAllClient("GardenEvent", {"value": 1})
```

[Back to index](#api-index)

## CreateClientEntityByTypeStr

Client

method in `mod.client.system.clientSystem.ClientSystem`

Spawn a visual-only entity without occupying a tile or taking part in combat.

| Parameter | Type | Meaning |
| --- | --- | --- |
| engineTypeStr | str | Namespaced type |
| pos | tuple[float, float] | Two-dimensional position |
| rot | float | Rotation (default `0`) |

**Returns**  `str | None`

```python
import mod.client.extraClientApi as clientApi
result = self.CreateClientEntityByTypeStr("core:pea", (214, 128))
```

[Back to index](#api-index)

## DestroyClientEntity

Client

method in `mod.client.system.clientSystem.ClientSystem`

Remove a client-only entity. Combat IDs are ignored.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
self.DestroyClientEntity(entityId)
```

[Back to index](#api-index)

## NotifyToServer

Client

method in `mod.client.system.clientSystem.ClientSystem`

Send input to the server. The engine assigns the sender ID.

| Parameter | Type | Meaning |
| --- | --- | --- |
| eventName | str | Event key |
| eventData | dict | Event dictionary |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
self.NotifyToServer("GardenEvent", {"value": 1})
```

[Back to index](#api-index)

## SetHurtCD

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Set hurt protection in ticks. Only damage above the previous hit applies during protection. The default is zero.

| Parameter | Type | Meaning |
| --- | --- | --- |
| cdTime | int | Protection duration in ticks |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.SetHurtCD(3)
```

[Back to index](#api-index)

## GetSun

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Read available sun.

No parameters.

**Returns**  `int`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetSun()
```

[Back to index](#api-index)

## SetSun

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Set the sun balance.

| Parameter | Type | Meaning |
| --- | --- | --- |
| amount | int&#124;float | Amount to apply |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
comp.SetSun(25)
```

[Back to index](#api-index)

## DropSun

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Spawn a collectible sun drop.

| Parameter | Type | Meaning |
| --- | --- | --- |
| x | int&#124;float | Horizontal position |
| y | int&#124;float | Vertical position |
| amount | int | Amount to apply |
| targetY | int&#124;float | Target vertical position |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
comp.DropSun(214, 128, 25, 210)
```

[Back to index](#api-index)

## GetTick

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Get the simulation tick counter.

No parameters.

**Returns**  `int`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetTick()
```

[Back to index](#api-index)

## GetDay

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Get the daytime level number, or zero in the debug battle.

No parameters.

**Returns**  `int`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetDay()
```

[Back to index](#api-index)

## GetBattleResult

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Return won, lost or None until C# confirms the result.

No parameters.

**Returns**  `str | None`

```python
import mod.server.extraServerApi as serverApi
comp = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
result = comp.GetBattleResult()
```

[Back to index](#api-index)

## GetCardList

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Read the selected plant cards. The debug battle exposes all registered cards.

No parameters.

**Returns**  `list[str]`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetCardList()
```

[Back to index](#api-index)

## GetEntityConfig

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Read the entity's behavior definition.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |

**Returns**  `dict | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntityConfig("core:pea")
```

[Back to index](#api-index)

## Notify

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Dispatch a server battle event.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| **args | any | Named arguments |

**Returns**  `dict`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.Notify("fire")
```

[Back to index](#api-index)

## AddSun

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Adjust the C# balance, clamping it at zero.

| Parameter | Type | Meaning |
| --- | --- | --- |
| amount | int | Amount to apply |

**Returns**  `int`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.AddSun(25)
```

[Back to index](#api-index)

## IsEntityAlive

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Check whether an entity is alive. Projectiles without health count while present.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.IsEntityAlive(entityId)
```

[Back to index](#api-index)

## DestroyEntity

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Remove an entity, release its goals and tile, and emit removal without a death event.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.DestroyEntity(entityId)
```

[Back to index](#api-index)

## KillEntity

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Set health to zero, emit death and then remove. A pre-change listener may cancel it.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.KillEntity(entityId)
```

[Back to index](#api-index)

## GetPythonBehaviors

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Read the Python goal configuration sorted by priority by C#.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |

**Returns**  `list[dict]`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetPythonBehaviors("core:pea")
```

[Back to index](#api-index)

## GetClientEntityConfig

Client

method in `mod.client.component.gameCompClient.GameComponentClient`

Read the client definition with its localized name and description.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |

**Returns**  `dict | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetClientEntityConfig("core:pea")
```

[Back to index](#api-index)

## GetChinese

Server and client

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

Look up a key in zh_CN.lang. An unknown key returns the original key.

| Parameter | Type | Meaning |
| --- | --- | --- |
| key | str | Lookup key |

**Returns**  `str`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetChinese("entity.core:pea.name")
```

[Back to index](#api-index)

## AddTimer

Server and client

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

Schedule a one-shot callback. Server timers use simulation time and client timers use render time.

| Parameter | Type | Meaning |
| --- | --- | --- |
| delay | float | Interval in seconds |
| func | Callable | Callback function |
| *args | any | Positional arguments in order |
| **kwargs | any | Named arguments |

**Returns**  `CallLater | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.AddTimer(1.0, print, "Timer fired")
```

[Back to index](#api-index)

## AddRepeatedTimer

Server and client

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

Repeat a callback at the given interval. Zero runs at most once per tick or client frame.

| Parameter | Type | Meaning |
| --- | --- | --- |
| delay | float | Interval in seconds |
| func | Callable | Callback function |
| *args | any | Positional arguments in order |
| **kwargs | any | Named arguments |

**Returns**  `CallLater | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.AddRepeatedTimer(1.0, print, "Timer fired")
```

[Back to index](#api-index)

## CancelTimer

Server and client

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

Cancel a timer on the side that created it.

| Parameter | Type | Meaning |
| --- | --- | --- |
| timer | CallLater | Handle returned by the timer API |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
timer = comp.AddTimer(2.0, print, "Task complete")
comp.CancelTimer(timer)
```

[Back to index](#api-index)

## GetEntitiesAround

Server and client

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

Find entities in a square around an entity.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |
| radius | float | Radius |
| filters | dict&#124;None | Entity filter conditions (default `None`) |

**Returns**  `list[str]`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesAround(entityId, 100)
```

[Back to index](#api-index)

## GetEntitiesAroundByType

Server and client

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

Filter nearby entities by type.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |
| radius | float | Radius |
| entityType | int&#124;str | Entity type |

**Returns**  `list[str]`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesAroundByType(entityId, 100, serverApi.GetEngineEnum().EntityType.Enemy)
```

[Back to index](#api-index)

## GetEntitiesInSquareArea

Server and client

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

Find overlapping entities in a rectangle. Edge contact alone does not count.

| Parameter | Type | Meaning |
| --- | --- | --- |
| startPos | tuple[float, float] | Start point |
| endPos | tuple[float, float] | End point |

**Returns**  `list[str]`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesInSquareArea((180, 110), (350, 240))
```

[Back to index](#api-index)

## GetEntityDamage

Server

method in `mod.server.component.gameCompServer.GameComponentServer`

Get base direct attack damage, excluding skills and projectiles.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |
| targetEntityId | int&#124;str&#124;None | Target instance ID (default `None`) |

**Returns**  `float`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntityDamage(entityId)
```

[Back to index](#api-index)

## GetEntitiesAroundForClientEntity

Client

method in `mod.client.component.gameCompClient.GameComponentClient`

Find nearby client-only entities.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int&#124;str | Entity instance ID in this battle |
| radius | float | Radius |
| filters | dict&#124;None | Entity filter conditions (default `None`) |

**Returns**  `list[str]`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesAroundForClientEntity(entityId, 100)
```

[Back to index](#api-index)

## GetFps

Client

method in `mod.client.component.gameCompClient.GameComponentClient`

Read the current frame rate.

No parameters.

**Returns**  `float`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetFps()
```

[Back to index](#api-index)

## GetClipboardContent

Client

method in `mod.client.component.gameCompClient.GameComponentClient`

Read clipboard text.

No parameters.

**Returns**  `str | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetClipboardContent()
```

[Back to index](#api-index)

## SetClipboardContent

Client

method in `mod.client.component.gameCompClient.GameComponentClient`

Write clipboard text.

| Parameter | Type | Meaning |
| --- | --- | --- |
| content | str | Text content |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.SetClipboardContent("Plants vs. Zombies")
```

[Back to index](#api-index)

## UnlockPlant

Server

method in `mod.server.component.plantCompServer.PlantComponentServer`

Permanently unlock a registered plant without changing this deck. Only the first unlock returns True.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlant(levelId)
result = comp.UnlockPlant("core:pea")
```

[Back to index](#api-index)

## IsPlantUnlocked

Server

method in `mod.server.component.plantCompServer.PlantComponentServer`

Check availability for deck selection.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlant(levelId)
result = comp.IsPlantUnlocked("core:pea")
```

[Back to index](#api-index)

## GetUnlockedPlants

Server

method in `mod.server.component.plantCompServer.PlantComponentServer`

List all available plants including those outside the deck.

No parameters.

**Returns**  `list[str]`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlant(levelId)
result = comp.GetUnlockedPlants()
```

[Back to index](#api-index)

## Fire

Server

method in `mod.server.component.projectileCompServer.ProjectileComponentServer`

Fire a projectile in the same lane through C#.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |
| direction | str | Horizontal travel direction (default `'right'`) |

**Returns**  `int | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateProjectile(entityId)
result = comp.Fire("core:seed")
```

[Back to index](#api-index)

## GetAttrValue

Server

method in `mod.server.component.attrCompServer.AttrCompServer`

Read a current attribute value.

| Parameter | Type | Meaning |
| --- | --- | --- |
| attrType | int | Attribute type |

**Returns**  `int | float | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.GetAttrValue(serverApi.GetEngineEnum().AttrType.HEALTH)
```

[Back to index](#api-index)

## GetAttrMaxValue

Server

method in `mod.server.component.attrCompServer.AttrCompServer`

Read its maximum value.

| Parameter | Type | Meaning |
| --- | --- | --- |
| attrType | int | Attribute type |

**Returns**  `int | float | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.GetAttrMaxValue(serverApi.GetEngineEnum().AttrType.HEALTH)
```

[Back to index](#api-index)

## ImmuneDamage

Server

method in `mod.server.component.hurtCompServer.HurtCompServer`

Toggle damage immunity. Direct health changes still apply.

| Parameter | Type | Meaning |
| --- | --- | --- |
| immune | bool | Enable damage immunity |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateHurt(entityId)
result = comp.ImmuneDamage(True)
```

[Back to index](#api-index)

## Hurt

Server

method in `mod.server.component.hurtCompServer.HurtCompServer`

Request damage with an attacker and a cause.

| Parameter | Type | Meaning |
| --- | --- | --- |
| damage | int&#124;float | Damage amount |
| cause | str | Damage cause |
| attackerId | int&#124;str&#124;None | Attacker ID (default `None`) |
| childAttackerId | int&#124;str&#124;None | Secondary damage source (default `None`) |
| knocked | bool | Apply knockback (default `False`) |
| customTag | str | Custom damage label (default `''`) |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateHurt(entityId)
result = comp.Hurt(25, "script")
```

[Back to index](#api-index)

## SetAttrMaxValue

Server

method in `mod.server.component.attrCompServer.AttrCompServer`

Set maximum health and reduce current health if necessary.

| Parameter | Type | Meaning |
| --- | --- | --- |
| attrType | int | Attribute type |
| value | int&#124;float | Value to assign |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.SetAttrMaxValue(serverApi.GetEngineEnum().AttrType.HEALTH, 25)
```

[Back to index](#api-index)

## SetAttrValue

Server

method in `mod.server.component.attrCompServer.AttrCompServer`

Set current health up to the maximum. Zero removes the entity.

| Parameter | Type | Meaning |
| --- | --- | --- |
| attrType | int | Attribute type |
| value | int&#124;float | Value to assign |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.SetAttrValue(serverApi.GetEngineEnum().AttrType.HEALTH, 25)
```

[Back to index](#api-index)

## GetPos Entity

Server and client

method in `mod.server.component.posCompServer.PosComponentServer`

method in `mod.client.component.posCompClient.PosComponentClient`

Read the entity's two-dimensional coordinates.

No parameters.

**Returns**  `tuple[float, float] | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePos(entityId)
result = comp.GetPos()
```

[Back to index](#api-index)

## GetRow

Server and client

method in `mod.server.component.posCompServer.PosComponentServer`

method in `mod.client.component.posCompClient.PosComponentClient`

Read the lawn row.

No parameters.

**Returns**  `int | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePos(entityId)
result = comp.GetRow()
```

[Back to index](#api-index)

## SetPos Entity

Server

method in `mod.server.component.posCompServer.PosComponentServer`

Move the entity. Plants cannot occupy another plant's tile.

| Parameter | Type | Meaning |
| --- | --- | --- |
| pos | tuple[float, float] | Two-dimensional position |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePos(entityId)
result = comp.SetPos((214, 128))
```

[Back to index](#api-index)

## GetEngineTypeStr

Server and client

method in `mod.server.component.engineTypeCompServer.EngineTypeComponentServer`

method in `mod.client.component.engineTypeCompClient.EngineTypeComponentClient`

Read the namespaced type identifier.

No parameters.

**Returns**  `str | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEngineType(entityId)
result = comp.GetEngineTypeStr()
```

[Back to index](#api-index)

## AddEntityTag

Server

method in `mod.server.component.tagCompServer.TagComponentServer`

Attach a tag.

| Parameter | Type | Meaning |
| --- | --- | --- |
| tag | str | Tag string |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.AddEntityTag("guard")
```

[Back to index](#api-index)

## EntityHasTag

Server

method in `mod.server.component.tagCompServer.TagComponentServer`

Check tag membership.

| Parameter | Type | Meaning |
| --- | --- | --- |
| tag | str | Tag string |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.EntityHasTag("guard")
```

[Back to index](#api-index)

## GetEntityTags

Server

method in `mod.server.component.tagCompServer.TagComponentServer`

List the entity's tags.

No parameters.

**Returns**  `list[str]`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.GetEntityTags()
```

[Back to index](#api-index)

## RemoveEntityTag

Server

method in `mod.server.component.tagCompServer.TagComponentServer`

Remove a tag.

| Parameter | Type | Meaning |
| --- | --- | --- |
| tag | str | Tag string |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.RemoveEntityTag("guard")
```

[Back to index](#api-index)

## SetBlockControlAi

Server

method in `mod.server.component.controlAiCompServer.ControlAiCompServer`

Resume native AI with True or pause it with False.

| Parameter | Type | Meaning |
| --- | --- | --- |
| isBlock | bool | True resumes AI, False pauses it |
| freezeAnim | bool | Freeze animation while stopped (default `False`) |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateControlAi(entityId)
result = comp.SetBlockControlAi(False, False)
```

[Back to index](#api-index)

## GetBlockControlAi

Server

method in `mod.server.component.controlAiCompServer.ControlAiCompServer`

Check whether native AI is enabled.

No parameters.

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateControlAi(entityId)
result = comp.GetBlockControlAi()
```

[Back to index](#api-index)

## AddActorComponent

Server

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

Add or replace a component on this instance.

| Parameter | Type | Meaning |
| --- | --- | --- |
| componentName | str | Component identifier |
| componentValue | dict | Component fields and values |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.AddActorComponent("ha:attack", {"damage": 99})
```

[Back to index](#api-index)

## RemoveActorComponent

Server

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

Remove an instance component.

| Parameter | Type | Meaning |
| --- | --- | --- |
| componentName | str | Component identifier |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.RemoveActorComponent("ha:attack")
```

[Back to index](#api-index)

## GetComponents

Server

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

Read the effective components.

No parameters.

**Returns**  `dict | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.GetComponents()
```

[Back to index](#api-index)

## AddActorComponentGroup

Server

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

Apply a component group.

| Parameter | Type | Meaning |
| --- | --- | --- |
| groupName | str | Component group key |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.AddActorComponentGroup("fast")
```

[Back to index](#api-index)

## RemoveActorComponentGroup

Server

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

Remove a component group.

| Parameter | Type | Meaning |
| --- | --- | --- |
| groupName | str | Component group key |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.RemoveActorComponentGroup("fast")
```

[Back to index](#api-index)

## SetExtraData

Server

method in `mod.server.component.exDataCompServer.ExDataCompServer`

Store extra data under a key.

| Parameter | Type | Meaning |
| --- | --- | --- |
| key | str | Lookup key |
| value | object | Value to assign |
| autoSave | bool | Save changes immediately (default `True`) |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.SetExtraData("score", 25)
```

[Back to index](#api-index)

## GetExtraData

Server

method in `mod.server.component.exDataCompServer.ExDataCompServer`

Look up a stored value.

| Parameter | Type | Meaning |
| --- | --- | --- |
| key | str | Lookup key |

**Returns**  `object`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.GetExtraData("score")
```

[Back to index](#api-index)

## GetWholeExtraData

Server

method in `mod.server.component.exDataCompServer.ExDataCompServer`

Get all extra data.

No parameters.

**Returns**  `dict | None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.GetWholeExtraData()
```

[Back to index](#api-index)

## SaveExtraData

Server

method in `mod.server.component.exDataCompServer.ExDataCompServer`

Flush deferred changes.

No parameters.

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.SaveExtraData()
```

[Back to index](#api-index)

## CleanExtraData

Server

method in `mod.server.component.exDataCompServer.ExDataCompServer`

Clear the specified data.

| Parameter | Type | Meaning |
| --- | --- | --- |
| key | str | Lookup key |

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.CleanExtraData("score")
```

[Back to index](#api-index)

## GetConfigData

Client

method in `mod.client.component.configCompClient.ConfigCompClient`

Read local client settings.

| Parameter | Type | Meaning |
| --- | --- | --- |
| configName | str | Configuration key |
| isGlobal | bool | Use the global settings namespace (default `False`) |

**Returns**  `dict`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateConfigClient(levelId)
result = comp.GetConfigData("ha_demo")
```

[Back to index](#api-index)

## SetConfigData

Client

method in `mod.client.component.configCompClient.ConfigCompClient`

Save local client settings.

| Parameter | Type | Meaning |
| --- | --- | --- |
| configName | str | Configuration key |
| value | dict | Value to assign |
| isGlobal | bool | Use the global settings namespace (default `False`) |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateConfigClient(levelId)
result = comp.SetConfigData("ha_demo", {"showTips": True})
```

[Back to index](#api-index)

## GetEntityId

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Get the entity running this goal.

No parameters.

**Returns**  `int`

```python
import mod.server.extraServerApi as serverApi
result = self.GetEntityId()
```

[Back to index](#api-index)

## GetArgs

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Read this instance's arg_dict without scheduling or module fields.

No parameters.

**Returns**  `dict`

```python
import mod.server.extraServerApi as serverApi
result = self.GetArgs()
```

[Back to index](#api-index)

## CanUse

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Test whether the goal may start.

No parameters.

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
def CanUse(self):
    return True
```

[Back to index](#api-index)

## CanContinueToUse

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Decide whether the active goal should continue.

No parameters.

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
def CanContinueToUse(self):
    return True
```

[Back to index](#api-index)

## CanBeInterrupted

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Allow or refuse interruption by a higher-priority goal.

No parameters.

**Returns**  `bool`

```python
import mod.server.extraServerApi as serverApi
def CanBeInterrupted(self):
    return True
```

[Back to index](#api-index)

## Start

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Run once when this goal starts.

No parameters.

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
def Start(self):
    pass
```

[Back to index](#api-index)

## Tick

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Run at 30 ticks per game second while active.

No parameters.

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
def Tick(self):
    pass
```

[Back to index](#api-index)

## Stop

Server

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

Run once on stop, entity removal or level teardown.

No parameters.

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
def Stop(self):
    pass
```

[Back to index](#api-index)

## Register

Client

method in `mod.client.component.queryVariableCompClient.QueryVariableComponentClient`

Register a query.mod. variable on the level. The first default wins.

| Parameter | Type | Meaning |
| --- | --- | --- |
| variableName | str | Registered query.mod. name |
| defaultValue | float | Default on first registration |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateQueryVariable(levelId)
result = comp.Register("query.mod.attack", 0.0)
```

[Back to index](#api-index)

## Set

Client

method in `mod.client.component.queryVariableCompClient.QueryVariableComponentClient`

Set this entity's value. C# checks animation transitions immediately unless frozen.

| Parameter | Type | Meaning |
| --- | --- | --- |
| variableName | str | Registered query.mod. name |
| value | float | Value to assign |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateQueryVariable(entityId)
result = comp.Set("query.mod.attack", 25)
```

[Back to index](#api-index)

## Get

Client

method in `mod.client.component.queryVariableCompClient.QueryVariableComponentClient`

Read the entity override or registered default.

| Parameter | Type | Meaning |
| --- | --- | --- |
| variableName | str | Registered query.mod. name |

**Returns**  `float | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateQueryVariable(entityId)
result = comp.Get("query.mod.attack")
```

[Back to index](#api-index)

## GetMousePosition

Client

method in `mod.client.component.inputCompClient.InputComponentClient`

Read the pointer in logical canvas coordinates.

No parameters.

**Returns**  `tuple[float, float]`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateInput(levelId)
result = comp.GetMousePosition()
```

[Back to index](#api-index)

## GetKeyDown

Client

method in `mod.client.component.inputCompClient.InputComponentClient`

Read the action pressed during this frame.

No parameters.

**Returns**  `int`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateInput(levelId)
result = comp.GetKeyDown()
```

[Back to index](#api-index)

## GetDeltaTime

Client

method in `mod.client.component.inputCompClient.InputComponentClient`

Get the render interval in seconds.

No parameters.

**Returns**  `float`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateInput(levelId)
result = comp.GetDeltaTime()
```

[Back to index](#api-index)

## DrawImage

Client

method in `mod.client.component.uiCompClient.UIComponentClient`

Draw an image for this frame.

| Parameter | Type | Meaning |
| --- | --- | --- |
| path | str&#124;Path | Relative path |
| x | float | Horizontal position |
| y | float | Vertical position |
| width | float | Width in canvas units |
| height | float | Height in canvas units |
| angle | float | Rotation angle (default `0`) |
| color | int | Color components (default `4294967295`) |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
comp.DrawImage(texturePath, 214, 128, 80, 80)
```

[Back to index](#api-index)

## DrawEntity

Client

method in `mod.client.component.uiCompClient.UIComponentClient`

Draw the current sprite frame chosen by C#.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | int | Entity instance ID in this battle |
| x | float | Horizontal position |
| y | float | Vertical position |
| width | float | Width in canvas units |
| height | float | Height in canvas units |
| angle | float | Rotation angle (default `0`) |
| color | int | Color components (default `4294967295`) |
| previewTime | float | Preview time in seconds (default `0`) |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
result = comp.DrawEntity(entityId, 214, 128, 80, 80)
```

[Back to index](#api-index)

## DrawRect

Client

method in `mod.client.component.uiCompClient.UIComponentClient`

Draw a filled rectangle for this frame.

| Parameter | Type | Meaning |
| --- | --- | --- |
| x | float | Horizontal position |
| y | float | Vertical position |
| width | float | Width in canvas units |
| height | float | Height in canvas units |
| color | int | Color components |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
comp.DrawRect(214, 128, 80, 80, 0xffffffff)
```

[Back to index](#api-index)

## DrawText

Client

method in `mod.client.component.uiCompClient.UIComponentClient`

Draw centered text for this frame.

| Parameter | Type | Meaning |
| --- | --- | --- |
| value | str&#124;int&#124;float | Value to assign |
| x | float | Horizontal position |
| y | float | Vertical position |
| size | int | Dimensions (default `21`) |
| color | int | Color components (default `4294364671`) |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
comp.DrawText("Test text", 214, 128)
```

[Back to index](#api-index)

## PlaySound

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Play a sound once.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| volume | float | Playback volume (default `0.4`) |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
comp.PlaySound("fire")
```

[Back to index](#api-index)

## PlayMusic

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Switch to a looping music track.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
comp.PlayMusic("Music_Day")
```

[Back to index](#api-index)

## DisableOriginMusic

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Disable or enable original background music.

| Parameter | Type | Meaning |
| --- | --- | --- |
| disable | bool | Disable original playback |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.DisableOriginMusic(True)
```

[Back to index](#api-index)

## PlayCustomMusic

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Play positional audio.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| pos | tuple[float, float] | Two-dimensional position |
| volume | float | Playback volume |
| pitch | float | Playback pitch |
| loop | bool | Repeat playback |
| entityId | int&#124;str&#124;None | Entity instance ID in this battle (default `None`) |

**Returns**  `str`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.PlayCustomMusic("fire", (214, 128), 0.5, 1, False)
```

[Back to index](#api-index)

## PlayCustomUIMusic

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Play a UI sound without distance attenuation.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| volume | float | Playback volume |
| pitch | float | Playback pitch |
| loop | bool | Repeat playback |

**Returns**  `str`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.PlayCustomUIMusic("fire", 0.5, 1, False)
```

[Back to index](#api-index)

## PlayGlobalCustomMusic

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Change the global background track.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| volume | float | Playback volume |
| loop | bool | Repeat playback |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.PlayGlobalCustomMusic("Music_Day", 0.5, False)
```

[Back to index](#api-index)

## SetCustomMusicLoop

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Set looping by resource name.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| loop | bool | Repeat playback |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.SetCustomMusicLoop("Music_Day", False)
```

[Back to index](#api-index)

## SetCustomMusicLoopById

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Set looping for a playback ID.

| Parameter | Type | Meaning |
| --- | --- | --- |
| musicId | str | Playback instance ID |
| loop | bool | Repeat playback |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
musicId = comp.PlayCustomUIMusic("fire", 0.5, 1, False)
result = comp.SetCustomMusicLoopById(musicId, False)
```

[Back to index](#api-index)

## StopCustomMusic

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Stop playback by resource name.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str&#124;None | Name or resource key (default `None`) |
| fadeOutTime | float | Fade duration (default `0`) |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.StopCustomMusic("Music_Day", 0.3)
```

[Back to index](#api-index)

## StopCustomMusicById

Client

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

Stop a specific playback instance.

| Parameter | Type | Meaning |
| --- | --- | --- |
| musicId | str | Playback instance ID |
| fadeOutTime | float | Fade duration (default `0`) |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
musicId = comp.PlayCustomUIMusic("fire", 0.5, 1, False)
result = comp.StopCustomMusicById(musicId)
```

[Back to index](#api-index)

## Log

Server and client

method in `mod.server.component.logCompServer.LogComponentServer`

method in `mod.client.component.logCompClient.LogComponentClient`

Log to the Unity Console and player log.

| Parameter | Type | Meaning |
| --- | --- | --- |
| message | str | Message to log |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateLog(levelId)
comp.Log("Test")
```

[Back to index](#api-index)

## LogWarning

Server and client

method in `mod.server.component.logCompServer.LogComponentServer`

method in `mod.client.component.logCompClient.LogComponentClient`

Log a warning.

| Parameter | Type | Meaning |
| --- | --- | --- |
| message | str | Message to log |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateLog(levelId)
comp.LogWarning("Test")
```

[Back to index](#api-index)

## LogError

Server and client

method in `mod.server.component.logCompServer.LogComponentServer`

method in `mod.client.component.logCompClient.LogComponentClient`

Log an error without pausing combat.

| Parameter | Type | Meaning |
| --- | --- | --- |
| message | str | Message to log |

**Returns**  `None`

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateLog(levelId)
comp.LogError("Test")
```

[Back to index](#api-index)

## CreateTextBoardInWorld

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Create a world-space text board.

| Parameter | Type | Meaning |
| --- | --- | --- |
| text | str | Display text |
| textColor | tuple[float, float, float, float] | Text color |
| boardColor | tuple&#124;None | Board color (default `None`) |
| faceCamera | bool | Keep facing the camera (default `True`) |

**Returns**  `int | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
result = comp.CreateTextBoardInWorld("Updated text", (1, 1, 0, 1), None, True)
```

[Back to index](#api-index)

## RemoveTextBoard

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Remove a text board.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.RemoveTextBoard(boardId)
```

[Back to index](#api-index)

## SetBoardBackgroundColor

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Set the background color.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| backgroundColor | tuple[float, float, float, float] | Background color |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardBackgroundColor(boardId, (0, 0, 0, 0.7))
```

[Back to index](#api-index)

## SetBoardBindEntity

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Bind the board to an entity or local pointer.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| bindEntityId | int&#124;str&#124;None | Entity to follow |
| offset | tuple[float, float] | Relative displacement (default `(0, 0)`) |
| rot | float | Rotation (default `0`) |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardBindEntity(boardId, entityId)
```

[Back to index](#api-index)

## SetBoardDepthTest

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Configure depth testing.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| depthTest | bool | Use depth testing |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardDepthTest(boardId, False)
```

[Back to index](#api-index)

## SetBoardFaceCamera

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Keep text facing the camera.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| faceCamera | bool | Keep facing the camera (default `True`) |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardFaceCamera(boardId)
```

[Back to index](#api-index)

## SetBoardPos

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Set the board position.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| pos | tuple[float, float] | Two-dimensional position |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardPos(boardId, (214, 128))
```

[Back to index](#api-index)

## SetBoardRot

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Set board rotation.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| rot | float | Rotation |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardRot(boardId, 30)
```

[Back to index](#api-index)

## SetBoardScale

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Change board scale.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| scale | tuple[float, float] | Scale factor |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardScale(boardId, (2, 2))
```

[Back to index](#api-index)

## SetBoardTextColor

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Change text color.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| textColor | tuple[float, float, float, float] | Text color |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardTextColor(boardId, (1, 1, 0, 1))
```

[Back to index](#api-index)

## SetText Text board

Client

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

Replace board text.

| Parameter | Type | Meaning |
| --- | --- | --- |
| boardId | int | Text board handle |
| text | str | Display text |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("Initial text", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetText(boardId, "Updated text")
```

[Back to index](#api-index)

## AddBoxShape

Client

method in `mod.client.component.drawingCompClient.DrawingCompClient`

Draw a box.

| Parameter | Type | Meaning |
| --- | --- | --- |
| pos | tuple[float, float] | Two-dimensional position |
| scale | tuple[float, float] | Scale factor (default `(1, 1)`) |
| color | tuple[float, float, float] | Color components (default `(1, 1, 1)`) |

**Returns**  `DrawingShapeCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddBoxShape((214, 128), (1, 0.8, 0.2))
```

[Back to index](#api-index)

## AddLineShape

Client

method in `mod.client.component.drawingCompClient.DrawingCompClient`

Draw a line.

| Parameter | Type | Meaning |
| --- | --- | --- |
| startPos | tuple[float, float] | Start point |
| endPos | tuple[float, float] | End point |
| color | tuple[float, float, float] | Color components (default `(1, 1, 1)`) |

**Returns**  `DrawingShapeCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddLineShape((180, 110), (350, 240), (1, 0.8, 0.2))
```

[Back to index](#api-index)

## AddArrowShape

Client

method in `mod.client.component.drawingCompClient.DrawingCompClient`

Draw an arrow.

| Parameter | Type | Meaning |
| --- | --- | --- |
| startPos | tuple[float, float] | Start point |
| endPos | tuple[float, float] | End point |
| color | tuple[float, float, float] | Color components (default `(1, 1, 1)`) |
| headSegmentsNum | int | Arrowhead segment count (default `20`) |
| arrowHeadLength | float | Arrowhead length (default `1`) |
| radius | float | Radius (default `0.5`) |

**Returns**  `DrawingShapeCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddArrowShape((180, 110), (350, 240), (1, 0.8, 0.2))
```

[Back to index](#api-index)

## AddCircleShape

Client

method in `mod.client.component.drawingCompClient.DrawingCompClient`

Draw a circle.

| Parameter | Type | Meaning |
| --- | --- | --- |
| pos | tuple[float, float] | Two-dimensional position |
| radius | float | Radius |
| color | tuple[float, float, float] | Color components (default `(1, 1, 1)`) |
| segmentsNum | int | Number of segments (default `20`) |

**Returns**  `DrawingShapeCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddCircleShape((214, 128), 100, (1, 0.8, 0.2))
```

[Back to index](#api-index)

## AddSphereShape

Client

method in `mod.client.component.drawingCompClient.DrawingCompClient`

Draw a sphere on the 2D canvas.

| Parameter | Type | Meaning |
| --- | --- | --- |
| pos | tuple[float, float] | Two-dimensional position |
| radius | float | Radius |
| color | tuple[float, float, float] | Color components (default `(1, 1, 1)`) |
| segmentsNum | int | Number of segments (default `20`) |

**Returns**  `DrawingShapeCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddSphereShape((214, 128), 100, (1, 0.8, 0.2))
```

[Back to index](#api-index)

## AddTextShape

Client

method in `mod.client.component.drawingCompClient.DrawingCompClient`

Draw a text shape.

| Parameter | Type | Meaning |
| --- | --- | --- |
| pos | tuple[float, float] | Two-dimensional position |
| text | str | Display text |
| color | tuple[float, float, float] | Color components (default `(1, 1, 1)`) |

**Returns**  `DrawingShapeCompClient | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddTextShape((214, 128), "Updated text", (1, 0.8, 0.2))
```

[Back to index](#api-index)

## RemoveAll

Client

method in `mod.client.component.drawingCompClient.DrawingCompClient`

Remove all drawings.

No parameters.

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.RemoveAll()
```

[Back to index](#api-index)

## GetBoxScale

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Get box dimensions.

No parameters.

**Returns**  `tuple[float, float] | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddBoxShape((214, 128), (80, 80))
result = shape.GetBoxScale()
```

[Back to index](#api-index)

## SetBoxScale

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Set box dimensions.

| Parameter | Type | Meaning |
| --- | --- | --- |
| scale | tuple[float, float] | Scale factor |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddBoxShape((214, 128), (80, 80))
result = shape.SetBoxScale((2, 2))
```

[Back to index](#api-index)

## GetColor

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read the shape color.

No parameters.

**Returns**  `tuple[float, float, float] | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetColor()
```

[Back to index](#api-index)

## SetColor

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Set the shape color.

| Parameter | Type | Meaning |
| --- | --- | --- |
| color | tuple[float, float, float] | Color components |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetColor((1, 0.8, 0.2))
```

[Back to index](#api-index)

## GetEndPos

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read the end point.

No parameters.

**Returns**  `tuple[float, float] | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetEndPos()
```

[Back to index](#api-index)

## SetEndPos

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Set the end point.

| Parameter | Type | Meaning |
| --- | --- | --- |
| endPos | tuple[float, float] | End point |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetEndPos((350, 240))
```

[Back to index](#api-index)

## GetLength

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read the length.

No parameters.

**Returns**  `float | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetLength()
```

[Back to index](#api-index)

## SetLength

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Set the length.

| Parameter | Type | Meaning |
| --- | --- | --- |
| length | float | Length |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetLength(16)
```

[Back to index](#api-index)

## GetPos Shape

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read the position or origin.

No parameters.

**Returns**  `tuple[float, float] | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetPos()
```

[Back to index](#api-index)

## SetPos Shape

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Move the position or origin.

| Parameter | Type | Meaning |
| --- | --- | --- |
| pos | tuple[float, float] | Two-dimensional position |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetPos((214, 128))
```

[Back to index](#api-index)

## GetPriority

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read drawing priority.

No parameters.

**Returns**  `int | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetPriority()
```

[Back to index](#api-index)

## SetPriority

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Set drawing priority. Higher values draw in front.

| Parameter | Type | Meaning |
| --- | --- | --- |
| priority | int | Higher values take precedence |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetPriority(1)
```

[Back to index](#api-index)

## GetRadius

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read the radius.

No parameters.

**Returns**  `float | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetRadius()
```

[Back to index](#api-index)

## SetRadius

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Set the radius.

| Parameter | Type | Meaning |
| --- | --- | --- |
| radius | float | Radius |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetRadius(100)
```

[Back to index](#api-index)

## GetSegments

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read the segment count.

No parameters.

**Returns**  `int | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetSegments()
```

[Back to index](#api-index)

## SetSegments

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Set the segment count.

| Parameter | Type | Meaning |
| --- | --- | --- |
| segments | int | Number of segments |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetSegments(20)
```

[Back to index](#api-index)

## GetText

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read the text.

No parameters.

**Returns**  `str | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddTextShape((214, 128), "Test")
result = shape.GetText()
```

[Back to index](#api-index)

## SetText Shape

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Replace the text.

| Parameter | Type | Meaning |
| --- | --- | --- |
| text | str | Display text |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddTextShape((214, 128), "Test")
result = shape.SetText("Updated text")
```

[Back to index](#api-index)

## GetType

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Identify the shape type.

No parameters.

**Returns**  `int | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetType()
```

[Back to index](#api-index)

## GetVisible

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Read visibility.

No parameters.

**Returns**  `bool | None`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetVisible()
```

[Back to index](#api-index)

## SetVisible Shape

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Show or hide a shape.

| Parameter | Type | Meaning |
| --- | --- | --- |
| visible | bool | Whether the element is visible |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetVisible(True)
```

[Back to index](#api-index)

## Remove

Client

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

Remove this drawing.

No parameters.

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.Remove()
```

[Back to index](#api-index)

## instance

Client

method in `mod.client.ui.NativeScreenManager.NativeScreenManager`

Get the screen manager for this run.

No parameters.

**Returns**  `NativeScreenManager`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetNativeScreenManagerCls().instance()
```

[Back to index](#api-index)

## RegisterScreenProxy

Client

method in `mod.client.ui.NativeScreenManager.NativeScreenManager`

Register a proxy for the next creation of the screen.

| Parameter | Type | Meaning |
| --- | --- | --- |
| screenName | str | Screen name |
| proxyClassName | str | Dotted proxy class path |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetNativeScreenManagerCls().instance().RegisterScreenProxy("ha.main", "scripts.proxy.MainProxy")
```

[Back to index](#api-index)

## UnRegisterScreenProxy

Client

method in `mod.client.ui.NativeScreenManager.NativeScreenManager`

Unregister a proxy for subsequent creations.

| Parameter | Type | Meaning |
| --- | --- | --- |
| screenName | str | Screen name |
| proxyClassName | str | Dotted proxy class path |

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
clientApi.GetNativeScreenManagerCls().instance().UnRegisterScreenProxy("ha.main", "scripts.proxy.MainProxy")
```

[Back to index](#api-index)

## GetScreenNode

Client

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

Get the native screen node.

No parameters.

**Returns**  `ScreenNode`

```python
import mod.client.extraClientApi as clientApi
result = self.GetScreenNode()
```

[Back to index](#api-index)

## OnCreate

Client

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

Handle screen creation.

No parameters.

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
def OnCreate(self):
    pass
```

[Back to index](#api-index)

## OnTick

Client

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

Run before each screen render, including while paused.

No parameters.

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
def OnTick(self):
    pass
```

[Back to index](#api-index)

## OnDestroy

Client

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

Release resources before screen destruction.

No parameters.

**Returns**  `None`

```python
import mod.client.extraClientApi as clientApi
def OnDestroy(self):
    pass
```

[Back to index](#api-index)

## GetBaseUIControl

Client

method in `mod.client.ui.screenNode.ScreenNode`

Find a native control by path.

| Parameter | Type | Meaning |
| --- | --- | --- |
| path | str | Relative path |

**Returns**  `BaseUIControl | None`

```python
import mod.client.extraClientApi as clientApi
result = self.GetScreenNode().GetBaseUIControl("/sun")
```

[Back to index](#api-index)

## SetVisible UI control

Client

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

Show or hide a control and toggle hit testing.

| Parameter | Type | Meaning |
| --- | --- | --- |
| visible | bool | Whether the element is visible |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetVisible(True)
```

[Back to index](#api-index)

## SetPosition

Client

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

Move the center and hit area.

| Parameter | Type | Meaning |
| --- | --- | --- |
| position | tuple[float, float] | Canvas position |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetPosition((214, 128))
```

[Back to index](#api-index)

## SetSize

Client

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

Change control dimensions.

| Parameter | Type | Meaning |
| --- | --- | --- |
| size | tuple[float, float] | Dimensions |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetSize((160, 48))
```

[Back to index](#api-index)

## SetText UI control

Client

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

Override a label or button caption.

| Parameter | Type | Meaning |
| --- | --- | --- |
| text | str&#124;None | Display text |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetText("Updated text")
```

[Back to index](#api-index)

## SetSprite

Client

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

Replace an image or button texture.

| Parameter | Type | Meaning |
| --- | --- | --- |
| texture | str | Texture resource |

**Returns**  `bool`

```python
import mod.client.extraClientApi as clientApi
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetSprite("button_normal")
```

[Back to index](#api-index)

## Open

Server and client

method in `sqlite3`

Open a sqlite-net connection for the current pack and side. Each side opens its own connection to `ModData/<namespace>.db3`.

No parameters.

**Returns**  `SQLiteConnection`

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db, db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    db.Execute("INSERT OR REPLACE INTO settings VALUES (?, ?)", "volume", 80)
    print(db.ExecuteScalar("SELECT value FROM settings WHERE name=?", "volume"))
```

[Back to index](#api-index)

## Execute

Server and client

method in `sqlite3.SQLiteConnection`

Execute one write statement and return the change count. Writes outside transactions commit automatically.

| Parameter | Type | Meaning |
| --- | --- | --- |
| sql | str | Single SQL statement with positional question-mark placeholders |
| *args | int, float, str, bytes, bool or None | Positional arguments in order |

**Returns**  `int`

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    db.Execute("INSERT OR REPLACE INTO settings VALUES (?, ?)", "volume", 60)
```

[Back to index](#api-index)

## Query

Server and client

method in `sqlite3.SQLiteConnection`

Return rows as dictionaries keyed by column name. Alias duplicate names.

| Parameter | Type | Meaning |
| --- | --- | --- |
| sql | str | Single SQL statement with positional question-mark placeholders |
| *args | int, float, str, bytes, bool or None | Positional arguments in order |

**Returns**  `list[dict]`

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    rows = db.Query("SELECT name, value FROM settings WHERE value > ?", 30)
```

[Back to index](#api-index)

## ExecuteScalar

Server and client

method in `sqlite3.SQLiteConnection`

Return the first column of the first row, or None for NULL or an empty result.

| Parameter | Type | Meaning |
| --- | --- | --- |
| sql | str | Single SQL statement with positional question-mark placeholders |
| *args | int, float, str, bytes, bool or None | Positional arguments in order |

**Returns**  `object or None`

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    value = db.ExecuteScalar("SELECT value FROM settings WHERE name=?", "volume")
```

[Back to index](#api-index)

## BeginTransaction

Server and client

method in `sqlite3.SQLiteConnection`

Start a transaction. A with block commits normally and rolls back on exceptions. Close the connection separately.

No parameters.

**Returns**  `None`

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    db.BeginTransaction()
    try:
        db.Execute("INSERT OR REPLACE INTO settings VALUES (?, ?)", "volume", 50)
        db.Commit()
    except ValueError:
        db.Rollback()
        raise
```

[Back to index](#api-index)

## Commit

Server and client

method in `sqlite3.SQLiteConnection`

Commit pending writes.

No parameters.

**Returns**  `None`

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    db.BeginTransaction()
    try:
        db.Execute("INSERT OR REPLACE INTO settings VALUES (?, ?)", "volume", 50)
        db.Commit()
    except ValueError:
        db.Rollback()
        raise
```

[Back to index](#api-index)

## Rollback

Server and client

method in `sqlite3.SQLiteConnection`

Roll back uncommitted changes.

No parameters.

**Returns**  `None`

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    db.BeginTransaction()
    try:
        db.Execute("INSERT OR REPLACE INTO settings VALUES (?, ?)", "volume", 50)
        db.Commit()
    except ValueError:
        db.Rollback()
        raise
```

[Back to index](#api-index)

## Close

Server and client

method in `sqlite3.SQLiteConnection`

Close the connection and discard pending writes. Repeated calls are safe.

No parameters.

**Returns**  `None`

```python
import sqlite3
db = sqlite3.Open()
try:
    print(db.ExecuteScalar("SELECT 1"))
finally:
    db.Close()
```

[Back to index](#api-index)
