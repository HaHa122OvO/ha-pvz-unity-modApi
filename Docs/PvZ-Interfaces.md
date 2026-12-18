# 接口索引

**简体中文** · [English](PvZ-Interfaces.en.md)

[开发指南](./PvZ-ModAPI.md) · [接口调用原理](./PvZ-ModAPI.md#接口调用原理) · [事件索引](./PvZ-Events.md) · [二维坐标及运行限制](./PvZ-ModAPI.md#二维坐标及运行限制)

按功能和调用端查找接口。每个条目列出 Python 模块路径、参数、返回值和示例。两端共用的接口以服务端为例，`entityId` 取自当前对局，`self` 表示当前系统、界面代理或行为实例。

| 分类 | 调用端 | 接口 |
| :--- | :--- | :--- |
| 玩家与碰撞 | 服务端和客户端 | [`GetPlayerList`](#getplayerlist) · [`CreatePlayer`](#createplayer) · [`OpenPlayerHitMobDetection`](#openplayerhitmobdetection) · [`ClosePlayerHitMobDetection`](#closeplayerhitmobdetection) |
| 状态效果 | 服务端和客户端 | [`CreateEffect`](#createeffect) · [`GetAllEffects`](#getalleffects) · [`HasEffect`](#haseffect) |
| 状态效果 | 服务端 | [`GetLoadEffects`](#getloadeffects) · [`AddEffectToEntity`](#addeffecttoentity) · [`RemoveEffectFromEntity`](#removeeffectfromentity) |
| 数据库 | 服务端、客户端 | [`Open`](#open) · [`Execute`](#execute) · [`Query`](#query) · [`ExecuteScalar`](#executescalar) · [`BeginTransaction`](#begintransaction) · [`Commit`](#commit) · [`Rollback`](#rollback) · [`Close`](#close) |
| 全局入口 | 服务端、客户端 | [`GetLevelId`](#getlevelid) · [`GetEngineCompFactory`](#getenginecompfactory) · [`GetEngineEnum`](#getengineenum) · [`GetEngineNamespace`](#getenginenamespace) · [`GetEngineSystemName`](#getenginesystemname) · [`GetModList`](#getmodlist) |
| 模组注册 | 服务端、客户端 | [`Binding`](#binding) · [`InitServer`](#initserver) · [`DestroyServer`](#destroyserver) · [`InitClient`](#initclient) · [`DestroyClient`](#destroyclient) |
| 服务端模块 | 服务端 | [`GetServerSystemCls`](#getserversystemcls) · [`RegisterSystem`](#registersystem-服务端) · [`GetSystem`](#getsystem-服务端) · [`GetModConfigJson`](#getmodconfigjson-服务端) · [`GetCustomGoalCls`](#getcustomgoalcls) · [`AddEntityTickEventWhiteList`](#addentitytickeventwhitelist) · [`GetPvZVersion`](#getpvzversion-服务端) · [`GetPlatform`](#getplatform-服务端) · [`GetEngineActor`](#getengineactor-服务端) · [`GetServerTickTime`](#getserverticktime) |
| 客户端模块 | 客户端 | [`GetLocalPlayerId`](#getlocalplayerid) · [`GetClientSystemCls`](#getclientsystemcls) · [`RegisterSystem`](#registersystem-客户端) · [`GetSystem`](#getsystem-客户端) · [`GetModConfigJson`](#getmodconfigjson-客户端) · [`GetNativeScreenManagerCls`](#getnativescreenmanagercls) · [`GetUIScreenProxyCls`](#getuiscreenproxycls) · [`GetPvZVersion`](#getpvzversion-客户端) · [`GetPlatform`](#getplatform-客户端) · [`GetEngineActor`](#getengineactor-客户端) · [`GetEngineVersion`](#getengineversion) · [`GetIP`](#getip) |
| 服务端组件工厂 | 服务端 | [`CreateLog`](#createlog-服务端) · [`CreateGame`](#creategame-服务端) · [`CreatePos`](#createpos-服务端) · [`CreateEngineType`](#createenginetype-服务端) · [`CreateEntityEvent`](#createentityevent) · [`CreateControlAi`](#createcontrolai) · [`CreateTag`](#createtag) · [`CreateExtraData`](#createextradata) · [`CreatePlant`](#createplant) · [`CreateHurt`](#createhurt) · [`CreateAttr`](#createattr) · [`CreateProjectile`](#createprojectile) · [`CreateComponent`](#createcomponent) |
| 客户端组件工厂 | 客户端 | [`CreateQueryVariable`](#createqueryvariable) · [`CreatePos`](#createpos-客户端) · [`CreateEngineType`](#createenginetype-客户端) · [`CreateConfigClient`](#createconfigclient) · [`CreateTextBoard`](#createtextboard) · [`CreateDrawing`](#createdrawing) · [`CreateUI`](#createui) · [`CreateCustomAudio`](#createcustomaudio) · [`CreateLog`](#createlog-客户端) · [`CreateInput`](#createinput) · [`CreateGame`](#creategame-客户端) |
| 两端系统 | 服务端、客户端 | [`ListenForEvent`](#listenforevent) · [`UnListenForEvent`](#unlistenforevent) · [`UnListenAllEvents`](#unlistenallevents) · [`CreateEventData`](#createeventdata) · [`BroadcastEvent`](#broadcastevent) · [`Update`](#update) · [`Destroy`](#destroy) |
| 服务端系统 | 服务端 | [`NotifyToClient`](#notifytoclient) · [`BroadcastToAllClient`](#broadcasttoallclient) |
| 客户端系统 | 客户端 | [`CreateClientEntityByTypeStr`](#createcliententitybytypestr) · [`DestroyClientEntity`](#destroycliententity) · [`NotifyToServer`](#notifytoserver) |
| 关卡与战斗 | 服务端 | [`SetHurtCD`](#sethurtcd) · [`GetSun`](#getsun) · [`SetSun`](#setsun) · [`DropSun`](#dropsun) · [`GetTick`](#gettick) · [`GetDay`](#getday) · [`GetBattleResult`](#getbattleresult) · [`GetCardList`](#getcardlist) · [`GetEntityConfig`](#getentityconfig) · [`Notify`](#notify) · [`AddSun`](#addsun) · [`IsEntityAlive`](#isentityalive) · [`DestroyEntity`](#destroyentity) · [`KillEntity`](#killentity) · [`GetPythonBehaviors`](#getpythonbehaviors) |
| 客户端资源 | 客户端 | [`GetClientEntityConfig`](#getcliententityconfig) |
| 语言表 | 服务端、客户端 | [`GetChinese`](#getchinese) |
| 区域和定时器 | 服务端、客户端 | [`AddTimer`](#addtimer) · [`AddRepeatedTimer`](#addrepeatedtimer) · [`CancelTimer`](#canceltimer) · [`GetEntitiesAround`](#getentitiesaround) · [`GetEntitiesAroundByType`](#getentitiesaroundbytype) · [`GetEntitiesInSquareArea`](#getentitiesinsquarearea) |
| 攻击力 | 服务端 | [`GetEntityDamage`](#getentitydamage) |
| 客户端环境 | 客户端 | [`GetEntitiesAroundForClientEntity`](#getentitiesaroundforcliententity) · [`GetFps`](#getfps) · [`GetClipboardContent`](#getclipboardcontent) · [`SetClipboardContent`](#setclipboardcontent) |
| 植物解锁 | 服务端 | [`UnlockPlant`](#unlockplant) · [`IsPlantUnlocked`](#isplantunlocked) · [`GetUnlockedPlants`](#getunlockedplants) |
| 实体属性与伤害 | 服务端 | [`Fire`](#fire) · [`GetAttrValue`](#getattrvalue) · [`GetAttrMaxValue`](#getattrmaxvalue) · [`ImmuneDamage`](#immunedamage) · [`Hurt`](#hurt) · [`SetAttrMaxValue`](#setattrmaxvalue) · [`SetAttrValue`](#setattrvalue) |
| 位置读取 | 服务端、客户端 | [`GetPos`](#getpos-实体位置) · [`GetRow`](#getrow) |
| 位置修改 | 服务端 | [`SetPos`](#setpos-实体位置) |
| 类型 | 服务端、客户端 | [`GetEngineTypeStr`](#getenginetypestr) |
| 标签 | 服务端 | [`AddEntityTag`](#addentitytag) · [`EntityHasTag`](#entityhastag) · [`GetEntityTags`](#getentitytags) · [`RemoveEntityTag`](#removeentitytag) |
| 行为控制 | 服务端 | [`SetBlockControlAi`](#setblockcontrolai) · [`GetBlockControlAi`](#getblockcontrolai) |
| 实体组件 | 服务端 | [`AddActorComponent`](#addactorcomponent) · [`RemoveActorComponent`](#removeactorcomponent) · [`GetComponents`](#getcomponents) · [`AddActorComponentGroup`](#addactorcomponentgroup) · [`RemoveActorComponentGroup`](#removeactorcomponentgroup) |
| 附加数据 | 服务端 | [`SetExtraData`](#setextradata) · [`GetExtraData`](#getextradata) · [`GetWholeExtraData`](#getwholeextradata) · [`SaveExtraData`](#saveextradata) · [`CleanExtraData`](#cleanextradata) |
| 客户端配置 | 客户端 | [`GetConfigData`](#getconfigdata) · [`SetConfigData`](#setconfigdata) |
| 自定义行为 | 服务端 | [`GetEntityId`](#getentityid) · [`GetArgs`](#getargs) · [`CanUse`](#canuse) · [`CanContinueToUse`](#cancontinuetouse) · [`CanBeInterrupted`](#canbeinterrupted) · [`Start`](#start) · [`Tick`](#tick) · [`Stop`](#stop) |
| 渲染变量 | 客户端 | [`Register`](#register) · [`Set`](#set) · [`Get`](#get) |
| 输入 | 客户端 | [`GetMousePosition`](#getmouseposition) · [`GetKeyDown`](#getkeydown) · [`GetDeltaTime`](#getdeltatime) |
| 画布 | 客户端 | [`DrawImage`](#drawimage) · [`DrawEntity`](#drawentity) · [`DrawRect`](#drawrect) · [`DrawText`](#drawtext) |
| 声音 | 客户端 | [`PlaySound`](#playsound) · [`PlayMusic`](#playmusic) · [`DisableOriginMusic`](#disableoriginmusic) · [`PlayCustomMusic`](#playcustommusic) · [`PlayCustomUIMusic`](#playcustomuimusic) · [`PlayGlobalCustomMusic`](#playglobalcustommusic) · [`SetCustomMusicLoop`](#setcustommusicloop) · [`SetCustomMusicLoopById`](#setcustommusicloopbyid) · [`StopCustomMusic`](#stopcustommusic) · [`StopCustomMusicById`](#stopcustommusicbyid) |
| 日志 | 服务端、客户端 | [`Log`](#log) · [`LogWarning`](#logwarning) · [`LogError`](#logerror) |
| 文字面板 | 客户端 | [`CreateTextBoardInWorld`](#createtextboardinworld) · [`RemoveTextBoard`](#removetextboard) · [`SetBoardBackgroundColor`](#setboardbackgroundcolor) · [`SetBoardBindEntity`](#setboardbindentity) · [`SetBoardDepthTest`](#setboarddepthtest) · [`SetBoardFaceCamera`](#setboardfacecamera) · [`SetBoardPos`](#setboardpos) · [`SetBoardRot`](#setboardrot) · [`SetBoardScale`](#setboardscale) · [`SetBoardTextColor`](#setboardtextcolor) · [`SetText`](#settext-文字面板) |
| 绘图 | 客户端 | [`AddBoxShape`](#addboxshape) · [`AddLineShape`](#addlineshape) · [`AddArrowShape`](#addarrowshape) · [`AddCircleShape`](#addcircleshape) · [`AddSphereShape`](#addsphereshape) · [`AddTextShape`](#addtextshape) · [`RemoveAll`](#removeall) |
| 形状 | 客户端 | [`GetBoxScale`](#getboxscale) · [`SetBoxScale`](#setboxscale) · [`GetColor`](#getcolor) · [`SetColor`](#setcolor) · [`GetEndPos`](#getendpos) · [`SetEndPos`](#setendpos) · [`GetLength`](#getlength) · [`SetLength`](#setlength) · [`GetPos`](#getpos-绘图对象) · [`SetPos`](#setpos-绘图对象) · [`GetPriority`](#getpriority) · [`SetPriority`](#setpriority) · [`GetRadius`](#getradius) · [`SetRadius`](#setradius) · [`GetSegments`](#getsegments) · [`SetSegments`](#setsegments) · [`GetText`](#gettext) · [`SetText`](#settext-绘图对象) · [`GetType`](#gettype) · [`GetVisible`](#getvisible) · [`SetVisible`](#setvisible-绘图对象) · [`Remove`](#remove) |
| 原生界面管理 | 客户端 | [`instance`](#instance) · [`RegisterScreenProxy`](#registerscreenproxy) · [`UnRegisterScreenProxy`](#unregisterscreenproxy) |
| 界面代理 | 客户端 | [`GetScreenNode`](#getscreennode) · [`OnCreate`](#oncreate) · [`OnTick`](#ontick) · [`OnDestroy`](#ondestroy) |
| 界面节点 | 客户端 | [`GetBaseUIControl`](#getbaseuicontrol) |
| 控件 | 客户端 | [`SetVisible`](#setvisible-界面控件) · [`SetPosition`](#setposition) · [`SetSize`](#setsize) · [`SetText`](#settext-界面控件) · [`SetSprite`](#setsprite) |

## GetPlayerList

服务端和客户端

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- 描述

  查询本端已加入的玩家

- 参数

  无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 玩家 ID 列表，当前单机玩家为 local:1 |

- 示例

```python
import mod.server.extraServerApi as serverApi

players = serverApi.GetPlayerList()
```

## CreatePlayer

服务端和客户端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  创建玩家或生物的碰撞组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| playerId | str or int | 玩家或生物 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| PlayerCompServer / PlayerCompClient | 本端组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlayer(playerId)
```

## OpenPlayerHitMobDetection

服务端和客户端

method in `mod.server.component.playerCompServer.PlayerCompServer`

method in `mod.client.component.playerCompClient.PlayerCompClient`

- 描述

  开启本端的 OnMobHitMob 检测，玩家用指针位置，植物和敌人用二维碰撞盒

- 参数

  无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功，实体不存在或是抛射物时失败 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlayer(playerId)
ok = comp.OpenPlayerHitMobDetection()
```

## ClosePlayerHitMobDetection

服务端和客户端

method in `mod.server.component.playerCompServer.PlayerCompServer`

method in `mod.client.component.playerCompClient.PlayerCompClient`

- 描述

  关闭本端的 OnMobHitMob 检测，玩家用指针位置，植物和敌人用二维碰撞盒

- 参数

  无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功，实体不存在或是抛射物时失败 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlayer(playerId)
ok = comp.ClosePlayerHitMobDetection()
```

## CreateEffect

服务端和客户端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  创建状态效果组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str or int | 本局实体 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| EffectComponentServer / EffectComponentClient | 客户端仅可查询 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
```

## GetAllEffects

服务端和客户端

method in `mod.server.component.effectCompServer.EffectComponentServer`

method in `mod.client.component.effectCompClient.EffectComponentClient`

- 描述

  读取当前所有效果，客户端以最新 TCP 快照为准

- 参数

  无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[dict] / None | 无效果或找不到实体时返回 None |

| 关键字 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| effectName | str | 效果标识符 |
| duration | int | 剩余秒数，向上取整 |
| duration_f | float | 剩余秒数 |
| amplifier | int | 额外等级 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
effects = comp.GetAllEffects()
```

## HasEffect

服务端和客户端

method in `mod.server.component.effectCompServer.EffectComponentServer`

method in `mod.client.component.effectCompClient.EffectComponentClient`

- 描述

  检查指定效果是否生效

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| effectName | str | 已加载效果的标识符 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否存在 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
active = comp.HasEffect("ha:frost")
```

## GetLoadEffects

服务端

method in `mod.server.component.effectCompServer.EffectComponentServer`

- 描述

  获取所有行为包的效果列表

- 参数

  无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 已加载的标识符 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
names = comp.GetLoadEffects()
```

## AddEffectToEntity

服务端

method in `mod.server.component.effectCompServer.EffectComponentServer`

- 描述

  更高等级替换等级和时间，同级只延长。低级或更短时仅更新粒子开关。添加前可取消

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| effectName | str | 已加载效果的标识符 |
| duration | float | 持续秒数，零为瞬时效果 |
| amplifier | int | 额外等级 0 至 255，默认 0 |
| showParticles | bool | 是否显示粒子，默认 True |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 新增、刷新或瞬时生效返回 True，仅粒子变化返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
ok = comp.AddEffectToEntity("speed", 30.0, 2, True)
```

## RemoveEffectFromEntity

服务端

method in `mod.server.component.effectCompServer.EffectComponentServer`

- 描述

  移除效果并同步触发移除事件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| effectName | str | 已加载效果的标识符 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否移除成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi

factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEffect(entityId)
ok = comp.RemoveEffectFromEntity("speed")
```

## GetLevelId

服务端、客户端

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- 描述

  获取当前关卡 ID

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 场景的关卡标识符，同一关卡重开时保持一致 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetLevelId()
```

[返回接口索引](#接口索引)

## GetEngineCompFactory

服务端、客户端

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- 描述

  获取引擎组件工厂

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| EngineCompFactoryServer / EngineCompFactoryClient | 当前端的引擎组件工厂 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineCompFactory()
```

[返回接口索引](#接口索引)

## GetEngineEnum

服务端、客户端

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- 描述

  获取引擎枚举定义

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| type[EngineEnum] | 引擎枚举类，例如 GetEngineEnum().AttrType.HEALTH 表示生命值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineEnum()
```

[返回接口索引](#接口索引)

## GetEngineNamespace

服务端、客户端

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- 描述

  获取引擎事件的命名空间

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 监听引擎事件时使用的命名空间 pvz |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineNamespace()
```

[返回接口索引](#接口索引)

## GetEngineSystemName

服务端、客户端

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- 描述

  获取引擎事件的系统名称

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 监听引擎事件时使用的系统名 engine |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineSystemName()
```

[返回接口索引](#接口索引)

## GetModList

服务端、客户端

method in `mod.server.extraServerApi`

method in `mod.client.extraClientApi`

- 描述

  从 C# 获取已加载的模组列表，按实际加载顺序返回

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[dict] | 每项含 namespace、folder、behaviorPack、resourcePack 和 entries |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetModList()
```

[返回接口索引](#接口索引)

## Binding

服务端、客户端

method in `mod.common.mod.Mod`

- 描述

  绑定 modMain.py 中的顶层模组入口类

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 模组名称 |
| version | str | 模组版本号，例如 1.0.0 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| Callable | 用于绑定入口类的装饰器 |

- 示例

```python
from mod.common.mod import Mod
@Mod.Binding("ha_demo", "1.0.0")
class Demo:
    pass
```

[返回接口索引](#接口索引)

## InitServer

服务端、客户端

method in `mod.common.mod.Mod`

- 描述

  标记服务端初始化时调用的方法

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| Callable | 生命周期方法装饰器 |

- 示例

```python
from mod.common.mod import Mod
@Mod.InitServer()
def on_event(self):
    pass
```

[返回接口索引](#接口索引)

## DestroyServer

服务端、客户端

method in `mod.common.mod.Mod`

- 描述

  标记服务端销毁时调用的方法

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| Callable | 生命周期方法装饰器 |

- 示例

```python
from mod.common.mod import Mod
@Mod.DestroyServer()
def on_event(self):
    pass
```

[返回接口索引](#接口索引)

## InitClient

服务端、客户端

method in `mod.common.mod.Mod`

- 描述

  标记客户端初始化时调用的方法

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| Callable | 生命周期方法装饰器 |

- 示例

```python
from mod.common.mod import Mod
@Mod.InitClient()
def on_event(self):
    pass
```

[返回接口索引](#接口索引)

## DestroyClient

服务端、客户端

method in `mod.common.mod.Mod`

- 描述

  标记客户端销毁时调用的方法

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| Callable | 生命周期方法装饰器 |

- 示例

```python
from mod.common.mod import Mod
@Mod.DestroyClient()
def on_event(self):
    pass
```

[返回接口索引](#接口索引)

## GetServerSystemCls

服务端

method in `mod.server.extraServerApi`

- 描述

  获取服务端系统基类

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| type[ServerSystem] | 注册服务端系统时需要继承的类 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetServerSystemCls()
```

[返回接口索引](#接口索引)

## RegisterSystem 服务端

服务端

method in `mod.server.extraServerApi`

- 描述

  根据类路径注册服务端系统并创建实例

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| nameSpace | str | 模组命名空间 |
| systemName | str | 系统名称 |
| clsPath | str | 相对行为包根目录的类路径，例如 scripts.server.SunBonus |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ServerSystem | 注册成功的系统实例 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.RegisterSystem("ha_demo", "Demo", "scripts.server.Demo")
```

[返回接口索引](#接口索引)

## GetSystem 服务端

服务端

method in `mod.server.extraServerApi`

- 描述

  根据命名空间和系统名称获取服务端系统

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| nameSpace | str | 模组命名空间 |
| systemName | str | 系统名称 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ServerSystem&#124;None | 已注册的系统实例，未找到返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetSystem("ha_demo", "Demo")
```

[返回接口索引](#接口索引)

## GetModConfigJson 服务端

服务端

method in `mod.server.extraServerApi`

- 描述

  读取当前模组行为包中的 JSON 配置，自动补全 `behavior_pack/modconfigs/` 前缀

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| path | str | 相对 `modconfigs/` 的配置名或子路径，例如 `monster` 或 `monster/walker`，可省略 `.json` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 配置字典，读取失败或顶层不是对象时返回空字典 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetModConfigJson("monster")
walker = serverApi.GetModConfigJson("monster/walker")
```

[返回接口索引](#接口索引)

## GetCustomGoalCls

服务端

method in `mod.server.extraServerApi`

- 描述

  获取自定义实体行为的基类

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| type[CustomGoal] | 所有以 python: 开头的行为必须继承的类 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetCustomGoalCls()
```

[返回接口索引](#接口索引)

## AddEntityTickEventWhiteList

服务端

method in `mod.server.extraServerApi`

- 描述

  将实体类型加入每秒 20 次的 EntityTickServerEvent 白名单。白名单在重开关卡后保留。回调参数见 [`EntityTickServerEvent`](./PvZ-Events.md#entitytickserverevent)。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 已加载的实体类型标识符 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 新增成功返回 True，未知或重复类型返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.AddEntityTickEventWhiteList("core:pea")
```

[返回接口索引](#接口索引)

## GetPvZVersion 服务端

服务端

method in `mod.server.extraServerApi`

- 描述

  获取当前游戏的版本号

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | PvZ 游戏版本，例如 `1.0` |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetPvZVersion()
```

[返回接口索引](#接口索引)

## GetPlatform 服务端

服务端

method in `mod.server.extraServerApi`

- 描述

  查询当前脚本的运行平台

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | Windows 为 0，iOS 为 1，Android 为 2，其他平台为 -1 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetPlatform()
```

[返回接口索引](#接口索引)

## GetEngineActor 服务端

服务端

method in `mod.server.extraServerApi`

- 描述

  查询当前加载的战斗实体，不包含玩家和纯客户端实体

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 键为字符串实体 ID，值为包含实体类型标识符 `identifier` 的字典，例如 `{"identifier": "core:walker"}` |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetEngineActor()
```

[返回接口索引](#接口索引)

## GetServerTickTime

服务端

method in `mod.server.extraServerApi`

- 描述

  返回上一个服务端逻辑步的耗时，单位毫秒

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| float | 上一个服务端逻辑步的耗时，单位毫秒 |

- 示例

```python
import mod.server.extraServerApi as serverApi
result = serverApi.GetServerTickTime()
```

[返回接口索引](#接口索引)

## GetLocalPlayerId

客户端

method in `mod.client.extraClientApi`

- 描述

  获取本地玩家标识符

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 用于接收服务端定向消息的 ID |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetLocalPlayerId()
```

[返回接口索引](#接口索引)

## GetClientSystemCls

客户端

method in `mod.client.extraClientApi`

- 描述

  获取客户端系统基类

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| type[ClientSystem] | 注册客户端系统时需要继承的类 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetClientSystemCls()
```

[返回接口索引](#接口索引)

## RegisterSystem 客户端

客户端

method in `mod.client.extraClientApi`

- 描述

  根据类路径注册客户端系统并创建实例

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| nameSpace | str | 模组命名空间 |
| systemName | str | 系统名称 |
| clsPath | str | 相对行为包根目录的类路径，例如 scripts.client.display.Display |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ClientSystem | 注册成功的系统实例 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.RegisterSystem("ha_demo", "Demo", "scripts.server.Demo")
```

[返回接口索引](#接口索引)

## GetSystem 客户端

客户端

method in `mod.client.extraClientApi`

- 描述

  根据命名空间和系统名称获取客户端系统

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| nameSpace | str | 模组命名空间 |
| systemName | str | 系统名称 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ClientSystem&#124;None | 已注册的系统实例，未找到返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetSystem("ha_demo", "Demo")
```

[返回接口索引](#接口索引)

## GetModConfigJson 客户端

客户端

method in `mod.client.extraClientApi`

- 描述

  读取当前模组资源包中的 JSON 配置，自动补全 `resource_pack/modconfigs/` 前缀

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| path | str | 相对 `modconfigs/` 的配置名或子路径，例如 `monster` 或 `monster/walker`，可省略 `.json` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 配置字典，读取失败或顶层不是对象时返回空字典 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetModConfigJson("monster")
walker = clientApi.GetModConfigJson("monster/walker")
```

[返回接口索引](#接口索引)

## GetNativeScreenManagerCls

客户端

method in `mod.client.extraClientApi`

- 描述

  获取原生界面管理器类

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| type[NativeScreenManager] | 可调用 instance() 的管理器类 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetNativeScreenManagerCls()
```

[返回接口索引](#接口索引)

## GetUIScreenProxyCls

客户端

method in `mod.client.extraClientApi`

- 描述

  获取原生界面代理基类

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| type[CustomUIScreenProxy] | 自定义界面代理应继承的类 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetUIScreenProxyCls()
```

[返回接口索引](#接口索引)

## GetPvZVersion 客户端

客户端

method in `mod.client.extraClientApi`

- 描述

  获取当前游戏的版本号

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | PvZ 游戏版本，例如 `1.0` |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetPvZVersion()
```

[返回接口索引](#接口索引)

## GetPlatform 客户端

客户端

method in `mod.client.extraClientApi`

- 描述

  查询当前脚本的运行平台

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | Windows 为 0，iOS 为 1，Android 为 2，其他平台为 -1 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetPlatform()
```

[返回接口索引](#接口索引)

## GetEngineActor 客户端

客户端

method in `mod.client.extraClientApi`

- 描述

  查询当前加载的战斗实体，不包含玩家和纯客户端实体

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 键为字符串实体 ID，值为包含实体类型标识符 `identifier` 的字典，例如 `{"identifier": "core:walker"}` |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetEngineActor()
```

[返回接口索引](#接口索引)

## GetEngineVersion

客户端

method in `mod.client.extraClientApi`

- 描述

  返回 Unity 引擎版本字符串

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | Unity 引擎版本字符串 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetEngineVersion()
```

[返回接口索引](#接口索引)

## GetIP

客户端

method in `mod.client.extraClientApi`

- 描述

  获取本机局域网 IPv4 地址，不访问外部服务

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 本机局域网 IPv4 地址，查询失败返回空字符串 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetIP()
```

[返回接口索引](#接口索引)

## CreateLog 服务端

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  获取服务端日志组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 当前关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| LogComponentServer&#124;None | 日志组件，关卡不匹配时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateLog(levelId)
```

[返回接口索引](#接口索引)

## CreateGame 服务端

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建服务端游戏组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | int&#124;str | 关卡 ID、本地玩家 ID 或服务端实体 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| GameComponentServer&#124;None | 服务端游戏组件，ID 无效时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateGame(levelId)
```

[返回接口索引](#接口索引)

## CreatePos 服务端

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建二维位置组件，支持 GetRow、GetPos 和 SetPos

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前对局的实体实例 ID，支持整数或数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| PosComponentServer | 服务端二维位置组件，可查询行号和坐标，也可以移动实体 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreatePos(entityId)
```

[返回接口索引](#接口索引)

## CreateEngineType 服务端

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建实体类型查询组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前对局的实体实例 ID，支持整数或数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| EngineTypeComponentServer | 可调用 GetEngineTypeStr 的实体类型组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateEngineType(entityId)
```

[返回接口索引](#接口索引)

## CreateEntityEvent

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建组件管理接口，修改仅影响当前实体实例

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前对局的实体实例 ID，支持整数或数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| EntityEventComponentServer | 可增删和查询当前实体生效组件的管理组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateEntityEvent(entityId)
```

[返回接口索引](#接口索引)

## CreateControlAi

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建原生 AI 控制组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前对局的实体实例 ID，支持整数或数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ControlAiCompServer | 用于查询、暂停或恢复原生 AI 的组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateControlAi(entityId)
```

[返回接口索引](#接口索引)

## CreateTag

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建标签组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前对局的实体实例 ID，支持整数或数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| TagComponentServer | 用于添加、查询和移除实体标签的组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateTag(entityId)
```

[返回接口索引](#接口索引)

## CreateExtraData

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建实体或关卡的额外数据组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 实体实例 ID 或通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ExDataCompServer | 管理实例或关卡自定义数据的组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateExtraData(entityId)
```

[返回接口索引](#接口索引)

## CreatePlant

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建管理植物解锁的服务端组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| PlantComponentServer&#124;None | 植物组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreatePlant(levelId)
```

[返回接口索引](#接口索引)

## CreateHurt

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建受伤组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 被攻击实体的 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| HurtCompServer | 支持 Hurt 的组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateHurt(entityId)
```

[返回接口索引](#接口索引)

## CreateAttr

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  根据实体 ID 创建属性组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int | 本局实体实例的整数 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| AttrCompServer | 可获取和设置当前血量的属性组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateAttr(entityId)
```

[返回接口索引](#接口索引)

## CreateProjectile

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  创建绑定发射者的抛射物组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int | 发射者的实例 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ProjectileComponentServer | 可调用 Fire 的组件 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateProjectile(entityId)
```

[返回接口索引](#接口索引)

## CreateComponent

服务端

method in `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer`

- 描述

  获取实体的组件数据

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int | 本局实体实例的整数 ID |
| identifier | str | 带命名空间的组件标识符，例如 ha:health |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict&#124;None | 该实例的组件字典，实体或组件不存在时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
result = factory.CreateComponent(entityId, "ha:health")
```

[返回接口索引](#接口索引)

## CreateQueryVariable

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  创建客户端渲染变量组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 注册时传关卡 ID，读取或设置时传实体 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| QueryVariableComponentClient | 渲染变量组件 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateQueryVariable(entityId)
```

[返回接口索引](#接口索引)

## CreatePos 客户端

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  创建只读二维位置组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前可见的实体 ID，传入本地玩家 ID 时获取指针坐标 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| PosComponentClient | 客户端只读位置组件，可获取实体的行号和二维坐标 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreatePos(entityId)
```

[返回接口索引](#接口索引)

## CreateEngineType 客户端

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  创建当前客户端实体的类型查询组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前对局的实体实例 ID，支持整数或数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| EngineTypeComponentClient | 可调用 GetEngineTypeStr 的实体类型组件 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateEngineType(entityId)
```

[返回接口索引](#接口索引)

## CreateConfigClient

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  获取本地存档配置和全局配置组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ConfigCompClient&#124;None | 本机配置组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateConfigClient(levelId)
```

[返回接口索引](#接口索引)

## CreateTextBoard

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  获取可绑定到实体的二维文字面板组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| TextBoardComponentClient&#124;None | 文字面板组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateTextBoard(levelId)
```

[返回接口索引](#接口索引)

## CreateDrawing

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  获取当前关卡的二维绘图组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| DrawingCompClient&#124;None | 二维绘图组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateDrawing(levelId)
```

[返回接口索引](#接口索引)

## CreateUI

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  获取当前关卡的 Unity 画布组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| UIComponentClient&#124;None | 画布组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateUI(levelId)
```

[返回接口索引](#接口索引)

## CreateCustomAudio

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  获取当前关卡的 Unity 音频组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| AudioCustomComponentClient&#124;None | 音频组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateCustomAudio(levelId)
```

[返回接口索引](#接口索引)

## CreateLog 客户端

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  获取当前关卡的 Unity 日志组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| LogComponentClient&#124;None | 日志组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateLog(levelId)
```

[返回接口索引](#接口索引)

## CreateInput

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  获取当前关卡的 Unity 输入组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 通过 GetLevelId() 获取的关卡 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| InputComponentClient&#124;None | 输入组件，关卡 ID 不匹配时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateInput(levelId)
```

[返回接口索引](#接口索引)

## CreateGame 客户端

客户端

method in `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient`

- 描述

  创建客户端游戏组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | int&#124;str | 关卡 ID、本地玩家 ID 或客户端可见的实体 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| GameComponentClient&#124;None | 客户端游戏组件，ID 无效时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
result = factory.CreateGame(levelId)
```

[返回接口索引](#接口索引)

## ListenForEvent

服务端、客户端

method in `mod.common.system.baseSystem.BaseSystem`

- 描述

  监听当前端指定来源的事件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| namespace | str | 事件来源的命名空间 |
| systemName | str | 发出事件的系统名称 |
| eventName | str | 事件名称 |
| instance | object | 回调所属的实例，通常传 self |
| func | Callable | 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典 |
| priority | int | 回调优先级，默认 0，值越大越先执行，默认 `0` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
self.ListenForEvent("ha_demo", "Demo", "GardenEvent", self, self.OnEvent)
```

[返回接口索引](#接口索引)

## UnListenForEvent

服务端、客户端

method in `mod.common.system.baseSystem.BaseSystem`

- 描述

  取消事件监听，参数需与注册时一致

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| namespace | str | 事件来源的命名空间 |
| systemName | str | 发出事件的系统名称 |
| eventName | str | 事件名称 |
| instance | object | 回调所属的实例，通常传 self |
| func | Callable | 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典 |
| priority | int | 回调优先级，默认 0，值越大越先执行，默认 `0` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
self.UnListenForEvent("ha_demo", "Demo", "GardenEvent", self, self.OnEvent)
```

[返回接口索引](#接口索引)

## UnListenAllEvents

服务端、客户端

method in `mod.common.system.baseSystem.BaseSystem`

- 描述

  取消当前系统在本端注册的全部事件监听，包括委托给其他实例的回调。可重复调用，其他系统使用同一回调时不受影响。

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
self.UnListenAllEvents()
```

[返回接口索引](#接口索引)

## CreateEventData

服务端、客户端

method in `mod.common.system.baseSystem.BaseSystem`

- 描述

  创建新的事件参数字典

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 独立的空字典 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
result = self.CreateEventData()
```

[返回接口索引](#接口索引)

## BroadcastEvent

服务端、客户端

method in `mod.common.system.baseSystem.BaseSystem`

- 描述

  向当前端广播本系统的自定义事件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| eventName | str | 事件名称 |
| eventData | dict | 传给各监听器的同一个参数字典 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 所有回调处理后的事件参数 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
result = self.BroadcastEvent("GardenEvent", {"value": 1})
```

[返回接口索引](#接口索引)

## Update

服务端、客户端

method in `mod.common.system.baseSystem.BaseSystem`

- 描述

  每 1/30 游戏秒调用一次，暂停、等待开局和结算期间停止调用

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def Update(self):
    pass
```

[返回接口索引](#接口索引)

## Destroy

服务端、客户端

method in `mod.common.system.baseSystem.BaseSystem`

- 描述

  离开场景销毁系统时调用，用于释放本系统持有的资源

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def Destroy(self):
    pass
```

[返回接口索引](#接口索引)

## NotifyToClient

服务端

method in `mod.server.system.serverSystem.ServerSystem`

- 描述

  向指定玩家的客户端发送事件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| targetId | str | 玩家 ID |
| eventName | str | 事件名 |
| eventData | dict | 可序列化为 JSON 的事件字典 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
self.NotifyToClient("local:1", "GardenEvent", {"value": 1})
```

[返回接口索引](#接口索引)

## BroadcastToAllClient

服务端

method in `mod.server.system.serverSystem.ServerSystem`

- 描述

  将事件发给所有已连接客户端

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| eventName | str | 事件名 |
| eventData | dict | 可序列化为 JSON 的事件字典 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
self.BroadcastToAllClient("GardenEvent", {"value": 1})
```

[返回接口索引](#接口索引)

## CreateClientEntityByTypeStr

客户端

method in `mod.client.system.clientSystem.ClientSystem`

- 描述

  创建仅当前客户端显示的实体，不占格、不参加战斗

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| engineTypeStr | str | 已注册实体标识符 |
| pos | tuple[float, float] | 画布位置 (x, y) |
| rot | float | 顺时针旋转角度，默认 `0` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str&#124;None | 客户端实体 ID，创建失败返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
result = self.CreateClientEntityByTypeStr("core:pea", (214, 128))
```

[返回接口索引](#接口索引)

## DestroyClientEntity

客户端

method in `mod.client.system.clientSystem.ClientSystem`

- 描述

  销毁客户端实体，传战斗实体 ID 时不执行操作

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 当前对局的实体实例 ID，支持整数或数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值，不删除服务端战斗实体 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
self.DestroyClientEntity(entityId)
```

[返回接口索引](#接口索引)

## NotifyToServer

客户端

method in `mod.client.system.clientSystem.ClientSystem`

- 描述

  向服务端发送操作，发送者 ID 由引擎填写

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| eventName | str | 事件名 |
| eventData | dict | 可序列化为 JSON 的事件字典 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
self.NotifyToServer("GardenEvent", {"value": 1})
```

[返回接口索引](#接口索引)

## SetHurtCD

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  设置受击保护时间，保护期内只结算超出上次伤害的部分。默认保护时间为 0 帧。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| cdTime | int | 逻辑帧数，零表示取消保护时间 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置成功返回 True |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.SetHurtCD(3)
```

[返回接口索引](#接口索引)

## GetSun

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  获取当前可用的阳光数量

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | 阳光余额 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetSun()
```

[返回接口索引](#接口索引)

## SetSun

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  设置当前阳光数量

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| amount | int&#124;float | 阳光总数，去掉小数部分，负值按 0 处理 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
comp.SetSun(25)
```

[返回接口索引](#接口索引)

## DropSun

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  在关卡中生成一颗可收集的阳光

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| x | int&#124;float | 生成位置的横坐标 |
| y | int&#124;float | 生成位置的纵坐标 |
| amount | int | 收集后增加的阳光数量 |
| targetY | int&#124;float | 阳光落点的纵坐标，向下为正 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
comp.DropSun(214, 128, 25, 210)
```

[返回接口索引](#接口索引)

## GetTick

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  获取本局已执行的逻辑帧数

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | 从 0 开始计数，每游戏秒增加 30，重开归零 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetTick()
```

[返回接口索引](#接口索引)

## GetDay

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  读取白天冒险关卡序号

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | 从 1 起算，直接进入测试场景时为 0 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetDay()
```

[返回接口索引](#接口索引)

## GetBattleResult

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  查询 C# 已确认的本局结算结果

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str&#124;None | 胜利为 `"won"`，失败为 `"lost"`，当前对局未结算时返回 `None` |

- 示例

```python
import mod.server.extraServerApi as serverApi
comp = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
result = comp.GetBattleResult()
```

[返回接口索引](#接口索引)

## GetCardList

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  获取本局携带的植物卡片，调试场景返回全部已注册卡片

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 按卡栏顺序排列的实体标识符列表 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetCardList()
```

[返回接口索引](#接口索引)

## GetEntityConfig

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  读取实体的行为定义

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 实体标识符，例如 core:pea |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict&#124;None | 行为定义字典，未找到返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntityConfig("core:pea")
```

[返回接口索引](#接口索引)

## Notify

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  发送服务端战斗事件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 事件名，例如 core:hit |
| **args | any | 回调位置参数 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 各监听器处理后的事件字典 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.Notify("fire")
```

[返回接口索引](#接口索引)

## AddSun

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  在 C# 中增减阳光，余额最低为零

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| amount | int | 增量，允许负数 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | 操作后的余额 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.AddSun(25)
```

[返回接口索引](#接口索引)

## IsEntityAlive

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  查询本局实体是否存活，血量归零后立即视为死亡。没有生命值的抛射物在场时也返回 `True`。在 [`MobDieEvent`](./PvZ-Events.md#mobdieevent) 回调中已经返回 `False`。重开关卡后需要重新获取实例 ID。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 实体实例 ID，支持整数和数字字符串 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 存活的植物、敌人或在场的抛射物返回 True，无效或已移除时返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.IsEntityAlive(entityId)
```

[返回接口索引](#接口索引)

## DestroyEntity

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  直接销毁实体，释放行为和占用的格子，触发移除事件，不触发死亡事件。[移除监听器](./PvZ-Events.md#entityremoveevent) 执行前，脚本实例和格子引用已清理。已同步的实体还会触发 [`LeaveEntityClientEvent`](./PvZ-Events.md#leaveentityclientevent)。血量变更期间不能再次移除同一实体。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 植物、敌人或抛射物的实例 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 移除成功返回 True，实体无效、已死亡或正在变更血量时返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.DestroyEntity(entityId)
```

[返回接口索引](#接口索引)

## KillEntity

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  将生命值设为零，先触发死亡事件再移除实体，可在血量变更前事件中取消。死亡原因是 `script`。要指定攻击者、触发伤害事件或应用受击保护，请改用 [`Hurt`](#hurt)。直接清除抛射物请用 [`DestroyEntity`](#destroyentity)。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 具有生命值的实体实例 ID |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 击杀成功返回 True，无效、没有血量、正在变更血量或被取消时返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.KillEntity(entityId)
```

[返回接口索引](#接口索引)

## GetPythonBehaviors

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  查询 C# 返回的 Python 行为配置，已按优先级排序

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 实体类型标识符，例如 core:flower |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[dict] | 配置列表的独立副本，未配置时返回空列表 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetPythonBehaviors("core:pea")
```

[返回接口索引](#接口索引)

## GetClientEntityConfig

客户端

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  读取实体的显示定义，display_name 和 description 来自当前资源包语言表

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 实体标识符 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict&#124;None | 包含贴图路径和动画定义的字典，未找到返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetClientEntityConfig("core:pea")
```

[返回接口索引](#接口索引)

## GetChinese

服务端、客户端

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  读取已加载资源包的 zh_CN.lang 译文

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| key | str | 语言键，例如 entity.core:pea.name |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 合并后的中文文本，找不到时返回原键 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetChinese("entity.core:pea.name")
```

[返回接口索引](#接口索引)

## AddTimer

服务端、客户端

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  添加只执行一次的定时器。服务端按战斗逻辑时间计时，客户端按渲染帧时间计时。定时器回调在创建它的那一端执行，详见[主线程与延迟执行](./PvZ-ModAPI.md#主线程与延迟执行)。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| delay | float | 延迟时间，单位秒，不能为负数 |
| func | Callable | 计时结束时调用的函数 |
| *args | any | 回调位置参数 |
| **kwargs | any | 回调关键字参数 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| CallLater&#124;None | 可传给 CancelTimer 的定时器句柄，参数无效时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.AddTimer(1.0, print, "触发定时器")
```

[返回接口索引](#接口索引)

## AddRepeatedTimer

服务端、客户端

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  添加按指定间隔重复执行的定时器

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| delay | float | 重复间隔，单位秒，设为 0 时每个逻辑步或客户端帧最多执行一次 |
| func | Callable | 计时结束时调用的函数 |
| *args | any | 回调位置参数 |
| **kwargs | any | 回调关键字参数 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| CallLater&#124;None | 可传给 CancelTimer 的定时器句柄，参数无效时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.AddRepeatedTimer(1.0, print, "触发定时器")
```

[返回接口索引](#接口索引)

## CancelTimer

服务端、客户端

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  取消本端的定时器并释放回调

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| timer | CallLater | 由 AddTimer 或 AddRepeatedTimer 返回的定时器实例 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值，重复取消不产生影响 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
timer = comp.AddTimer(2.0, print, "任务完成")
comp.CancelTimer(timer)
```

[返回接口索引](#接口索引)

## GetEntitiesAround

服务端、客户端

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  查询中心实体周围的正方形范围

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 中心实体实例 ID |
| radius | float | 画布半径 |
| filters | dict&#124;None | 组合过滤器，省略时不过滤，默认 `None` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 命中的实体 ID 列表 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesAround(entityId, 100)
```

[返回接口索引](#接口索引)

## GetEntitiesAroundByType

服务端、客户端

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  按类型查询周围实体

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 中心实体实例 ID |
| radius | float | 画布半径 |
| entityType | int&#124;str | EntityType 掩码或实体标识符 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 命中的实体 ID 列表 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesAroundByType(entityId, 100, serverApi.GetEngineEnum().EntityType.Enemy)
```

[返回接口索引](#接口索引)

## GetEntitiesInSquareArea

服务端、客户端

method in `mod.server.component.gameCompServer.GameComponentServer`

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  按矩形碰撞范围查询，不包含只接触边缘的实体

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| startPos | tuple[float, float] | 矩形左上角的画布坐标 (x, y) |
| endPos | tuple[float, float] | 矩形右下角的画布坐标 (x, y)，两个分量都应大于左上角的对应分量 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 命中的实体 ID 列表 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesInSquareArea((180, 110), (350, 240))
```

[返回接口索引](#接口索引)

## GetEntityDamage

服务端

method in `mod.server.component.gameCompServer.GameComponentServer`

- 描述

  获取基础直接攻击力，不含抛射物和技能伤害

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 中心实体实例 ID |
| targetEntityId | int&#124;str&#124;None | 可选的目标实体 ID，默认 `None` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| float | 基础攻击力 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntityDamage(entityId)
```

[返回接口索引](#接口索引)

## GetEntitiesAroundForClientEntity

客户端

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  只查找附近的客户端实体

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int&#124;str | 中心实体实例 ID |
| radius | float | 画布半径 |
| filters | dict&#124;None | 组合过滤器，省略时不过滤，默认 `None` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 命中的实体 ID 列表 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetEntitiesAroundForClientEntity(entityId, 100)
```

[返回接口索引](#接口索引)

## GetFps

客户端

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  获取当前每秒帧数

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| float | 当前每秒帧数 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetFps()
```

[返回接口索引](#接口索引)

## GetClipboardContent

客户端

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  获取系统剪贴板文本

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str&#124;None | 系统剪贴板文本 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.GetClipboardContent()
```

[返回接口索引](#接口索引)

## SetClipboardContent

客户端

method in `mod.client.component.gameCompClient.GameComponentClient`

- 描述

  设置系统剪贴板文本

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| content | str | 要写入的文本 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否写入剪贴板成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateGame(levelId)
result = comp.SetClipboardContent("植物大战僵尸")
```

[返回接口索引](#接口索引)

## UnlockPlant

服务端

method in `mod.server.component.plantCompServer.PlantComponentServer`

- 描述

  永久解锁已注册的植物，不修改本局卡组

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 植物标识符 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 本次新解锁返回 True，已经可用或无效时返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlant(levelId)
result = comp.UnlockPlant("core:pea")
```

[返回接口索引](#接口索引)

## IsPlantUnlocked

服务端

method in `mod.server.component.plantCompServer.PlantComponentServer`

- 描述

  检查已加载的植物卡是否可以在选卡时使用

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 植物标识符 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 已解锁返回 True，未解锁或不存在返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlant(levelId)
result = comp.IsPlantUnlocked("core:pea")
```

[返回接口索引](#接口索引)

## GetUnlockedPlants

服务端

method in `mod.server.component.plantCompServer.PlantComponentServer`

- 描述

  获取所有已加载且可用的植物卡，包含未携带的植物

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 按选卡顺序排列的植物标识符列表 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePlant(levelId)
result = comp.GetUnlockedPlants()
```

[返回接口索引](#接口索引)

## Fire

服务端

method in `mod.server.component.projectileCompServer.ProjectileComponentServer`

- 描述

  通过 C# 发射同一行的弹体

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 弹体标识符 |
| direction | str | left 或 right，默认 `'right'` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;None | 弹体 ID，来源实体失效时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateProjectile(entityId)
result = comp.Fire("core:seed")
```

[返回接口索引](#接口索引)

## GetAttrValue

服务端

method in `mod.server.component.attrCompServer.AttrCompServer`

- 描述

  获取实体当前的属性值

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| attrType | int | 属性枚举，目前支持 AttrType.HEALTH |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;float&#124;None | 属性值，实体或属性不存在时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.GetAttrValue(serverApi.GetEngineEnum().AttrType.HEALTH)
```

[返回接口索引](#接口索引)

## GetAttrMaxValue

服务端

method in `mod.server.component.attrCompServer.AttrCompServer`

- 描述

  获取实体属性的最大值

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| attrType | int | 属性枚举，目前支持 AttrType.HEALTH |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;float&#124;None | 属性上限，实体或属性不存在时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.GetAttrMaxValue(serverApi.GetEngineEnum().AttrType.HEALTH)
```

[返回接口索引](#接口索引)

## ImmuneDamage

服务端

method in `mod.server.component.hurtCompServer.HurtCompServer`

- 描述

  设置实例的伤害免疫状态，不影响脚本直接设置生命值

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| immune | bool | 是否免疫伤害 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateHurt(entityId)
result = comp.ImmuneDamage(True)
```

[返回接口索引](#接口索引)

## Hurt

服务端

method in `mod.server.component.hurtCompServer.HurtCompServer`

- 描述

  请求 C# 进行一次带来源的伤害结算

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| damage | int&#124;float | 原始伤害值 |
| cause | str | 伤害类型 |
| attackerId | int&#124;str&#124;None | 攻击者 ID，默认 `None` |
| childAttackerId | int&#124;str&#124;None | 弹体 ID，默认 `None` |
| knocked | bool | 预留的击退参数，当前棋盘没有击退物理，默认 `False` |
| customTag | str | 在伤害与死亡事件中透传的自定义标签，默认 `''` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 实际扣血时为 True |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateHurt(entityId)
result = comp.Hurt(25, "script")
```

[返回接口索引](#接口索引)

## SetAttrMaxValue

服务端

method in `mod.server.component.attrCompServer.AttrCompServer`

- 描述

  修改本实例血量上限，必要时同时降低当前生命值

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| attrType | int | 属性类型，目前仅支持 HEALTH |
| value | int&#124;float | 新上限 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 被监听器取消或参数无效时返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.SetAttrMaxValue(serverApi.GetEngineEnum().AttrType.HEALTH, 25)
```

[返回接口索引](#接口索引)

## SetAttrValue

服务端

method in `mod.server.component.attrCompServer.AttrCompServer`

- 描述

  设置实体当前血量，最高为血量上限，降至零时移除实体

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| attrType | int | 属性枚举，目前支持 AttrType.HEALTH |
| value | int&#124;float | 要设置的当前值 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置成功返回 True，实体或属性不存在时返回 False |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateAttr(entityId)
result = comp.SetAttrValue(serverApi.GetEngineEnum().AttrType.HEALTH, 25)
```

[返回接口索引](#接口索引)

## GetPos 实体位置

服务端、客户端

method in `mod.server.component.posCompServer.PosComponentServer`

method in `mod.client.component.posCompClient.PosComponentClient`

- 描述

  获取实体所在的二维坐标

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| tuple[float, float]&#124;None | (x, y)，实体失效时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePos(entityId)
result = comp.GetPos()
```

[返回接口索引](#接口索引)

## GetRow

服务端、客户端

method in `mod.server.component.posCompServer.PosComponentServer`

method in `mod.client.component.posCompClient.PosComponentClient`

- 描述

  获取实体所在的草坪行号

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;None | 从 0 开始的行号，实体不存在时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePos(entityId)
result = comp.GetRow()
```

[返回接口索引](#接口索引)

## SetPos 实体位置

服务端

method in `mod.server.component.posCompServer.PosComponentServer`

- 描述

  将实体移动到指定位置，植物不能占用其他植物所在的格子

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| pos | tuple[float, float] | 画布位置 (x, y) |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreatePos(entityId)
result = comp.SetPos((214, 128))
```

[返回接口索引](#接口索引)

## GetEngineTypeStr

服务端、客户端

method in `mod.server.component.engineTypeCompServer.EngineTypeComponentServer`

method in `mod.client.component.engineTypeCompClient.EngineTypeComponentClient`

- 描述

  读取已加载实体的命名空间和类型标识符

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str&#124;None | 带命名空间的实体类型名称，例如 core:walker，实体不存在时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEngineType(entityId)
result = comp.GetEngineTypeStr()
```

[返回接口索引](#接口索引)

## AddEntityTag

服务端

method in `mod.server.component.tagCompServer.TagComponentServer`

- 描述

  添加标签

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| tag | str | 标签名称 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.AddEntityTag("guard")
```

[返回接口索引](#接口索引)

## EntityHasTag

服务端

method in `mod.server.component.tagCompServer.TagComponentServer`

- 描述

  判断是否拥有标签

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| tag | str | 标签名称 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否拥有 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.EntityHasTag("guard")
```

[返回接口索引](#接口索引)

## GetEntityTags

服务端

method in `mod.server.component.tagCompServer.TagComponentServer`

- 描述

  获取所有标签

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[str] | 标签副本 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.GetEntityTags()
```

[返回接口索引](#接口索引)

## RemoveEntityTag

服务端

method in `mod.server.component.tagCompServer.TagComponentServer`

- 描述

  删除标签

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| tag | str | 标签名称 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateTag(entityId)
result = comp.RemoveEntityTag("guard")
```

[返回接口索引](#接口索引)

## SetBlockControlAi

服务端

method in `mod.server.component.controlAiCompServer.ControlAiCompServer`

- 描述

  设置是否保留原生 AI

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| isBlock | bool | True 恢复原生 AI，False 暂停 |
| freezeAnim | bool | 暂停时同时冻结动画，默认 `False` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateControlAi(entityId)
result = comp.SetBlockControlAi(False, False)
```

[返回接口索引](#接口索引)

## GetBlockControlAi

服务端

method in `mod.server.component.controlAiCompServer.ControlAiCompServer`

- 描述

  查询原生 AI 是否保留

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | True 表示保留 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateControlAi(entityId)
result = comp.GetBlockControlAi()
```

[返回接口索引](#接口索引)

## AddActorComponent

服务端

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

- 描述

  添加或覆盖组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| componentName | str | 行为组件名称 |
| componentValue | dict | 组件配置字典，直接传入字段和值 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.AddActorComponent("ha:attack", {"damage": 99})
```

[返回接口索引](#接口索引)

## RemoveActorComponent

服务端

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

- 描述

  移除组件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| componentName | str | 行为组件名称 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.RemoveActorComponent("ha:attack")
```

[返回接口索引](#接口索引)

## GetComponents

服务端

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

- 描述

  获取生效组件

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict&#124;None | 当前实例的组件副本 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.GetComponents()
```

[返回接口索引](#接口索引)

## AddActorComponentGroup

服务端

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

- 描述

  添加组件组

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| groupName | str | 实体定义中的组件组名 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.AddActorComponentGroup("fast")
```

[返回接口索引](#接口索引)

## RemoveActorComponentGroup

服务端

method in `mod.server.component.entityEventCompServer.EntityEventComponentServer`

- 描述

  移除组件组

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| groupName | str | 实体定义中的组件组名 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateEntityEvent(entityId)
result = comp.RemoveActorComponentGroup("fast")
```

[返回接口索引](#接口索引)

## SetExtraData

服务端

method in `mod.server.component.exDataCompServer.ExDataCompServer`

- 描述

  写入额外数据

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| key | str | 自定义数据键名 |
| value | object | 可序列化为 JSON 的值 |
| autoSave | bool | 是否立即保存，默认 `True` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.SetExtraData("score", 25)
```

[返回接口索引](#接口索引)

## GetExtraData

服务端

method in `mod.server.component.exDataCompServer.ExDataCompServer`

- 描述

  按键读取

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| key | str | 自定义数据键名 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| object | 值，缺失时返回 None |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.GetExtraData("score")
```

[返回接口索引](#接口索引)

## GetWholeExtraData

服务端

method in `mod.server.component.exDataCompServer.ExDataCompServer`

- 描述

  获取所有额外数据

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict&#124;None | 数据副本 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.GetWholeExtraData()
```

[返回接口索引](#接口索引)

## SaveExtraData

服务端

method in `mod.server.component.exDataCompServer.ExDataCompServer`

- 描述

  提交批量修改

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.SaveExtraData()
```

[返回接口索引](#接口索引)

## CleanExtraData

服务端

method in `mod.server.component.exDataCompServer.ExDataCompServer`

- 描述

  清除指定数据

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| key | str | 自定义数据键名 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateExtraData(entityId)
result = comp.CleanExtraData("score")
```

[返回接口索引](#接口索引)

## GetConfigData

客户端

method in `mod.client.component.configCompClient.ConfigCompClient`

- 描述

  读取本机配置

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| configName | str | 由字母、数字和下划线组成的配置名 |
| isGlobal | bool | 是否为全局配置，默认 `False` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | 缺失时返回空字典 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateConfigClient(levelId)
result = comp.GetConfigData("ha_demo")
```

[返回接口索引](#接口索引)

## SetConfigData

客户端

method in `mod.client.component.configCompClient.ConfigCompClient`

- 描述

  保存本机配置

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| configName | str | 由字母、数字和下划线组成的配置名 |
| value | dict | 配置字典 |
| isGlobal | bool | 是否为全局配置，默认 `False` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateConfigClient(levelId)
result = comp.SetConfigData("ha_demo", {"showTips": True})
```

[返回接口索引](#接口索引)

## GetEntityId

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  获取行为所属的实体

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | 实体实例 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
result = self.GetEntityId()
```

[返回接口索引](#接口索引)

## GetArgs

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  获取此行为实例专属的参数，不含调度和模块字段

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| dict | JSON 中的 arg_dict |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
result = self.GetArgs()
```

[返回接口索引](#接口索引)

## CanUse

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  判断是否允许启动

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 允许启动时返回 True |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def CanUse(self):
    return True
```

[返回接口索引](#接口索引)

## CanContinueToUse

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  判断下一逻辑步能否继续执行

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 能继续执行时返回 True |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def CanContinueToUse(self):
    return True
```

[返回接口索引](#接口索引)

## CanBeInterrupted

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  判断高优先级行为能否抢占当前行为

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 允许抢占时返回 True |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def CanBeInterrupted(self):
    return True
```

[返回接口索引](#接口索引)

## Start

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  行为开始时执行一次

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def Start(self):
    pass
```

[返回接口索引](#接口索引)

## Tick

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  行为运行期间每秒执行 30 次

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def Tick(self):
    pass
```

[返回接口索引](#接口索引)

## Stop

服务端

method in `mod.server.gamePlay.AI.customGoal.CustomGoal`

- 描述

  行为停止、实体移除或对局释放时执行一次

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
# 在对应的系统、行为或界面代理方法中使用
def Stop(self):
    pass
```

[返回接口索引](#接口索引)

## Register

客户端

method in `mod.client.component.queryVariableCompClient.QueryVariableComponentClient`

- 描述

  以关卡组件注册 query.mod. 变量，同名注册保留首个默认值

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| variableName | str | 渲染变量名 |
| defaultValue | float | 默认数值 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否注册成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateQueryVariable(levelId)
result = comp.Register("query.mod.attack", 0.0)
```

[返回接口索引](#接口索引)

## Set

客户端

method in `mod.client.component.queryVariableCompClient.QueryVariableComponentClient`

- 描述

  设置本实体的变量

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| variableName | str | 已注册变量名 |
| value | float | 新数值 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否设置成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateQueryVariable(entityId)
result = comp.Set("query.mod.attack", 25)
```

[返回接口索引](#接口索引)

## Get

客户端

method in `mod.client.component.queryVariableCompClient.QueryVariableComponentClient`

- 描述

  获取变量当前值，未设置时返回注册默认值

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| variableName | str | 变量名 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| float&#124;None | 数值，未注册或实体不存在时为 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateQueryVariable(entityId)
result = comp.Get("query.mod.attack")
```

[返回接口索引](#接口索引)

## GetMousePosition

客户端

method in `mod.client.component.inputCompClient.InputComponentClient`

- 描述

  获取鼠标在逻辑画布中的位置

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| tuple[float, float] | 左上角为原点的横、纵坐标 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateInput(levelId)
result = comp.GetMousePosition()
```

[返回接口索引](#接口索引)

## GetKeyDown

客户端

method in `mod.client.component.inputCompClient.InputComponentClient`

- 描述

  获取本渲染帧按下的游戏按键

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | 0 无输入，1 左键，2 右键，3 空格或 Esc，4 铲子，5 回车，10 至 14 对应数字键 1 至 5 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateInput(levelId)
result = comp.GetKeyDown()
```

[返回接口索引](#接口索引)

## GetDeltaTime

客户端

method in `mod.client.component.inputCompClient.InputComponentClient`

- 描述

  获取 Unity 本次渲染的帧间隔

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| float | 帧间隔，单位为秒 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateInput(levelId)
result = comp.GetDeltaTime()
```

[返回接口索引](#接口索引)

## DrawImage

客户端

method in `mod.client.component.uiCompClient.UIComponentClient`

- 描述

  在本帧绘制一张图片

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| path | str&#124;Path | PNG 或 JPG 文件的完整路径 |
| x | float | 中心点横坐标，向右为正 |
| y | float | 中心点纵坐标，向下为正 |
| width | float | 画布宽度 |
| height | float | 画布高度 |
| angle | float | 顺时针旋转角度，默认为 0，默认 `0` |
| color | int | 颜色值，格式为 0xRRGGBBAA，默认 `4294967295` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
comp.DrawImage(texturePath, 214, 128, 80, 80)
```

[返回接口索引](#接口索引)

## DrawEntity

客户端

method in `mod.client.component.uiCompClient.UIComponentClient`

- 描述

  用 C# 渲染控制器绘制当前逻辑帧

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | int | 实体编号 |
| x | float | 中心横坐标 |
| y | float | 中心纵坐标 |
| width | float | 宽度 |
| height | float | 高度 |
| angle | float | 顺时针角度，默认 `0` |
| color | int | 颜色值，格式为 0xRRGGBBAA，默认 `4294967295` |
| previewTime | float | 开战前额外播放待机动画的秒数，默认 `0` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 实体存在并提交绘制时为 True |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
result = comp.DrawEntity(entityId, 214, 128, 80, 80)
```

[返回接口索引](#接口索引)

## DrawRect

客户端

method in `mod.client.component.uiCompClient.UIComponentClient`

- 描述

  在本帧绘制纯色矩形

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| x | float | 中心点横坐标，向右为正 |
| y | float | 中心点纵坐标，向下为正 |
| width | float | 画布宽度 |
| height | float | 画布高度 |
| color | int | 颜色值，格式为 0xRRGGBBAA |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
comp.DrawRect(214, 128, 80, 80, 0xffffffff)
```

[返回接口索引](#接口索引)

## DrawText

客户端

method in `mod.client.component.uiCompClient.UIComponentClient`

- 描述

  在本帧绘制居中的文字

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| value | str&#124;int&#124;float | 需要显示的内容 |
| x | float | 中心点横坐标，向右为正 |
| y | float | 中心点纵坐标，向下为正 |
| size | int | 字号，默认 21，默认 `21` |
| color | int | 颜色值，格式为 0xRRGGBBAA，默认 `4294364671` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateUI(levelId)
comp.DrawText("测试文字", 214, 128)
```

[返回接口索引](#接口索引)

## PlaySound

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  播放一次音效

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | Resources/Garden 下不带扩展名的音频名称 |
| volume | float | 音量，默认 0.4，负数按 0 处理，默认 `0.4` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
comp.PlaySound("fire")
```

[返回接口索引](#接口索引)

## PlayMusic

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  切换并循环播放背景音乐

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | Resources/Garden 下不带扩展名的音频名称 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
comp.PlayMusic("Music_Day")
```

[返回接口索引](#接口索引)

## DisableOriginMusic

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  控制原生背景音乐

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| disable | bool | True 暂停，False 恢复 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.DisableOriginMusic(True)
```

[返回接口索引](#接口索引)

## PlayCustomMusic

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  播放场景音效

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 声音资源名称 |
| pos | tuple[float, float] | 画布位置，绑定时为相对偏移 |
| volume | float | 音量倍率，范围 0 到 1 |
| pitch | float | 音高和速度倍率，Unity 最大为 3 |
| loop | bool | 是否循环播放 |
| entityId | int&#124;str&#124;None | 绑定的实体 ID，默认 `None` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 播放实例编号或负数错误码字符串 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.PlayCustomMusic("fire", (214, 128), 0.5, 1, False)
```

[返回接口索引](#接口索引)

## PlayCustomUIMusic

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  播放不受距离影响的界面音效

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 声音资源名称 |
| volume | float | 音量倍率，范围 0 到 1 |
| pitch | float | 音高和速度倍率，Unity 最大为 3 |
| loop | bool | 是否循环播放 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str | 播放实例编号或负数错误码字符串 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.PlayCustomUIMusic("fire", 0.5, 1, False)
```

[返回接口索引](#接口索引)

## PlayGlobalCustomMusic

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  切换全局背景音乐

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 声音资源名称 |
| volume | float | 音量倍率，范围 0 到 1 |
| loop | bool | 是否循环播放 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.PlayGlobalCustomMusic("Music_Day", 0.5, False)
```

[返回接口索引](#接口索引)

## SetCustomMusicLoop

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  按名称设置循环

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 声音资源名称 |
| loop | bool | 是否循环播放 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.SetCustomMusicLoop("Music_Day", False)
```

[返回接口索引](#接口索引)

## SetCustomMusicLoopById

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  按播放编号设置循环

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| musicId | str | 播放实例编号 |
| loop | bool | 是否循环播放 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
musicId = comp.PlayCustomUIMusic("fire", 0.5, 1, False)
result = comp.SetCustomMusicLoopById(musicId, False)
```

[返回接口索引](#接口索引)

## StopCustomMusic

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  按资源名称停止播放

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str&#124;None | 资源名称，省略时停止原生背景音乐，默认 `None` |
| fadeOutTime | float | 淡出秒数，0 表示立即停止，默认 `0` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
result = comp.StopCustomMusic("Music_Day", 0.3)
```

[返回接口索引](#接口索引)

## StopCustomMusicById

客户端

method in `mod.client.component.audioCustomCompClient.AudioCustomComponentClient`

- 描述

  停止指定的播放实例

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| musicId | str | 播放实例编号 |
| fadeOutTime | float | 淡出秒数，0 表示立即停止，默认 `0` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateCustomAudio(levelId)
musicId = comp.PlayCustomUIMusic("fire", 0.5, 1, False)
result = comp.StopCustomMusicById(musicId)
```

[返回接口索引](#接口索引)

## Log

服务端、客户端

method in `mod.server.component.logCompServer.LogComponentServer`

method in `mod.client.component.logCompClient.LogComponentClient`

- 描述

  向 Unity 控制台及玩家日志输出消息

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| message | str | 日志内容 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateLog(levelId)
comp.Log("测试")
```

[返回接口索引](#接口索引)

## LogWarning

服务端、客户端

method in `mod.server.component.logCompServer.LogComponentServer`

method in `mod.client.component.logCompClient.LogComponentClient`

- 描述

  向 Unity 输出警告

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| message | str | 警告内容 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateLog(levelId)
comp.LogWarning("测试")
```

[返回接口索引](#接口索引)

## LogError

服务端、客户端

method in `mod.server.component.logCompServer.LogComponentServer`

method in `mod.client.component.logCompClient.LogComponentClient`

- 描述

  记录错误，不会暂停当前对局

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| message | str | 错误内容 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.server.extraServerApi as serverApi
levelId = serverApi.GetLevelId()
factory = serverApi.GetEngineCompFactory()
comp = factory.CreateLog(levelId)
comp.LogError("测试")
```

[返回接口索引](#接口索引)

## CreateTextBoardInWorld

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  创建文字面板

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| text | str | 面板文字 |
| textColor | tuple[float, float, float, float] | RGBA 分量，范围 0 到 1 |
| boardColor | tuple&#124;None | 背景 RGBA，省略时为黑色，默认 `None` |
| faceCamera | bool | 是否始终面向屏幕，默认 `True` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;None | 面板编号，失败返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
result = comp.CreateTextBoardInWorld("修改后的文字", (1, 1, 0, 1), None, True)
```

[返回接口索引](#接口索引)

## RemoveTextBoard

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  删除文字面板

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.RemoveTextBoard(boardId)
```

[返回接口索引](#接口索引)

## SetBoardBackgroundColor

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  设置面板背景色

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| backgroundColor | tuple[float, float, float, float] | RGBA 分量，范围 0 到 1 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardBackgroundColor(boardId, (0, 0, 0, 0.7))
```

[返回接口索引](#接口索引)

## SetBoardBindEntity

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  绑定实体或本地指针

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| bindEntityId | int&#124;str&#124;None | 目标实例，传 None 解除绑定 |
| offset | tuple[float, float] | 偏移或解绑后的绝对坐标，默认 `(0, 0)` |
| rot | float | 顺时针角度，默认 `0` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardBindEntity(boardId, entityId)
```

[返回接口索引](#接口索引)

## SetBoardDepthTest

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  设置遮挡关系

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| depthTest | bool | 开启时绘制在实体后方 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardDepthTest(boardId, False)
```

[返回接口索引](#接口索引)

## SetBoardFaceCamera

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  设置是否保持正向

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| faceCamera | bool | 是否始终面向屏幕，默认 `True` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardFaceCamera(boardId)
```

[返回接口索引](#接口索引)

## SetBoardPos

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  设置面板位置，已绑定时为相对偏移

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| pos | tuple[float, float] | 二维画布坐标 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardPos(boardId, (214, 128))
```

[返回接口索引](#接口索引)

## SetBoardRot

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  设置旋转角，关闭朝向屏幕后生效

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| rot | float | 顺时针角度 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardRot(boardId, 30)
```

[返回接口索引](#接口索引)

## SetBoardScale

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  设置面板缩放

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| scale | tuple[float, float] | 横纵缩放，均需大于零 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardScale(boardId, (2, 2))
```

[返回接口索引](#接口索引)

## SetBoardTextColor

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  设置文字颜色

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 面板编号 |
| textColor | tuple[float, float, float, float] | RGBA 分量，范围 0 到 1 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 设置是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetBoardTextColor(boardId, (1, 1, 0, 1))
```

[返回接口索引](#接口索引)

## SetText 文字面板

客户端

method in `mod.client.component.textBoardCompClient.TextBoardComponentClient`

- 描述

  修改文字面板内容

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| boardId | int | 文字面板 ID |
| text | str | 文字内容 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 是否修改成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateTextBoard(levelId)
boardId = comp.CreateTextBoardInWorld("初始文字", (0.5, 0.4, 0.3, 0.8), (0, 0, 0, 1), True)
if boardId is not None:
    comp.SetText(boardId, "修改后的文字")
```

[返回接口索引](#接口索引)

## AddBoxShape

客户端

method in `mod.client.component.drawingCompClient.DrawingCompClient`

- 描述

  新建矩形

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| pos | tuple[float, float] | 画布坐标 (x, y) |
| scale | tuple[float, float] | 宽和高，默认 `(1, 1)` |
| color | tuple[float, float, float] | RGB 颜色，分量范围 0 到 1，默认 `(1, 1, 1)` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| DrawingShapeCompClient&#124;None | 可继续修改的图形，参数无效时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddBoxShape((214, 128), (1, 0.8, 0.2))
```

[返回接口索引](#接口索引)

## AddLineShape

客户端

method in `mod.client.component.drawingCompClient.DrawingCompClient`

- 描述

  新建线段

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| startPos | tuple[float, float] | 画布坐标 (x, y) |
| endPos | tuple[float, float] | 画布坐标 (x, y) |
| color | tuple[float, float, float] | RGB 颜色，分量范围 0 到 1，默认 `(1, 1, 1)` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| DrawingShapeCompClient&#124;None | 可继续修改的图形，参数无效时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddLineShape((180, 110), (350, 240), (1, 0.8, 0.2))
```

[返回接口索引](#接口索引)

## AddArrowShape

客户端

method in `mod.client.component.drawingCompClient.DrawingCompClient`

- 描述

  新建箭头

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| startPos | tuple[float, float] | 画布坐标 (x, y) |
| endPos | tuple[float, float] | 画布坐标 (x, y) |
| color | tuple[float, float, float] | RGB 颜色，分量范围 0 到 1，默认 `(1, 1, 1)` |
| headSegmentsNum | int | 分段数，上限 512，默认 `20` |
| arrowHeadLength | float | 箭头长度，默认 `1` |
| radius | float | 半径，默认 `0.5` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| DrawingShapeCompClient&#124;None | 可继续修改的图形，参数无效时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddArrowShape((180, 110), (350, 240), (1, 0.8, 0.2))
```

[返回接口索引](#接口索引)

## AddCircleShape

客户端

method in `mod.client.component.drawingCompClient.DrawingCompClient`

- 描述

  新建圆

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| pos | tuple[float, float] | 画布坐标 (x, y) |
| radius | float | 半径 |
| color | tuple[float, float, float] | RGB 颜色，分量范围 0 到 1，默认 `(1, 1, 1)` |
| segmentsNum | int | 分段数，上限 512，默认 `20` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| DrawingShapeCompClient&#124;None | 可继续修改的图形，参数无效时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddCircleShape((214, 128), 100, (1, 0.8, 0.2))
```

[返回接口索引](#接口索引)

## AddSphereShape

客户端

method in `mod.client.component.drawingCompClient.DrawingCompClient`

- 描述

  新建球体线框投影

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| pos | tuple[float, float] | 画布坐标 (x, y) |
| radius | float | 半径 |
| color | tuple[float, float, float] | RGB 颜色，分量范围 0 到 1，默认 `(1, 1, 1)` |
| segmentsNum | int | 分段数，上限 512，默认 `20` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| DrawingShapeCompClient&#124;None | 可继续修改的图形，参数无效时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddSphereShape((214, 128), 100, (1, 0.8, 0.2))
```

[返回接口索引](#接口索引)

## AddTextShape

客户端

method in `mod.client.component.drawingCompClient.DrawingCompClient`

- 描述

  新建文字

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| pos | tuple[float, float] | 画布坐标 (x, y) |
| text | str | 文本内容 |
| color | tuple[float, float, float] | RGB 颜色，分量范围 0 到 1，默认 `(1, 1, 1)` |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| DrawingShapeCompClient&#124;None | 可继续修改的图形，参数无效时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.AddTextShape((214, 128), "修改后的文字", (1, 0.8, 0.2))
```

[返回接口索引](#接口索引)

## RemoveAll

客户端

method in `mod.client.component.drawingCompClient.DrawingCompClient`

- 描述

  清除本局全部绘图

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
result = comp.RemoveAll()
```

[返回接口索引](#接口索引)

## GetBoxScale

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的矩形大小

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| tuple[float, float]&#124;None | 矩形大小，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddBoxShape((214, 128), (80, 80))
result = shape.GetBoxScale()
```

[返回接口索引](#接口索引)

## SetBoxScale

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的矩形大小

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| scale | tuple[float, float] | 宽和高 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddBoxShape((214, 128), (80, 80))
result = shape.SetBoxScale((2, 2))
```

[返回接口索引](#接口索引)

## GetColor

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的颜色

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| tuple[float, float, float]&#124;None | 颜色，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetColor()
```

[返回接口索引](#接口索引)

## SetColor

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的颜色

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| color | tuple[float, float, float] | RGB 颜色，分量范围 0 到 1 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetColor((1, 0.8, 0.2))
```

[返回接口索引](#接口索引)

## GetEndPos

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的终点

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| tuple[float, float]&#124;None | 终点，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetEndPos()
```

[返回接口索引](#接口索引)

## SetEndPos

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的终点

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| endPos | tuple[float, float] | 画布坐标 (x, y) |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetEndPos((350, 240))
```

[返回接口索引](#接口索引)

## GetLength

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的箭头长度

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| float&#124;None | 箭头长度，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetLength()
```

[返回接口索引](#接口索引)

## SetLength

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的箭头长度

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| length | float | 箭头长度 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetLength(16)
```

[返回接口索引](#接口索引)

## GetPos 绘图对象

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的位置或起点

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| tuple[float, float]&#124;None | 位置或起点，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetPos()
```

[返回接口索引](#接口索引)

## SetPos 绘图对象

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的位置或起点

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| pos | tuple[float, float] | 画布坐标 (x, y) |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetPos((214, 128))
```

[返回接口索引](#接口索引)

## GetPriority

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的优先级

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;None | 优先级，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetPriority()
```

[返回接口索引](#接口索引)

## SetPriority

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的优先级

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| priority | int | 越大越靠前 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetPriority(1)
```

[返回接口索引](#接口索引)

## GetRadius

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的半径

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| float&#124;None | 半径，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetRadius()
```

[返回接口索引](#接口索引)

## SetRadius

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的半径

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| radius | float | 半径 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetRadius(100)
```

[返回接口索引](#接口索引)

## GetSegments

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的分段数

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;None | 分段数，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetSegments()
```

[返回接口索引](#接口索引)

## SetSegments

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的分段数

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| segments | int | 分段数，上限 512 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetSegments(20)
```

[返回接口索引](#接口索引)

## GetText

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的文字

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| str&#124;None | 文字，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddTextShape((214, 128), "测试")
result = shape.GetText()
```

[返回接口索引](#接口索引)

## SetText 绘图对象

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的文字

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| text | str | 文本内容 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddTextShape((214, 128), "测试")
result = shape.SetText("修改后的文字")
```

[返回接口索引](#接口索引)

## GetType

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的类型

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int&#124;None | 类型，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetType()
```

[返回接口索引](#接口索引)

## GetVisible

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  读取图形的可见性

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool&#124;None | 可见性，图形失效或不适用时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.GetVisible()
```

[返回接口索引](#接口索引)

## SetVisible 绘图对象

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  设置图形的可见性

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| visible | bool | 是否显示 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.SetVisible(True)
```

[返回接口索引](#接口索引)

## Remove

客户端

method in `mod.client.component.drawingShapeCompClient.DrawingShapeCompClient`

- 描述

  删除当前图形

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
levelId = clientApi.GetLevelId()
factory = clientApi.GetEngineCompFactory()
comp = factory.CreateDrawing(levelId)
shape = comp.AddArrowShape((214, 128), (350, 128))
result = shape.Remove()
```

[返回接口索引](#接口索引)

## instance

客户端

method in `mod.client.ui.NativeScreenManager.NativeScreenManager`

- 描述

  获取本次运行的屏幕管理器

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| NativeScreenManager | 屏幕管理器 |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetNativeScreenManagerCls().instance()
```

[返回接口索引](#接口索引)

## RegisterScreenProxy

客户端

method in `mod.client.ui.NativeScreenManager.NativeScreenManager`

- 描述

  注册原生界面代理，创建界面时生效

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| screenName | str | 完整界面名，目前支持 ha.main |
| proxyClassName | str | 以行为包为根的代理类路径 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 重复注册、类无效或界面名未知时返回 False |

- 示例

```python
import mod.client.extraClientApi as clientApi
result = clientApi.GetNativeScreenManagerCls().instance().RegisterScreenProxy("ha.main", "scripts.proxy.MainProxy")
```

[返回接口索引](#接口索引)

## UnRegisterScreenProxy

客户端

method in `mod.client.ui.NativeScreenManager.NativeScreenManager`

- 描述

  取消注册，下一次创建界面时生效

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| screenName | str | 完整界面名 |
| proxyClassName | str | 代理类路径 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
clientApi.GetNativeScreenManagerCls().instance().UnRegisterScreenProxy("ha.main", "scripts.proxy.MainProxy")
```

[返回接口索引](#接口索引)

## GetScreenNode

客户端

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

- 描述

  获取原生界面

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| ScreenNode | 当前代理绑定的界面节点 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
result = self.GetScreenNode()
```

[返回接口索引](#接口索引)

## OnCreate

客户端

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

- 描述

  界面创建时执行

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
def OnCreate(self):
    pass
```

[返回接口索引](#接口索引)

## OnTick

客户端

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

- 描述

  原生界面每次渲染前执行，包括暂停期间

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
def OnTick(self):
    pass
```

[返回接口索引](#接口索引)

## OnDestroy

客户端

method in `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy`

- 描述

  界面销毁前执行

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
def OnDestroy(self):
    pass
```

[返回接口索引](#接口索引)

## GetBaseUIControl

客户端

method in `mod.client.ui.screenNode.ScreenNode`

- 描述

  按路径获取原生控件

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| path | str | 例如 /pause 或 /sun |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| BaseUIControl&#124;None | 控件不存在或界面已关闭时返回 None |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
result = self.GetScreenNode().GetBaseUIControl("/sun")
```

[返回接口索引](#接口索引)

## SetVisible 界面控件

客户端

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

- 描述

  设置控件是否参与绘制和点击检测

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| visible | bool | True 表示按界面条件显示 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetVisible(True)
```

[返回接口索引](#接口索引)

## SetPosition

客户端

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

- 描述

  移动控件中心和点击区域

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| position | tuple[float, float] | 从画布左上角起算的横纵坐标 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetPosition((214, 128))
```

[返回接口索引](#接口索引)

## SetSize

客户端

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

- 描述

  修改控件尺寸

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| size | tuple[float, float] | 宽、高 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetSize((160, 48))
```

[返回接口索引](#接口索引)

## SetText 界面控件

客户端

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

- 描述

  覆盖标签或按钮的文本

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| text | str&#124;None | 新文字，传 None 恢复动态文字 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetText("修改后的文字")
```

[返回接口索引](#接口索引)

## SetSprite

客户端

method in `mod.client.ui.controls.baseUIControl.BaseUIControl`

- 描述

  修改图片或按钮贴图

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| texture | str | 原生资源包 textures 下不含扩展名的图片名 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| bool | 操作是否成功 |

- 示例

```python
import mod.client.extraClientApi as clientApi
# 在对应的系统、行为或界面代理方法中使用
control = self.GetScreenNode().GetBaseUIControl("/sun")
result = control.SetSprite("button_normal")
```

[返回接口索引](#接口索引)

## Open

服务端、客户端

method in `sqlite3`

- 描述

  打开当前模组的独立连接。两端分别打开，访问同一个 ModData/命名空间.db3 文件。请在系统初始化或模组回调中使用。 游戏内的 `import sqlite3` 和 `from mod.common import sqlite` 指向同一份 C# 绑定。`connect()` 为无参别名，不接收文件路径。可用 `db.execute(sql, 参数元组).fetchone()` 读取一行元组，或用 `fetchall()` 读取剩余行。SQL 执行失败、数据库忙或连接归属不符时抛出 ValueError。避免跨帧长事务。

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| SQLiteConnection | 本端的 sqlite-net 连接 |

- 示例

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db, db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    db.Execute("INSERT OR REPLACE INTO settings VALUES (?, ?)", "volume", 80)
    print(db.ExecuteScalar("SELECT value FROM settings WHERE name=?", "volume"))
```

[返回接口索引](#接口索引)

## Execute

服务端、客户端

method in `sqlite3.SQLiteConnection`

- 描述

  执行一条写入语句。事务外自动提交。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| sql | str | 单条 SQL 语句，位置参数用问号表示 |
| *args | int、float、str、bytes、bool 或 None | 按出现顺序逐个传入，布尔值存为 1 或 0 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| int | SQLite 报告的变更行数，建表等语句不使用这个值 |

- 示例

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    db.Execute("INSERT OR REPLACE INTO settings VALUES (?, ?)", "volume", 60)
```

[返回接口索引](#接口索引)

## Query

服务端、客户端

method in `sqlite3.SQLiteConnection`

- 描述

  查询多行，使用列名作为键。请为重名列设置不同别名。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| sql | str | 单条 SQL 语句，位置参数用问号表示 |
| *args | int、float、str、bytes、bool 或 None | 按出现顺序逐个传入，布尔值存为 1 或 0 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| list[dict] | 按查询顺序排列的行，无结果时返回空列表 |

- 示例

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    rows = db.Query("SELECT name, value FROM settings WHERE value > ?", 30)
```

[返回接口索引](#接口索引)

## ExecuteScalar

服务端、客户端

method in `sqlite3.SQLiteConnection`

- 描述

  读取查询结果的首行首列。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| sql | str | 单条 SQL 语句，位置参数用问号表示 |
| *args | int、float、str、bytes、bool 或 None | 按出现顺序逐个传入，布尔值存为 1 或 0 |

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| object 或 None | 首个值，空结果或 SQL NULL 返回 None |

- 示例

```python
import sqlite3
from contextlib import closing
with closing(sqlite3.Open()) as db:
    db.Execute("CREATE TABLE IF NOT EXISTS settings (name TEXT PRIMARY KEY, value INTEGER)")
    value = db.ExecuteScalar("SELECT value FROM settings WHERE name=?", "volume")
```

[返回接口索引](#接口索引)

## BeginTransaction

服务端、客户端

method in `sqlite3.SQLiteConnection`

- 描述

  开始一个事务。也可以用 with db 管理事务，正常退出时提交，发生异常时回滚。退出事务后仍需关闭连接。

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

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

[返回接口索引](#接口索引)

## Commit

服务端、客户端

method in `sqlite3.SQLiteConnection`

- 描述

  提交当前事务，使另一端可以读取已提交的数据。

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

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

[返回接口索引](#接口索引)

## Rollback

服务端、客户端

method in `sqlite3.SQLiteConnection`

- 描述

  撤销当前事务中尚未提交的修改。

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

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

[返回接口索引](#接口索引)

## Close

服务端、客户端

method in `sqlite3.SQLiteConnection`

- 描述

  释放连接，未提交的事务会回滚。重复关闭没有副作用。

- 参数

无

- 返回值

| 数据类型 | 说明 |
| :--- | :--- |
| None | 无返回值 |

- 示例

```python
import sqlite3
db = sqlite3.Open()
try:
    print(db.ExecuteScalar("SELECT 1"))
finally:
    db.Close()
```

[返回接口索引](#接口索引)
