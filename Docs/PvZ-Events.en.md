# Event index

[简体中文](PvZ-Events.md) · **English** · [Modding guide](PvZ-ModAPI.en.md) · [API index](PvZ-Interfaces.en.md)

Register listeners on the receiving side. Engine and built-in events use the namespace and system returned by GetEngineNamespace and GetEngineSystemName. Custom cross-side messages use the sending system as their source. A parameterless handler receives no dictionary. Only the synchronous hooks documented below support changes or cancellation.

## C# engine events

| Event | Side | Trigger |
| --- | --- | --- |
| [`AddServerPlayerEvent`](#addserverplayerevent) | Server | A player joins after system registration and is already listed |
| [`ClientLoadAddonsFinishServerEvent`](#clientloadaddonsfinishserverevent) | Server | The server receives client script readiness once per connection |
| [`PlayerIntendLeaveServerEvent`](#playerintendleaveserverevent) | Server | The player is still listed immediately before leaving |
| [`DelServerPlayerEvent`](#delserverplayerevent) | Server | The player has been removed from the server list |
| [`OnMobHitMobServerEvent`](#onmobhitmobserverevent) | Server | A local tick detects overlap after detection is enabled, using the pointer for the player |
| [`WillAddEffectServerEvent`](#willaddeffectserverevent) | Server | Before an effect is applied, cancellable |
| [`AddEffectServerEvent`](#addeffectserverevent) | Server | A timed effect starts or an instant effect resolves |
| [`RefreshEffectServerEvent`](#refresheffectserverevent) | Server | A higher level replaces the old level or an equal level lasts longer, excluding particle-only changes |
| [`RemoveEffectServerEvent`](#removeeffectserverevent) | Server | An effect expires, is removed explicitly or ends on entity removal |
| [`RemoveEntityClientEvent`](#removeentityclientevent) | Client | A local entity or mirror is removed before LeaveEntityClientEvent |
| [`OnMobHitMobClientEvent`](#onmobhitmobclientevent) | Client | A local tick detects overlap after detection is enabled, using the pointer for the player |
| [LevelFinishedEvent](#levelfinishedevent) | Server and client | C# confirms victory or defeat |
| [LoadServerAddonScriptsAfter](#loadserveraddonscriptsafter) | Server | Server initialization completes once per load, including all packs |
| [ServerSpawnMobEvent](#serverspawnmobevent) | Server | A wave or script requests a spawn |
| [AddEntityServerEvent](#addentityserverevent) | Server | The server inserts an entity into its instance table |
| [EntityRemoveEvent](#entityremoveevent) | Server | An entity leaves through removal, death, digging, transformation, breach or reset |
| [EntityTickServerEvent](#entitytickserverevent) | Server | An opted-in type ticks at 20 Hz |
| [PlantBeforeEvent](#plantbeforeevent) | Server | Before initial placement or player planting |
| [PlantAfterEvent](#plantafterevent) | Server | After placement, with the new entity ID |
| [SunChangeEvent](#sunchangeevent) | Server | The actual sun balance changes |
| [EntityAttackEvent](#entityattackevent) | Server | A ranged attack, bite or slam begins |
| [SpawnProjectileServerEvent](#spawnprojectileserverevent) | Server | A projectile spawns or transforms |
| [ProjectileDoHitEffectEvent](#projectiledohiteffectevent) | Server | Before impact |
| [DamageEvent](#damageevent) | Server | Inspect or replace raw damage |
| [ActuallyHurtServerEvent](#actuallyhurtserverevent) | Server | Modify damage after hurt protection but before health is deducted |
| [HealthChangeBeforeServerEvent](#healthchangebeforeserverevent) | Server | Before a health or maximum-health change |
| [HealthChangeServerEvent](#healthchangeserverevent) | Server | Current health changed |
| [ActorHurtServerEvent](#actorhurtserverevent) | Server | Damage was applied |
| [MobDieEvent](#mobdieevent) | Server | Health reached zero before removal |
| [LoadClientAddonScriptsAfter](#loadclientaddonscriptsafter) | Client | Client script initialization completes once |
| [AddEntityClientEvent](#addentityclientevent) | Client | A visible entity arrives |
| [LeaveEntityClientEvent](#leaveentityclientevent) | Client | An entity leaves the local visible set |
| [HealthChangeClientEvent](#healthchangeclientevent) | Client | Current health changed |
| [GameRenderTickEvent](#gamerendertickevent) | Client | Every Unity render frame including pauses |
| [GetEntityByCoordEvent](#getentitybycoordevent) | Client | The primary pointer goes down |
| [GetEntityByCoordReleaseClientEvent](#getentitybycoordreleaseclientevent) | Client | The primary pointer is released or canceled |
| [TapBeforeClientEvent](#tapbeforeclientevent) | Client | A short tap ends |
| [HoldBeforeClientEvent](#holdbeforeclientevent) | Client | A press reaches 0.4 seconds |
| [TapOrHoldReleaseClientEvent](#taporholdreleaseclientevent) | Client | The pointer is released after a tap or hold |
| [UiInitFinished](#uiinitfinished) | Client | Native UI initializes for the first time |
| [PushScreenEvent](#pushscreenevent) | Client | A screen enters the stack, including pause and result dialogs |
| [PopScreenEvent](#popscreenevent) | Client | A screen is about to close |
| [PopScreenAfterClientEvent](#popscreenafterclientevent) | Client | After a pop, the fields describe the new top |
| [ScreenSizeChangedClientEvent](#screensizechangedclientevent) | Client | The physical window changes size |
| [PlayMusicClientEvent](#playmusicclientevent) | Client | Before background music starts |
| [OnMusicStopClientEvent](#onmusicstopclientevent) | Client | Music or custom audio stops |
| [PlaySoundClientEvent](#playsoundclientevent) | Client | Before sound playback |

## Python SDK events

| Event | Side | Trigger |
| --- | --- | --- |
| [LevelModLoadedEvent](#levelmodloadedevent) | Server and client | Each side is ready for a new battle |
| [GameInputEvent](#gameinputevent) | Client | Input has been updated for the Unity frame |
| [OnScriptTickServer](#onscripttickserver) | Server | Before server systems update |
| [OnScriptTickClient](#onscripttickclient) | Client | Before client systems update |
| [GameStateSyncEvent](#gamestatesyncevent) | Server | After input, simulation or state changes, before sending the snapshot |
| [GameDrawEvent](#gamedrawevent) | Client | Submit the built-in scene for this frame |
| [GameRenderAfterEvent](#gamerenderafterevent) | Client | Draw overlays after the battle view |

## Core battle events

| Event | Side | Trigger |
| --- | --- | --- |
| [core:planted](#coreplanted) | Server | A plant occupies a cell |
| [core:level_started](#corelevel_started) | Server | The initial plants, enemies and sun are ready |
| [core:hit](#corehit) | Server | Projectile impact before damage |
| [core:before_damage](#corebefore_damage) | Server | Before applying damage |
| [core:removed](#coreremoved) | Server | The instance has already been removed |

## AddServerPlayerEvent

Server

- Description

  A player joins after system registration and is already listed

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| id | str | Player or entity ID |
| isTransfer | bool | Transfer flag, always False locally |
| isReconnect | bool | Reconnect flag, currently False |
| isPeUser | bool | Whether the client is mobile |
| transferParam | str | Transfer payload, empty locally |
| uid | int | Offline placeholder 0 |
| proxyId | int | Zero without a proxy |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["id"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "AddServerPlayerEvent", self, OnEvent)
```

## ClientLoadAddonsFinishServerEvent

Server

- Description

  The server receives client script readiness once per connection

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| playerId | str | Local player ID |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["playerId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ClientLoadAddonsFinishServerEvent", self, OnEvent)
```

## PlayerIntendLeaveServerEvent

Server

- Description

  The player is still listed immediately before leaving

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| playerId | str | Local player ID |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["playerId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "PlayerIntendLeaveServerEvent", self, OnEvent)
```

## DelServerPlayerEvent

Server

- Description

  The player has been removed from the server list

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| id | str | Player or entity ID |
| isTransfer | bool | Transfer flag, always False locally |
| uid | int | Offline placeholder 0 |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["id"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "DelServerPlayerEvent", self, OnEvent)
```

## RemoveEntityClientEvent

Client

- Description

  A local entity or mirror is removed before LeaveEntityClientEvent

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| id | str | Player or entity ID |

- Example

```python
import mod.client.extraClientApi as clientApi

def OnEvent(args):
    print(args["id"])

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "RemoveEntityClientEvent", self, OnEvent)
```

## OnMobHitMobServerEvent

Server

- Description

  A local tick detects overlap after detection is enabled, using the pointer for the player

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| mobId | str | Watched player or mob ID |
| hittedMobList | list[str] | IDs overlapping in this tick |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["mobId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "OnMobHitMobServerEvent", self, OnEvent)
```

## OnMobHitMobClientEvent

Client

- Description

  A local tick detects overlap after detection is enabled, using the pointer for the player

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| mobId | str | Watched player or mob ID |
| hittedMobList | list[str] | IDs overlapping in this tick |

- Example

```python
import mod.client.extraClientApi as clientApi

def OnEvent(args):
    print(args["mobId"])

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "OnMobHitMobClientEvent", self, OnEvent)
```

## WillAddEffectServerEvent

Server

- Description

  Before an effect is applied, cancellable

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| entityId | str | Target entity ID |
| effectName | str | Effect identifier |
| effectDuration | int | Duration or time left in seconds, rounded up |
| effectAmplifier | int | Zero-based amplifier |
| cancel | bool | Set True to prevent this application or refresh |
| damage | float | Proposed instant damage before mitigation |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "WillAddEffectServerEvent", self, OnEvent)
```

## AddEffectServerEvent

Server

- Description

  A timed effect starts or an instant effect resolves

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| entityId | str | Target entity ID |
| effectName | str | Effect identifier |
| effectDuration | int | Duration or time left in seconds, rounded up |
| effectAmplifier | int | Zero-based amplifier |
| damage | float | Actual instant damage or zero for timed effects |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "AddEffectServerEvent", self, OnEvent)
```

## RefreshEffectServerEvent

Server

- Description

  A higher level replaces the old level or an equal level lasts longer, excluding particle-only changes

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| entityId | str | Target entity ID |
| effectName | str | Effect identifier |
| effectDuration | int | Duration or time left in seconds, rounded up |
| effectAmplifier | int | Zero-based amplifier |
| damage | float | Actual instant damage or zero for timed effects |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "RefreshEffectServerEvent", self, OnEvent)
```

## RemoveEffectServerEvent

Server

- Description

  An effect expires, is removed explicitly or ends on entity removal

- Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| entityId | str | Target entity ID |
| effectName | str | Effect identifier |
| effectDuration | int | Duration or time left in seconds, rounded up |
| effectAmplifier | int | Zero-based amplifier |

- Example

```python
import mod.server.extraServerApi as serverApi

def OnEvent(args):
    print(args["entityId"])

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "RemoveEffectServerEvent", self, OnEvent)
```

## LevelFinishedEvent

Server and client

C# confirms victory or defeat. Each side receives one notification per battle. Victory rewards have been saved. The server callback is synchronous and the client receives a TCP message. This event cannot be canceled.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |
| day | int | Day number from 1 to 10, or 0 for the debug battle |
| result | str | won for victory, lost for defeat |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "LevelFinishedEvent", self, self.OnFinished)

def OnFinished(self, args):
    print(args["levelId"], args["day"], args["result"])
```

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "LevelFinishedEvent", self, self.OnFinished)

def OnFinished(self, args):
    print("Victory" if args["result"] == "won" else "Defeat")
```

[Back to index](#event-index)

## LoadServerAddonScriptsAfter

Server

Server initialization completes once per load, including all packs. Restarting a level does not repeat it.

No parameters.

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "LoadServerAddonScriptsAfter", self, self.OnEvent)

def OnEvent(self):
    print("LoadServerAddonScriptsAfter")
```

[Back to index](#event-index)

## ServerSpawnMobEvent

Server

A wave or script requests a spawn. Set cancel to prevent it.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| identifier | str | Namespaced entity type |
| realIdentifier | str | Resolved entity type |
| type | int | Entity type |
| baby | bool | Juvenile flag |
| x | float | Horizontal position |
| y | float | Vertical position |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ServerSpawnMobEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## AddEntityServerEvent

Server

The server inserts an entity into its instance table.

| Parameter | Type | Meaning |
| --- | --- | --- |
| id | str | Instance ID |
| entityId | str | Entity instance ID in this battle |
| identifier | str | Namespaced entity type |
| engineTypeStr | str | Namespaced type |
| posX | float | Horizontal position |
| posY | float | Vertical position |
| x | float | Horizontal position |
| y | float | Vertical position |
| row | int | Lawn row, zero-based |
| isBaby | bool | Juvenile flag |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "AddEntityServerEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["id"])
```

[Back to index](#event-index)

## EntityRemoveEvent

Server

An entity leaves through removal, death, digging, transformation, breach or reset.

| Parameter | Type | Meaning |
| --- | --- | --- |
| id | str | Instance ID |
| entityId | str | Entity instance ID in this battle |
| identifier | str | Namespaced entity type |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "EntityRemoveEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["id"])
```

[Back to index](#event-index)

## EntityTickServerEvent

Server

An opted-in type ticks at 20 Hz. Register with AddEntityTickEventWhiteList. Combat still runs at 30 Hz.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| identifier | str | Namespaced entity type |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "EntityTickServerEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## PlantBeforeEvent

Server

Before initial placement or player planting. Cancellation preserves sun and cooldown.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |
| row | int | Lawn row, zero-based |
| col | int | Lawn column, zero-based |
| cost | int | Sun cost |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "PlantBeforeEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["identifier"])
```

[Back to index](#event-index)

## PlantAfterEvent

Server

After placement, with the new entity ID.

| Parameter | Type | Meaning |
| --- | --- | --- |
| identifier | str | Namespaced entity type |
| row | int | Lawn row, zero-based |
| col | int | Lawn column, zero-based |
| cost | int | Sun cost |
| entityId | str | Entity instance ID in this battle |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "PlantAfterEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["identifier"])
```

[Back to index](#event-index)

## SunChangeEvent

Server

The actual sun balance changes.

| Parameter | Type | Meaning |
| --- | --- | --- |
| from | int | Previous value |
| to | int | New value |
| delta | int | Signed difference |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "SunChangeEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["from"])
```

[Back to index](#event-index)

## EntityAttackEvent

Server

A ranged attack, bite or slam begins. An unlocked attack uses targetId -1.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| targetId | str | Target instance ID |
| attackType | str | Attack category |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "EntityAttackEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## SpawnProjectileServerEvent

Server

A projectile spawns or transforms. Ignition preserves its owner.

| Parameter | Type | Meaning |
| --- | --- | --- |
| projectileId | str | Projectile instance ID |
| projectileIdentifier | str | Projectile type |
| spawnerId | str | Original shooter ID |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "SpawnProjectileServerEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["projectileId"])
```

[Back to index](#event-index)

## ProjectileDoHitEffectEvent

Server

Before impact. Cancel to skip this target and keep the projectile.

| Parameter | Type | Meaning |
| --- | --- | --- |
| id | str | Instance ID |
| srcId | str | Source instance ID |
| hitTargetType | str | Kind of target |
| targetId | str | Target instance ID |
| x | float | Horizontal position |
| y | float | Vertical position |
| hitFace | int | Impact face |
| blockPosX | int | Horizontal cell position |
| blockPosY | int | Vertical cell position |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ProjectileDoHitEffectEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["id"])
```

[Back to index](#event-index)

## DamageEvent

Server

Inspect or replace raw damage. Zero prevents damage.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| srcId | str | Source instance ID |
| projectileId | str | Projectile instance ID |
| damage | float | Damage amount |
| absorption | float | Damage absorption |
| cause | str | Damage cause |
| customTag | str | Custom damage label |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "DamageEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## ActuallyHurtServerEvent

Server

Modify damage after hurt protection but before health is deducted. Invalid edits preserve the original value.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| srcId | str | Source instance ID |
| projectileId | str | Projectile instance ID |
| damage | float | Damage amount |
| invulnerableTime | int | Remaining hurt protection |
| lastHurt | float | Previous damage during protection |
| cause | str | Damage cause |
| customTag | str | Custom damage label |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ActuallyHurtServerEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## HealthChangeBeforeServerEvent

Server

Before a health or maximum-health change. Set cancel to reject it.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| from | float | Previous value |
| to | float | New value |
| attribute | str | Attribute affected |
| byScript | bool | True when initiated by script |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "HealthChangeBeforeServerEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## HealthChangeServerEvent

Server

Current health changed.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| from | float | Previous value |
| to | float | New value |
| attribute | str | Attribute affected |
| byScript | bool | True when initiated by script |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "HealthChangeServerEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## ActorHurtServerEvent

Server

Damage was applied. The result is final.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| cause | str | Damage cause |
| damage | float | Damage amount |
| absorbedDamage | float | Damage absorbed |
| customTag | str | Custom damage label |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "ActorHurtServerEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## MobDieEvent

Server

Health reached zero before removal. Digging and breaches do not count as deaths.

| Parameter | Type | Meaning |
| --- | --- | --- |
| id | str | Instance ID |
| attacker | str | Attacker ID |
| cause | str | Damage cause |
| customTag | str | Custom damage label |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "MobDieEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["id"])
```

[Back to index](#event-index)

## LoadClientAddonScriptsAfter

Client

Client script initialization completes once.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "LoadClientAddonScriptsAfter", self, self.OnEvent)

def OnEvent(self):
    print("LoadClientAddonScriptsAfter")
```

[Back to index](#event-index)

## AddEntityClientEvent

Client

A visible entity arrives. Client-only actors omit isBaby.

| Parameter | Type | Meaning |
| --- | --- | --- |
| id | str | Instance ID |
| entityId | str | Entity instance ID in this battle |
| identifier | str | Namespaced entity type |
| engineTypeStr | str | Namespaced type |
| posX | float | Horizontal position |
| posY | float | Vertical position |
| x | float | Horizontal position |
| y | float | Vertical position |
| row | int | Lawn row, zero-based |
| isBaby | bool | Juvenile flag |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "AddEntityClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["id"])
```

[Back to index](#event-index)

## LeaveEntityClientEvent

Client

An entity leaves the local visible set.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| playerId | str | Player ID |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "LeaveEntityClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## HealthChangeClientEvent

Client

Current health changed.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entityId | str | Entity instance ID in this battle |
| from | float | Previous value |
| to | float | New value |
| attribute | str | Attribute affected |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "HealthChangeClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entityId"])
```

[Back to index](#event-index)

## GameRenderTickEvent

Client

Every Unity render frame including pauses.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameRenderTickEvent", self, self.OnEvent)

def OnEvent(self):
    print("GameRenderTickEvent")
```

[Back to index](#event-index)

## GetEntityByCoordEvent

Client

The primary pointer goes down.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GetEntityByCoordEvent", self, self.OnEvent)

def OnEvent(self):
    print("GetEntityByCoordEvent")
```

[Back to index](#event-index)

## GetEntityByCoordReleaseClientEvent

Client

The primary pointer is released or canceled.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GetEntityByCoordReleaseClientEvent", self, self.OnEvent)

def OnEvent(self):
    print("GetEntityByCoordReleaseClientEvent")
```

[Back to index](#event-index)

## TapBeforeClientEvent

Client

A short tap ends. Moving more than ten canvas units on either axis suppresses a tap. Cancel to block the default action.

| Parameter | Type | Meaning |
| --- | --- | --- |
| x | float | Horizontal position |
| y | float | Vertical position |
| duration | float | Elapsed seconds |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "TapBeforeClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["x"])
```

[Back to index](#event-index)

## HoldBeforeClientEvent

Client

A press reaches 0.4 seconds. Fires once and can be canceled.

| Parameter | Type | Meaning |
| --- | --- | --- |
| x | float | Horizontal position |
| y | float | Vertical position |
| duration | float | Elapsed seconds |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "HoldBeforeClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["x"])
```

[Back to index](#event-index)

## TapOrHoldReleaseClientEvent

Client

The pointer is released after a tap or hold.

| Parameter | Type | Meaning |
| --- | --- | --- |
| x | float | Horizontal position |
| y | float | Vertical position |
| duration | float | Elapsed seconds |
| isHold | bool | Whether the hold threshold was reached |
| canceled | bool | Whether the gesture was canceled |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "TapOrHoldReleaseClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["x"])
```

[Back to index](#event-index)

## UiInitFinished

Client

Native UI initializes for the first time.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "UiInitFinished", self, self.OnEvent)

def OnEvent(self):
    print("UiInitFinished")
```

[Back to index](#event-index)

## PushScreenEvent

Client

A screen enters the stack, including pause and result dialogs.

| Parameter | Type | Meaning |
| --- | --- | --- |
| screenDef | str | Fully qualified screen ID |
| screenName | str | Screen name |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PushScreenEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["screenDef"])
```

[Back to index](#event-index)

## PopScreenEvent

Client

A screen is about to close.

| Parameter | Type | Meaning |
| --- | --- | --- |
| screenDef | str | Fully qualified screen ID |
| screenName | str | Screen name |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PopScreenEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["screenDef"])
```

[Back to index](#event-index)

## PopScreenAfterClientEvent

Client

After a pop, the fields describe the new top. Both are empty for an empty stack.

| Parameter | Type | Meaning |
| --- | --- | --- |
| screenDef | str | Fully qualified screen ID |
| screenName | str | Screen name |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PopScreenAfterClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["screenDef"])
```

[Back to index](#event-index)

## ScreenSizeChangedClientEvent

Client

The physical window changes size.

| Parameter | Type | Meaning |
| --- | --- | --- |
| beforeX | float | Previous pixel width |
| beforeY | float | Previous pixel height |
| afterX | float | New pixel width |
| afterY | float | New pixel height |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "ScreenSizeChangedClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["beforeX"])
```

[Back to index](#event-index)

## PlayMusicClientEvent

Client

Before background music starts. Can be canceled.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PlayMusicClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["name"])
```

[Back to index](#event-index)

## OnMusicStopClientEvent

Client

Music or custom audio stops.

| Parameter | Type | Meaning |
| --- | --- | --- |
| musicName | str | Audio resource name |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "OnMusicStopClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["musicName"])
```

[Back to index](#event-index)

## PlaySoundClientEvent

Client

Before sound playback. Can be canceled.

| Parameter | Type | Meaning |
| --- | --- | --- |
| name | str | Name or resource key |
| pos | tuple(float,float) | Two-dimensional position |
| volume | float | Playback volume |
| pitch | float | Playback pitch |
| cancel | bool | Set to True to cancel the default action |

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "PlaySoundClientEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["name"])
```

[Back to index](#event-index)

## LevelModLoadedEvent

Server and client

Each side is ready for a new battle.

| Parameter | Type | Meaning |
| --- | --- | --- |
| levelId | str | Current level ID |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "LevelModLoadedEvent", self, self.OnEvent)

def OnEvent(self, args):
    print(args["levelId"])
```

[Back to index](#event-index)

## GameInputEvent

Client

Input has been updated for the Unity frame.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameInputEvent", self, self.OnEvent)

def OnEvent(self):
    print("GameInputEvent")
```

[Back to index](#event-index)

## OnScriptTickServer

Server

Before server systems update.

No parameters.

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "OnScriptTickServer", self, self.OnEvent)

def OnEvent(self):
    print("OnScriptTickServer")
```

[Back to index](#event-index)

## OnScriptTickClient

Client

Before client systems update.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "OnScriptTickClient", self, self.OnEvent)

def OnEvent(self):
    print("OnScriptTickClient")
```

[Back to index](#event-index)

## GameStateSyncEvent

Server

After input, simulation or state changes, before sending the snapshot.

No parameters.

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "GameStateSyncEvent", self, self.OnEvent)

def OnEvent(self):
    print("GameStateSyncEvent")
```

[Back to index](#event-index)

## GameDrawEvent

Client

Submit the built-in scene for this frame.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameDrawEvent", self, self.OnEvent)

def OnEvent(self):
    print("GameDrawEvent")
```

[Back to index](#event-index)

## GameRenderAfterEvent

Client

Draw overlays after the battle view.

No parameters.

```python
import mod.client.extraClientApi as clientApi

self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(),
                    "GameRenderAfterEvent", self, self.OnEvent)

def OnEvent(self):
    print("GameRenderAfterEvent")
```

[Back to index](#event-index)

## core:planted

Server

A plant occupies a cell. Initial placements occur before core:level_started.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entity_id | int | Entity instance ID |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:planted", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entity_id"])
```

[Back to index](#event-index)

## core:level_started

Server

The initial plants, enemies and sun are ready.

| Parameter | Type | Meaning |
| --- | --- | --- |
| world | Battle | Current Battle instance |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:level_started", self, self.OnEvent)

def OnEvent(self, args):
    print(args["world"])
```

[Back to index](#event-index)

## core:hit

Server

Projectile impact before damage. Both fields are instance IDs.

| Parameter | Type | Meaning |
| --- | --- | --- |
| projectile | int | Projectile instance ID |
| target | int | Target instance ID |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:hit", self, self.OnEvent)

def OnEvent(self, args):
    print(args["projectile"])
```

[Back to index](#event-index)

## core:before_damage

Server

Before applying damage. Change amount to adjust it. Negative amounts clamp to zero. For projectile damage the source is the projectile ID.

| Parameter | Type | Meaning |
| --- | --- | --- |
| source | int | Damage source ID |
| target | int | Target instance ID |
| amount | float | Amount to apply |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:before_damage", self, self.OnEvent)

def OnEvent(self, args):
    print(args["source"])
```

[Back to index](#event-index)

## core:removed

Server

The instance has already been removed. Cache any data you need beforehand.

| Parameter | Type | Meaning |
| --- | --- | --- |
| entity_id | int | Entity instance ID |

```python
import mod.server.extraServerApi as serverApi

self.ListenForEvent(serverApi.GetEngineNamespace(), serverApi.GetEngineSystemName(),
                    "core:removed", self, self.OnEvent)

def OnEvent(self, args):
    print(args["entity_id"])
```

[Back to index](#event-index)
