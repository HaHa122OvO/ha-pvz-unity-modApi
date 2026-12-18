# 事件索引

**简体中文** · [English](PvZ-Events.en.md)

[开发指南](./PvZ-ModAPI.md) · [接口索引](./PvZ-Interfaces.md) · [监听示例](#监听事件)

[C# 服务端事件](#c-服务端事件) · [C# 客户端事件](#c-客户端事件) · [Python SDK 调度事件](#python-sdk-调度事件) · [内置包战斗事件](#内置包战斗事件)

## C# 服务端事件

| 事件名 | 接收端 | 触发时机 |
| :--- | :--- | :--- |
| [`AddServerPlayerEvent`](#addserverplayerevent) | 服务端 | 服务端系统注册后玩家加入，此时已在玩家列表中 |
| [`ClientLoadAddonsFinishServerEvent`](#clientloadaddonsfinishserverevent) | 服务端 | 收到客户端脚本就绪的 TCP 通知，每次连接仅触发一次 |
| [`PlayerIntendLeaveServerEvent`](#playerintendleaveserverevent) | 服务端 | 玩家即将离开，此时仍可查询玩家 |
| [`DelServerPlayerEvent`](#delserverplayerevent) | 服务端 | 玩家已从服务端列表中移除 |
| [`OnMobHitMobServerEvent`](#onmobhitmobserverevent) | 服务端 | 开启检测后本端逻辑步检测到重叠，玩家按指针位置计算 |
| [`WillAddEffectServerEvent`](#willaddeffectserverevent) | 服务端 | 在效果生效前同步触发，可以取消 |
| [`AddEffectServerEvent`](#addeffectserverevent) | 服务端 | 首次获得持续效果或结算瞬时效果后触发 |
| [`RefreshEffectServerEvent`](#refresheffectserverevent) | 服务端 | 等级更高或同级时长更长时刷新，单独切换粒子不触发 |
| [`RemoveEffectServerEvent`](#removeeffectserverevent) | 服务端 | 效果到期、主动移除或实体被清理时触发 |
| [`LevelFinishedEvent`](#levelfinishedevent) | 服务端 | C# 确认胜负后同步通知，胜利时已提交奖励 |
| [`LoadServerAddonScriptsAfter`](#loadserveraddonscriptsafter) | 服务端 | 首次完成模组初始化，无参，关卡重开不重复触发 |
| [`ServerSpawnMobEvent`](#serverspawnmobevent) | 服务端 | 波次或脚本生成敌人时 |
| [`AddEntityServerEvent`](#addentityserverevent) | 服务端 | 新实体进入服务端实例表后触发 |
| [`EntityRemoveEvent`](#entityremoveevent) | 服务端 | 删除、死亡、铲除、转化、越界或清场 |
| [`EntityTickServerEvent`](#entitytickserverevent) | 服务端 | 仅已加入白名单的类型触发 |
| [`PlantBeforeEvent`](#plantbeforeevent) | 服务端 | 初始布阵和玩家种植前 |
| [`PlantAfterEvent`](#plantafterevent) | 服务端 | 写入棋盘后，额外提供 entityId |
| [`SunChangeEvent`](#sunchangeevent) | 服务端 | 阳光余额实际改变后 |
| [`EntityAttackEvent`](#entityattackevent) | 服务端 | 远程、啃咬、跳砸动作开始 |
| [`SpawnProjectileServerEvent`](#spawnprojectileserverevent) | 服务端 | 发射或点燃转化后 |
| [`ProjectileDoHitEffectEvent`](#projectiledohiteffectevent) | 服务端 | 弹体命中前 |
| [`DamageEvent`](#damageevent) | 服务端 | 原始伤害 |
| [`ActuallyHurtServerEvent`](#actuallyhurtserverevent) | 服务端 | 计算受击保护后、扣血前 |
| [`HealthChangeBeforeServerEvent`](#healthchangebeforeserverevent) | 服务端 | 当前或最大血量变化前 |
| [`HealthChangeServerEvent`](#healthchangeserverevent) | 服务端 | 当前血量已改变 |
| [`ActorHurtServerEvent`](#actorhurtserverevent) | 服务端 | 受到实际伤害后 |
| [`MobDieEvent`](#mobdieevent) | 服务端 | 生命值归零后、移除前 |

## C# 客户端事件

| 事件名 | 接收端 | 触发时机 |
| :--- | :--- | :--- |
| [`RemoveEntityClientEvent`](#removeentityclientevent) | 客户端 | 本地实体或服务端实体镜像被移除，先于 LeaveEntityClientEvent |
| [`OnMobHitMobClientEvent`](#onmobhitmobclientevent) | 客户端 | 开启检测后本端逻辑步检测到重叠，玩家按指针位置计算 |
| [`LevelFinishedEvent`](#levelfinishedevent) | 客户端 | 通过 TCP 收到结算结果后在主线程通知 |
| [`LoadClientAddonScriptsAfter`](#loadclientaddonscriptsafter) | 客户端 | 首次完成客户端脚本初始化，无参 |
| [`AddEntityClientEvent`](#addentityclientevent) | 客户端 | 客户端收到可见实体时触发，纯客户端实体不提供 isBaby 字段 |
| [`LeaveEntityClientEvent`](#leaveentityclientevent) | 客户端 | 实体离开本地可见集合 |
| [`HealthChangeClientEvent`](#healthchangeclientevent) | 客户端 | 当前血量变化后 |
| [`GameRenderTickEvent`](#gamerendertickevent) | 客户端 | 每个 Unity 渲染帧开始时一次，无参 |
| [`GetEntityByCoordEvent`](#getentitybycoordevent) | 客户端 | 主指针按下，无参 |
| [`GetEntityByCoordReleaseClientEvent`](#getentitybycoordreleaseclientevent) | 客户端 | 主指针松开或取消，无参 |
| [`TapBeforeClientEvent`](#tapbeforeclientevent) | 客户端 | 未达到长按阈值时松开 |
| [`HoldBeforeClientEvent`](#holdbeforeclientevent) | 客户端 | 持续按住达到 0.4 秒时一次 |
| [`TapOrHoldReleaseClientEvent`](#taporholdreleaseclientevent) | 客户端 | 松开通知 |
| [`UiInitFinished`](#uiinitfinished) | 客户端 | 原生界面框架首次完成初始化，无参 |
| [`PushScreenEvent`](#pushscreenevent) | 客户端 | 主界面、暂停或胜负弹窗入栈 |
| [`PopScreenEvent`](#popscreenevent) | 客户端 | 出栈前，参数指向正在关闭的界面 |
| [`PopScreenAfterClientEvent`](#popscreenafterclientevent) | 客户端 | 出栈后，参数指向新的栈顶界面 |
| [`ScreenSizeChangedClientEvent`](#screensizechangedclientevent) | 客户端 | 实际窗口像素尺寸变化 |
| [`PlayMusicClientEvent`](#playmusicclientevent) | 客户端 | 播放背景音乐前 |
| [`OnMusicStopClientEvent`](#onmusicstopclientevent) | 客户端 | 音乐或自定义音效停止后触发 |
| [`PlaySoundClientEvent`](#playsoundclientevent) | 客户端 | 播放音效前 |

## Python SDK 调度事件

| 事件名 | 接收端 | 触发时机 |
| :--- | :--- | :--- |
| [`LevelModLoadedEvent`](#levelmodloadedevent) | 服务端、客户端 | 每局就绪时各触发一次，含 `levelId` |
| [`GameInputEvent`](#gameinputevent) | 客户端 | 每个 Unity 帧开始，输入组件已更新，无参数 |
| [`OnScriptTickServer`](#onscripttickserver) | 服务端 | 每个逻辑步在服务端系统 Update 前，无参数 |
| [`OnScriptTickClient`](#onscripttickclient) | 客户端 | 每个逻辑步在客户端系统 Update 前，无参数 |
| [`GameStateSyncEvent`](#gamestatesyncevent) | 服务端 | 输入、逻辑步或实体状态改变后，准备向客户端同步本帧数据时触发 |
| [`GameDrawEvent`](#gamedrawevent) | 客户端 | 每帧提交原生画面，无参数 |
| [`GameRenderAfterEvent`](#gamerenderafterevent) | 客户端 | 关卡画面提交完毕后叠加自定义 UI，无参数 |

## 内置包战斗事件

| 事件名 | 接收端 | 触发时机 |
| :--- | :--- | :--- |
| [`core:planted`](#coreplanted) | 服务端 | 植物写入格子后 |
| [`core:level_started`](#corelevel_started) | 服务端 | 初始植物、零秒敌人和初始阳光就绪，处于 ready 状态 |
| [`core:hit`](#corehit) | 服务端 | 弹体命中，伤害结算前 |
| [`core:before_damage`](#corebefore_damage) | 服务端 | 扣血前，可修改 `args["amount"]` |
| [`core:removed`](#coreremoved) | 服务端 | 已从实例表移除 |

## 监听事件

47 个引擎事件、7 个 SDK 调度事件和 5 个内置包战斗事件都在对应端监听。服务端事件在战斗进程处理，客户端事件在 Unity 主线程处理。跨端通知经 C# 本机 TCP 异步送达，本端事件可同步返回取消标记或伤害值。监听时使用本端的引擎命名空间和系统名。监听模组发来的跨端消息时，来源填写发送方的命名空间和系统名，见[双端通信](./PvZ-ModAPI.md#双端通信)。

在系统初始化时调用 [`ListenForEvent`](./PvZ-Interfaces.md#listenforevent)。参数栏写“无”的回调只接收 `self`，其余回调另接收一个字典。引擎事件中的实体 ID 为字符串，缺省来源为 `"-1"`，内置包 `core:*` 事件中的实体 ID 为整数。组件工厂接受这两种类型。

位置使用[二维画布坐标](./PvZ-ModAPI.md#二维坐标及运行限制)，只传递横坐标和纵坐标。指针事件的 `duration` 按实际秒数计算，不受倍速影响。原生音效位置默认为 `(0, 0)`。

下面的服务端系统禁止在最后一列种植，并将弹体造成的实际伤害翻倍。

```python
import mod.server.extraServerApi as serverApi


class Rules(serverApi.GetServerSystemCls()):
    def __init__(self, namespace, systemName):
        super().__init__(namespace, systemName)
        ns = serverApi.GetEngineNamespace()
        engine = serverApi.GetEngineSystemName()
        self.ListenForEvent(ns, engine, "PlantBeforeEvent", self, self.OnPlant)
        self.ListenForEvent(ns, engine, "ActuallyHurtServerEvent", self, self.OnHurt)

    def OnPlant(self, args):
        if args["col"] == 8:
            args["cancel"] = True

    def OnHurt(self, args):
        if args["cause"] == "projectile":
            args["damage"] *= 2
```

## AddServerPlayerEvent

服务端

- 描述

  服务端系统注册后玩家加入，此时已在玩家列表中

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 玩家或实体 ID |
| isTransfer | bool | 是否转服，单机为 False |
| isReconnect | bool | 是否重连，当前为 False |
| isPeUser | bool | 是否来自移动端 |
| transferParam | str | 转服参数，单机为空字符串 |
| uid | int | 离线占位值 0 |
| proxyId | int | 无代理时为 0 |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["id"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "AddServerPlayerEvent", self, OnEvent)
```

## ClientLoadAddonsFinishServerEvent

服务端

- 描述

  收到客户端脚本就绪的 TCP 通知，每次连接仅触发一次

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| playerId | str | 本机玩家 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["playerId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ClientLoadAddonsFinishServerEvent", self, OnEvent)
```

## PlayerIntendLeaveServerEvent

服务端

- 描述

  玩家即将离开，此时仍可查询玩家

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| playerId | str | 本机玩家 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["playerId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "PlayerIntendLeaveServerEvent", self, OnEvent)
```

## DelServerPlayerEvent

服务端

- 描述

  玩家已从服务端列表中移除

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 玩家或实体 ID |
| isTransfer | bool | 是否转服，单机为 False |
| uid | int | 离线占位值 0 |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["id"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "DelServerPlayerEvent", self, OnEvent)
```

## RemoveEntityClientEvent

客户端

- 描述

  本地实体或服务端实体镜像被移除，先于 LeaveEntityClientEvent

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 玩家或实体 ID |

- 示例

```python
import mod.client.extraClientApi as clientApi

def OnEvent(args):
    print(args["id"])

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "RemoveEntityClientEvent", self, OnEvent)
```

## OnMobHitMobServerEvent

服务端

- 描述

  开启检测后本端逻辑步检测到重叠，玩家按指针位置计算

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| mobId | str | 已开启检测的玩家或生物 ID |
| hittedMobList | list[str] | 本步重叠的目标 ID 列表 |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["mobId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "OnMobHitMobServerEvent", self, OnEvent)
```

## OnMobHitMobClientEvent

客户端

- 描述

  开启检测后本端逻辑步检测到重叠，玩家按指针位置计算

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| mobId | str | 已开启检测的玩家或生物 ID |
| hittedMobList | list[str] | 本步重叠的目标 ID 列表 |

- 示例

```python
import mod.client.extraClientApi as clientApi

def OnEvent(args):
    print(args["mobId"])

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "OnMobHitMobClientEvent", self, OnEvent)
```

## WillAddEffectServerEvent

服务端

- 描述

  在效果生效前同步触发，可以取消

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 目标实体 ID |
| effectName | str | 状态效果标识符 |
| effectDuration | int | 持续或剩余秒数，向上取整 |
| effectAmplifier | int | 额外等级，0 表示一级 |
| cancel | bool | 设为 True 取消本次添加或刷新 |
| damage | float | 瞬时效果预计伤害，实际扣血可能不同 |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "WillAddEffectServerEvent", self, OnEvent)
```

## AddEffectServerEvent

服务端

- 描述

  首次获得持续效果或结算瞬时效果后触发

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 目标实体 ID |
| effectName | str | 状态效果标识符 |
| effectDuration | int | 持续或剩余秒数，向上取整 |
| effectAmplifier | int | 额外等级，0 表示一级 |
| damage | float | 瞬时效果实际扣血，持续效果为 0 |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "AddEffectServerEvent", self, OnEvent)
```

## RefreshEffectServerEvent

服务端

- 描述

  等级更高或同级时长更长时刷新，单独切换粒子不触发

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 目标实体 ID |
| effectName | str | 状态效果标识符 |
| effectDuration | int | 持续或剩余秒数，向上取整 |
| effectAmplifier | int | 额外等级，0 表示一级 |
| damage | float | 瞬时效果实际扣血，持续效果为 0 |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "RefreshEffectServerEvent", self, OnEvent)
```

## RemoveEffectServerEvent

服务端

- 描述

  效果到期、主动移除或实体被清理时触发

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 目标实体 ID |
| effectName | str | 状态效果标识符 |
| effectDuration | int | 持续或剩余秒数，向上取整 |
| effectAmplifier | int | 额外等级，0 表示一级 |

- 示例

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "RemoveEffectServerEvent", self, OnEvent)
```

## LevelFinishedEvent

服务端、客户端

- 描述

  C# 确认本局胜负后派发。胜利时先提交进度与解锁奖励。每局每端各收到一次，重开后重新计数。服务端在战斗进程同步接收，客户端经 TCP 在主线程接收。事件不可取消，处理时以本次参数为准。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 与 GetLevelId() 一致的关卡实例标识 |
| day | int | 白天关卡序号 1 至 10，独立调试关为 0 |
| result | str | won 表示胜利，lost 表示失败 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在服务端系统初始化时注册
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "LevelFinishedEvent", self, self.OnFinished)

def OnFinished(self, args):
    print(args["levelId"], args["day"], args["result"])
```

```python
import mod.client.extraClientApi as clientApi

# 在客户端系统初始化时注册
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "LevelFinishedEvent", self, self.OnFinished)

def OnFinished(self, args):
    print("胜利" if args["result"] == "won" else "失败")
```

[返回事件索引](#事件索引)

## LoadServerAddonScriptsAfter

服务端

- 描述

  首次完成模组初始化，无参，关卡重开不重复触发

- 参数

无

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "LoadServerAddonScriptsAfter", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("LoadServerAddonScriptsAfter")
```

[返回事件索引](#事件索引)

## ServerSpawnMobEvent

服务端

- 描述

  波次或脚本生成敌人时。设置 cancel 可阻止生成

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| identifier | str | 带命名空间的实体标识符 |
| realIdentifier | str | 原始实体标识符 |
| type | int | 当前加载的类型编号 |
| baby | bool | 是否幼体，当前为 False |
| x | float | 画布横坐标 |
| y | float | 画布纵坐标 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ServerSpawnMobEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## AddEntityServerEvent

服务端

- 描述

  新实体进入服务端实例表后触发

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 实体实例编号 |
| entityId | str | 事件关联的实体 ID |
| identifier | str | 带命名空间的实体标识符 |
| engineTypeStr | str | 实体引擎类型标识符 |
| posX | float | 画布横坐标 |
| posY | float | 画布纵坐标 |
| x | float | 画布横坐标 |
| y | float | 画布纵坐标 |
| row | int | 从 0 开始的行号 |
| isBaby | bool | 是否幼体，当前为 False |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "AddEntityServerEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["id"])
```

[返回事件索引](#事件索引)

## EntityRemoveEvent

服务端

- 描述

  删除、死亡、铲除、转化、越界或清场

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 实体实例编号 |
| entityId | str | 事件关联的实体 ID |
| identifier | str | 带命名空间的实体标识符 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "EntityRemoveEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["id"])
```

[返回事件索引](#事件索引)

## EntityTickServerEvent

服务端

- 描述

  仅已加入白名单的类型触发。每个实体每游戏秒 20 次，游戏主逻辑仍为每秒 30 步。请先调用 [`AddEntityTickEventWhiteList`](./PvZ-Interfaces.md#addentitytickeventwhitelist) 登记实体类型。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| identifier | str | 带命名空间的实体标识符 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "EntityTickServerEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## PlantBeforeEvent

服务端

- 描述

  初始布阵和玩家种植前。设置 cancel 可阻止种植，阳光和冷却保持不变

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 带命名空间的实体标识符 |
| row | int | 从 0 开始的行号 |
| col | int | 从 0 开始的列号 |
| cost | int | 种植消耗的阳光 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "PlantBeforeEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["identifier"])
```

[返回事件索引](#事件索引)

## PlantAfterEvent

服务端

- 描述

  写入棋盘后，额外提供 entityId

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| identifier | str | 带命名空间的实体标识符 |
| row | int | 从 0 开始的行号 |
| col | int | 从 0 开始的列号 |
| cost | int | 种植消耗的阳光 |
| entityId | str | 事件关联的实体 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "PlantAfterEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["identifier"])
```

[返回事件索引](#事件索引)

## SunChangeEvent

服务端

- 描述

  阳光余额实际改变后

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| from | int | 变化前的值 |
| to | int | 变化后的值 |
| delta | int | 阳光增量，扣费时为负 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "SunChangeEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["from"])
```

[返回事件索引](#事件索引)

## EntityAttackEvent

服务端

- 描述

  远程、啃咬、跳砸动作开始。无锁定实体时 targetId 为 "-1"

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| targetId | str | 目标实体 ID，无目标时为 -1 |
| attackType | str | 攻击动作，如 bite 或 projectile |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "EntityAttackEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## SpawnProjectileServerEvent

服务端

- 描述

  发射或点燃转化后。转化保留原发射者

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| projectileId | str | 弹体实例 ID，无弹体时为 -1 |
| projectileIdentifier | str | 弹体类型标识符 |
| spawnerId | str | 发射者或伤害来源 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "SpawnProjectileServerEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["projectileId"])
```

[返回事件索引](#事件索引)

## ProjectileDoHitEffectEvent

服务端

- 描述

  弹体命中前。设置 cancel 可跳过本目标并保留弹体

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 实体实例编号 |
| srcId | str | 发射者或伤害来源 ID |
| hitTargetType | str | 当前为 ENTITY |
| targetId | str | 目标实体 ID，无目标时为 -1 |
| x | float | 画布横坐标 |
| y | float | 画布纵坐标 |
| hitFace | int | 未命中方块时为 -1 |
| blockPosX | int | 方块保留字段，当前为 0 |
| blockPosY | int | 方块保留字段，当前为 0 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ProjectileDoHitEffectEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["id"])
```

[返回事件索引](#事件索引)

## DamageEvent

服务端

- 描述

  原始伤害。可改 damage，零表示免伤

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| srcId | str | 发射者或伤害来源 ID |
| projectileId | str | 弹体实例 ID，无弹体时为 -1 |
| damage | float | 可修改，设为 0 表示免伤 |
| absorption | float | 吸收量，当前为 0 |
| cause | str | 伤害或死亡原因 |
| customTag | str | 脚本伤害携带的标签 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "DamageEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## ActuallyHurtServerEvent

服务端

- 描述

  计算受击保护后、扣血前。可改 damage。无效值保留原伤害

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| srcId | str | 发射者或伤害来源 ID |
| projectileId | str | 弹体实例 ID，无弹体时为 -1 |
| damage | float | 可修改，设为 0 表示免伤 |
| invulnerableTime | int | 剩余受击保护帧数 |
| lastHurt | float | 保护期内已结算的伤害 |
| cause | str | 伤害或死亡原因 |
| customTag | str | 脚本伤害携带的标签 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ActuallyHurtServerEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## HealthChangeBeforeServerEvent

服务端

- 描述

  当前或最大血量变化前。设置 cancel 可取消

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| from | float | 变化前的值 |
| to | float | 变化后的值 |
| attribute | str | 属性名 |
| byScript | bool | 是否由脚本直接设置 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "HealthChangeBeforeServerEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## HealthChangeServerEvent

服务端

- 描述

  当前血量已改变

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| from | float | 变化前的值 |
| to | float | 变化后的值 |
| attribute | str | 属性名 |
| byScript | bool | 是否由脚本直接设置 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "HealthChangeServerEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## ActorHurtServerEvent

服务端

- 描述

  受到实际伤害后触发，不能改写结算结果

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| cause | str | 伤害或死亡原因 |
| damage | float | 伤害值 |
| absorbedDamage | float | 吸收量，当前为 0 |
| customTag | str | 脚本伤害携带的标签 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ActorHurtServerEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## MobDieEvent

服务端

- 描述

  生命值归零后、移除前。铲除和越界不会触发死亡

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 实体实例编号 |
| attacker | str | 攻击者 ID，无来源时为 -1 |
| cause | str | 伤害或死亡原因 |
| customTag | str | 脚本伤害携带的标签 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "MobDieEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["id"])
```

[返回事件索引](#事件索引)

## LoadClientAddonScriptsAfter

客户端

- 描述

  首次完成客户端脚本初始化，无参

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "LoadClientAddonScriptsAfter", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("LoadClientAddonScriptsAfter")
```

[返回事件索引](#事件索引)

## AddEntityClientEvent

客户端

- 描述

  客户端收到可见实体时触发，纯客户端实体不提供 isBaby 字段

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| id | str | 实体实例编号 |
| entityId | str | 事件关联的实体 ID |
| identifier | str | 带命名空间的实体标识符 |
| engineTypeStr | str | 实体引擎类型标识符 |
| posX | float | 画布横坐标 |
| posY | float | 画布纵坐标 |
| x | float | 画布横坐标 |
| y | float | 画布纵坐标 |
| row | int | 从 0 开始的行号 |
| isBaby | bool | 是否幼体，当前为 False |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "AddEntityClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["id"])
```

[返回事件索引](#事件索引)

## LeaveEntityClientEvent

客户端

- 描述

  实体离开本地可见集合。固定棋盘按移出关卡处理

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| playerId | str | 本地玩家 ID |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "LeaveEntityClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## HealthChangeClientEvent

客户端

- 描述

  当前血量变化后

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entityId | str | 事件关联的实体 ID |
| from | float | 变化前的值 |
| to | float | 变化后的值 |
| attribute | str | 属性名 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "HealthChangeClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entityId"])
```

[返回事件索引](#事件索引)

## GameRenderTickEvent

客户端

- 描述

  每个 Unity 渲染帧开始时一次，无参。包括暂停期间

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameRenderTickEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("GameRenderTickEvent")
```

[返回事件索引](#事件索引)

## GetEntityByCoordEvent

客户端

- 描述

  主指针按下，无参

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GetEntityByCoordEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("GetEntityByCoordEvent")
```

[返回事件索引](#事件索引)

## GetEntityByCoordReleaseClientEvent

客户端

- 描述

  主指针松开或取消，无参

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GetEntityByCoordReleaseClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("GetEntityByCoordReleaseClientEvent")
```

[返回事件索引](#事件索引)

## TapBeforeClientEvent

客户端

- 描述

  未达到长按阈值时松开。设置 cancel 可阻止默认点击。任一方向偏移超过 10 个画布单位时判定为拖动。长按只处理一次，松开时不再补发短按。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| x | float | 画布横坐标 |
| y | float | 画布纵坐标 |
| duration | float | 已按住的秒数 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "TapBeforeClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["x"])
```

[返回事件索引](#事件索引)

## HoldBeforeClientEvent

客户端

- 描述

  持续按住达到 0.4 秒时一次。设置 cancel 可阻止默认操作

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| x | float | 画布横坐标 |
| y | float | 画布纵坐标 |
| duration | float | 已按住的秒数 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "HoldBeforeClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["x"])
```

[返回事件索引](#事件索引)

## TapOrHoldReleaseClientEvent

客户端

- 描述

  松开通知

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| x | float | 画布横坐标 |
| y | float | 画布纵坐标 |
| duration | float | 已按住的秒数 |
| isHold | bool | 是否已判为长按 |
| canceled | bool | 是否因拖动或外部取消而结束 |
| cancel | bool | 释放时的取消标记 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "TapOrHoldReleaseClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["x"])
```

[返回事件索引](#事件索引)

## UiInitFinished

客户端

- 描述

  原生界面框架首次完成初始化，无参

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "UiInitFinished", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("UiInitFinished")
```

[返回事件索引](#事件索引)

## PushScreenEvent

客户端

- 描述

  主界面、暂停或胜负弹窗入栈。原生界面名包括 `ha.main`、`ha.paused`、`ha.won` 和 `ha.lost`。

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| screenDef | str | 完整界面名称 |
| screenName | str | 界面短名称 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PushScreenEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["screenDef"])
```

[返回事件索引](#事件索引)

## PopScreenEvent

客户端

- 描述

  出栈前，参数指向正在关闭的界面

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| screenDef | str | 完整界面名称 |
| screenName | str | 界面短名称 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PopScreenEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["screenDef"])
```

[返回事件索引](#事件索引)

## PopScreenAfterClientEvent

客户端

- 描述

  出栈后，参数指向新的栈顶界面。空栈时两个字段均为空字符串

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| screenDef | str | 完整界面名称 |
| screenName | str | 界面短名称 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PopScreenAfterClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["screenDef"])
```

[返回事件索引](#事件索引)

## ScreenSizeChangedClientEvent

客户端

- 描述

  实际窗口像素尺寸变化

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| beforeX | float | 改变前的窗口宽度或高度，单位为像素 |
| beforeY | float | 改变前的窗口宽度或高度，单位为像素 |
| afterX | float | 改变后的窗口宽度或高度，单位为像素 |
| afterY | float | 改变后的窗口宽度或高度，单位为像素 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "ScreenSizeChangedClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["beforeX"])
```

[返回事件索引](#事件索引)

## PlayMusicClientEvent

客户端

- 描述

  播放背景音乐前。可取消

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 声音资源名 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PlayMusicClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["name"])
```

[返回事件索引](#事件索引)

## OnMusicStopClientEvent

客户端

- 描述

  音乐或自定义音效停止后触发

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| musicName | str | 声音资源名 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "OnMusicStopClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["musicName"])
```

[返回事件索引](#事件索引)

## PlaySoundClientEvent

客户端

- 描述

  播放音效前。可取消

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| name | str | 声音资源名 |
| pos | tuple(float,float) | 二维播放位置 |
| volume | float | 音量 |
| pitch | float | 播放倍率 |
| cancel | bool | 设为 True 可取消本次默认操作 |

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PlaySoundClientEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["name"])
```

[返回事件索引](#事件索引)

## LevelModLoadedEvent

服务端、客户端

- 描述

  每局就绪时各触发一次，含 `levelId`

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| levelId | str | 关卡 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "LevelModLoadedEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["levelId"])
```

[返回事件索引](#事件索引)

## GameInputEvent

客户端

- 描述

  每个 Unity 帧开始，输入组件已更新，无参数

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameInputEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("GameInputEvent")
```

[返回事件索引](#事件索引)

## OnScriptTickServer

服务端

- 描述

  每个逻辑步在服务端系统 Update 前，无参数

- 参数

无

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "OnScriptTickServer", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("OnScriptTickServer")
```

[返回事件索引](#事件索引)

## OnScriptTickClient

客户端

- 描述

  每个逻辑步在客户端系统 Update 前，无参数

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "OnScriptTickClient", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("OnScriptTickClient")
```

[返回事件索引](#事件索引)

## GameStateSyncEvent

服务端

- 描述

  输入、逻辑步或实体状态改变后，准备向客户端同步本帧数据时触发

- 参数

无

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "GameStateSyncEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("GameStateSyncEvent")
```

[返回事件索引](#事件索引)

## GameDrawEvent

客户端

- 描述

  每帧提交原生画面，无参数

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameDrawEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("GameDrawEvent")
```

[返回事件索引](#事件索引)

## GameRenderAfterEvent

客户端

- 描述

  关卡画面提交完毕后叠加自定义 UI，无参数

- 参数

无

- 示例

```python
import mod.client.extraClientApi as clientApi

# 在系统初始化时注册监听
self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameRenderAfterEvent", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self):
    print("GameRenderAfterEvent")
```

[返回事件索引](#事件索引)

## core:planted

服务端

- 描述

  植物写入格子后。初始植物也会触发，时间早于本局的 `level_started`

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entity_id | int | 实例 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:planted", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entity_id"])
```

[返回事件索引](#事件索引)

## core:level_started

服务端

- 描述

  初始植物、零秒敌人和初始阳光就绪，处于 ready 状态

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| world | Battle | 本局战斗对象 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:level_started", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["world"])
```

[返回事件索引](#事件索引)

## core:hit

服务端

- 描述

  弹体命中，伤害结算前。两个值都是实例 ID

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| projectile | int | 弹体实例 ID |
| target | int | 目标实例 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:hit", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["projectile"])
```

[返回事件索引](#事件索引)

## core:before_damage

服务端

- 描述

  扣血前，可修改 `args["amount"]`。结算时负数按零处理。弹体伤害的 source 是弹体 ID

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| source | int | 伤害来源 ID |
| target | int | 目标实例 ID |
| amount | float | 可修改的伤害值 |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:before_damage", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["source"])
```

[返回事件索引](#事件索引)

## core:removed

服务端

- 描述

  已从实例表移除。死亡、铲除、弹体消失或转化都会触发。需提前缓存要保留的数据

- 参数

| 参数名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| entity_id | int | 实例 ID |

- 示例

```python
import mod.server.extraServerApi as serverApi

# 在系统初始化时注册监听
self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:removed", self, self.OnEvent)

# 在系统类中实现回调
def OnEvent(self, args):
    print(args["entity_id"])
```

[返回事件索引](#事件索引)
