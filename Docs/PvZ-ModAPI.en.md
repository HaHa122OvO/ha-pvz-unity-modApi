# Plants vs. Zombies · Unity ModAPI guide

[简体中文](PvZ-ModAPI.md) · **English** · [API index](PvZ-Interfaces.en.md) · [Events](PvZ-Events.en.md) · [Runtime](../Native/Runtime.en.md)

[Setup](#install-a-pack) · [Threads](#execution-model) · [Data](#configuration-and-saves) · [Messages](#cross-side-messages) · [Plants](#define-a-plant) · [Animation](#animation-and-rendering) · [Goals](#custom-goals) · [Levels](#levels-and-rewards) · [Debugging](#troubleshooting)

## Install a pack

Start with [SunBonus](../ExampleMods/SunBonus). Copy its entire directory under `Mods`, restart Play mode and look for `Loaded garden pack sun_bonus`. The location is logged under `Local Python mods`. Five projectile hits produce an extra drop worth 25 sun. To change this, edit the two fields in the bonus configuration and restart.

```text
Mods/SunBonus/
  manifest.json
  behavior_pack/
    modconfigs/bonus.json
    scripts/
      __init__.py
      modMain.py
      server.py
  resource_pack/
    modconfigs/
```

The resource pack is optional. Use a unique namespace, valid Python identifiers for packages, UTF-8 and an `__init__.py` in each script package. The loader recursively discovers `modMain.py` under the behavior pack. Use dotted paths relative to that pack, and relative imports for sibling modules. JSON-only packs can omit scripts.

**manifest.json**

```json
{"namespace": "sun_bonus", "format_version": 1}
```

**behavior_pack/scripts/modMain.py**

```python
from mod.common.mod import Mod
import mod.server.extraServerApi as serverApi

@Mod.Binding(name='sun_bonus', version='1.0.0')
class SunBonusMod:

    @Mod.InitServer()
    def InitServer(self):
        serverApi.RegisterSystem('sun_bonus', 'bonus', 'scripts.server.SunBonus')
```

**behavior_pack/modconfigs/bonus.json**

```json
{"hits": 5, "sun": 25}
```

**behavior_pack/scripts/server.py**

```python
import mod.server.extraServerApi as serverApi
ServerSystem = serverApi.GetServerSystemCls()
levelId = serverApi.GetLevelId()
CompFactory = serverApi.GetEngineCompFactory()

class SunBonus(ServerSystem):

    def __init__(self, namespace, systemName):
        super().__init__(namespace, systemName)
        config = serverApi.GetModConfigJson('bonus')
        self.interval = max(1, int(config.get('hits', 5)))
        self.amount = int(config.get('sun', 25))
        self.game = CompFactory.CreateGame(levelId)
        self.logger = CompFactory.CreateLog(levelId)
        ns = serverApi.GetEngineNamespace()
        engine = serverApi.GetEngineSystemName()
        self.ListenForEvent(ns, engine, 'LevelModLoadedEvent', self, self.Reset)
        self.ListenForEvent(ns, engine, 'core:hit', self, self.OnHit)

    def Reset(self, args):
        self.hits = 0

    def OnHit(self, args):
        self.hits += 1
        if self.hits % self.interval == 0:
            pos = CompFactory.CreatePos(args['target']).GetPos()
            if pos:
                x, y = pos
                self.game.DropSun(x, y - 33, self.amount, y + 10)
                self.logger.Log(f'SunBonus: +{self.amount}')
```

For ZIP import the manifest must be at the root or in the only top-level directory. Names cannot overwrite installed packs. The loader checks static data at import and loads scripts on entry into the battle. Each pack allows up to 4,096 entries, 32 MiB per file and 128 MiB total after extraction. Only install trusted code.

## Execution model

C# loads manifests, indexes resources and validates entity components. The native bridge embeds CPython and calls `Scripts/boot.py`. The entry class registers systems using `Mod.InitServer` or `Mod.InitClient`. Derive each class from its side's system class, call the parent constructor and release callbacks in `Destroy`. Use `UnListenAllEvents()` to remove listeners owned by the system.

Unity renders in the client process. GardenServer simulates combat in a separate process. Each owns its CPython interpreter, GIL, modules and C# entity table. Input and mod messages cross loopback TCP. The client renders TCP snapshots of units, cooldowns, the deck, occupied cells, sun and rewards with local assets. Each interpreter receives only shared scripts and its side of the SDK and packs. Put scripts under `scripts/server` and `scripts/client`. Import the appropriate API inside each registration hook. Opposite-side modules are absent from the import path. Both processes still have local file access, including SQLite. Only run trusted mods.

Combat advances in 1/30 second steps. System updates stop during ready, pause and settlement. `EntityTickServerEvent` is separately limited to 20 Hz for registered types. Render events continue during pauses. Blocking the client with `time.sleep` stalls Unity. Blocking the server delays simulation. Use a timer on the correct side instead.

```python
import mod.server.extraServerApi as serverApi
game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
timer = game.AddTimer(2.0, print, 'Two seconds elapsed')
```

For example, look up an entity when it is added. A component binds the instance ID and delegates the operation to C# through `pvz.entity.GetPos`. Native callbacks can send cancellation flags or changed damage back before a synchronous operation finishes.

```python
import mod.server.extraServerApi as serverApi
CompFactory = serverApi.GetEngineCompFactory()

def OnEntityAdded(self, args):
    pos = CompFactory.CreatePos(args['entityId']).GetPos()
    if pos is not None:
        x, y = pos
        print('Entity position', x, y)
```

Use `GetModList` to inspect load order. Reacquire entity IDs and level-specific objects after a restart.

```python
import mod.server.extraServerApi as serverApi
mods = serverApi.GetModList()
game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
cards = game.GetCardList()
flower = game.GetEntityConfig('core:flower')
goals = game.GetPythonBehaviors('core:flower')
```

### Python module paths

The client and server have separate component factories. The paths under `method in` in the [API index](PvZ-Interfaces.en.md) are importable on the indicated side. Use the factory to bind an instance to an entity. For example, inside a server callback with an entity ID available, verify the concrete type as follows.

```python
import mod.server.extraServerApi as serverApi
from mod.server.component.effectCompServer import EffectComponentServer

comp = serverApi.GetEngineCompFactory().CreateEffect(entityId)
assert type(comp) is EffectComponentServer
```

| API | Server | Client |
| --- | --- | --- |
| `GetEngineCompFactory` | `mod.server.component.engineCompFactoryServer.EngineCompFactoryServer` | `mod.client.component.engineCompFactoryClient.EngineCompFactoryClient` |
| `CreateEffect` | `mod.server.component.effectCompServer.EffectComponentServer` | `mod.client.component.effectCompClient.EffectComponentClient` |
| `GetServerSystemCls / GetClientSystemCls` | `mod.server.system.serverSystem.ServerSystem` | `mod.client.system.clientSystem.ClientSystem` |
| `GetCustomGoalCls` | `mod.server.gamePlay.AI.customGoal.CustomGoal` | `—` |
| `GetNativeScreenManagerCls` | `—` | `mod.client.ui.NativeScreenManager.NativeScreenManager` |
| `GetUIScreenProxyCls` | `—` | `mod.client.ui.CustomUIScreenProxy.CustomUIScreenProxy` |
| `GetEngineEnum` | `mod.common.engineEnum.EngineEnum` | `mod.common.engineEnum.EngineEnum` |

### In-process data conversion

`Native/Pvz.c` lends the argument tuple to `GardenValues.cs` for the duration of a synchronous call. It reads Python values directly into C# scalars and the existing `JValue`, `JArray` and `JObject` containers. The native layer builds independent Python results. Host calls, local events, UI commands and damage requests skip JSON text encoding. The TCP transport and configuration files retain their own serialization.

Supported values include `None`, booleans, signed and unsigned 64-bit integers, finite doubles, strings with embedded nulls, lists, tuples and dictionaries with string keys. Arrays return as lists. Nesting is limited to 64 levels including the argument tuple. Invalid types raise `TypeError`, oversized integers raise `OverflowError`, and circular structures or nonfinite floats raise `ValueError`.

### Native modules

Before importing the SDK, `Scripts/boot.py` asks `GardenModApi.Bind()` to register the `pvz` package through `pvz_bind` in `Native/Pvz.c`. The C functions validate the engine thread and pass requests to C#. Mod authors can keep using the component factories. UI proxy getters return Python classes. Control operations go through `pvz.clientui.Screen`.

| Process | Modules |
| --- | --- |
| Server | `pvz.serverlevel`, `pvz.serverentity`, `pvz.servernet` |
| Client | `pvz.clientlevel`, `pvz.clientui`, `pvz.clientnet` |
| Both | `pvz.engine`, `pvz.entity`, `pvz.net`, `pvz.storage` |

```python
# Inside a server system callback
import pvz.serverlevel as level
print(level.GetPvZVersion())
print(level.GetWaveState())
print(level.GetModConfigJson("monster/walker"))
```

The other process's modules are absent. Importing them raises `ModuleNotFoundError`. Mods retain local script privileges. The level modules resolve `modconfigs` in the active behavior pack on the server and resource pack on the client. C# validates the path and reads the file.

## Configuration and saves

`GetModConfigJson("monster/walker")` reads `modconfigs/monster/walker.json` relative to the current behavior pack on the server and the resource pack on the client. The extension is optional. A missing file, invalid JSON, path outside the directory or non-object root returns an empty dictionary.

The host stores settings and progress in `Garden.db3`. On Windows the default directory is `%USERPROFILE%\AppData\LocalLow\哈氏集团\植物大战僵尸`. If `DefaultCompany\pvz` under LocalLow already has a save or Mods folder, the game keeps using it. Android uses Unity's persistent data directory.

In a mod callback, `import sqlite3` loads the project's C# sqlite-net binding. Both sides use separate connections to `ModData/<namespace>.db3`. Keep transactions short. Use one SQL statement per call, pass values through placeholders and close the connection on its owning side. A failed statement raises `ValueError`. The binding implements the documented subset of the standard library interface. `connect()` takes no path. Lowercase `execute(sql, params)` supports `fetchone()` and `fetchall()`.

```python
from contextlib import closing
import sqlite3

with closing(sqlite3.Open()) as db, db:
    db.Execute("CREATE TABLE IF NOT EXISTS stats (id INTEGER PRIMARY KEY, hits INTEGER)")
    db.Execute("INSERT OR REPLACE INTO stats VALUES (?, ?)", 1, 5)
    print(db.ExecuteScalar("SELECT hits FROM stats WHERE id=?", 1))
```

## Cross-side messages

Listen using the sending namespace and system name. Send JSON-compatible data over the local TCP channel. The server supplies `playerId` and should validate incoming actions. Use `BroadcastEvent` for listeners on the same side. Never send a database handle or the live Battle object.

**Client system**

```python
import mod.client.extraClientApi as clientApi

class Client(clientApi.GetClientSystemCls()):

    def __init__(self, namespace, systemName):
        super().__init__(namespace, systemName)
        self.ListenForEvent('demo', 'server', 'SunReply', self, self.OnSun)

    def RequestSun(self):
        self.NotifyToServer('QuerySun', self.CreateEventData())

    def OnSun(self, args):
        self.sun = args['sun']
```

**Server system**

```python
import mod.server.extraServerApi as serverApi

class Server(serverApi.GetServerSystemCls()):

    def __init__(self, namespace, systemName):
        super().__init__(namespace, systemName)
        self.ListenForEvent('demo', 'client', 'QuerySun', self, self.OnQuery)

    def OnQuery(self, args):
        game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
        self.NotifyToClient(args['playerId'], 'SunReply', {'sun': game.GetSun()})
```

## Draw the pointer

Draw overlays in `GameRenderAfterEvent`. Coordinates are in a logical 1067 × 600 canvas. The origin is the upper left. X increases rightward and Y downward. Rotation is clockwise in degrees. Colors use RGB or RGBA components from 0 to 1.

```python
import mod.client.extraClientApi as clientApi
ClientSystem = clientApi.GetClientSystemCls()
levelId = clientApi.GetLevelId()
CompFactory = clientApi.GetEngineCompFactory()

class Hud(ClientSystem):

    def __init__(self, namespace, systemName):
        super().__init__(namespace, systemName)
        self.ui = CompFactory.CreateUI(levelId)
        self.pointer = CompFactory.CreateInput(levelId)
        self.ListenForEvent(clientApi.GetEngineNamespace(), clientApi.GetEngineSystemName(), 'GameRenderAfterEvent', self, self.OnRender)

    def OnRender(self):
        x, y = self.pointer.GetMousePosition()
        self.ui.DrawRect(535, 100, 182, 32, 404628172)
        self.ui.DrawText(f'Pointer {x:.0f}, {y:.0f}', 535, 100, 18)
```

## Define a plant

Add the card to `manifest.json`. Match the identifier in both definitions and provide the referenced textures under the resource pack.

```json
{
  "format_version": 1,
  "namespace": "garden_demo",
  "cards": ["garden_demo:sprout"]
}
```

**behavior_pack/entities/sprout.json**

```json
{
  "format_version": "1.0.0",
  "garden:entity": {
    "description": {"identifier": "garden_demo:sprout", "kind": "plant"},
    "components": {
      "ha:plant": {"cost": 75, "cooldown": 4},
      "ha:health": {"value": 220},
      "ha:shooter": {"interval": 1.2, "projectile": "core:seed", "direction": "right"}
    }
  }
}
```

**resource_pack/entity/sprout.entity.json**

```json
{
  "format_version": "1.0.0",
  "garden:client_entity": {
    "description": {
      "identifier": "garden_demo:sprout",
      "textures": {
        "default": "textures/sprout.png",
        "card": "textures/card.png"
      }
    }
  }
}
```

Optionally add `"portrait": "textures/sprout.png"` to the client entity’s `textures`. The chooser, plant almanac, greenhouse and battle tray use this portrait. Seed packets display the cost from `ha:plant.cost`. Keep `card` for views that use the complete card. A zombie portrait appears in the almanac grid only. The detail pane still renders the entity. Without a portrait, plants use their default texture, the battle tray supports standalone cards, and the zombie grid uses miniature entities.

Use `resource_pack/texts/zh_CN.lang` for names and descriptions. The current lookup API reads this file on either side. Keep identifiers unchanged when editing text.

```text
entity.ha_fist:radish.name=Boxing Radish
entity.ha_fist:radish.description=Punches the closest ground enemy ahead for 85 damage.
```

```python
import mod.server.extraServerApi as serverApi
CompFactory = serverApi.GetEngineCompFactory()
levelId = serverApi.GetLevelId()
GetChinese = CompFactory.CreateGame(levelId).GetChinese
name = GetChinese('entity.core:pea.name')
tip = GetChinese('level.day.1.tip')
```

### Native components

| Component | Fields and behavior |
| --- | --- |
| `ha:plant` | `cost` in sun and `cooldown` in seconds |
| `ha:health` | Positive initial `value` for plants and enemies |
| `ha:shooter` | `interval`, `projectile` type and `direction`. Optional `burst` ranges from 1 to 8 and defaults to 1 |
| `ha:walker` | `speed` per second, `dps` in half-second bites. Enable `vault` to jump the first plant |
| `ha:projectile` | `speed` and `damage`. Set `effect`, `effect_amplifier` and `effect_duration` together to apply an [effect](#effect-configuration) on hit |
| `ha:blast` | `delay`, `damage`, horizontal `radius` and adjacent `rows` on each side. Enable `trigger` to wait for an enemy |
| `ha:chomp` | `range` and `digest` in seconds. Uses normal damage events |
| `ha:ignite` | `projectile` type to substitute when a shot crosses this plant |
| `ha:slam` | Trigger `range` and landing `damage` |

## Animation and rendering

The entity maps short aliases to clips and controllers. The animation file specifies frame count, rate and looping. A state machine selects a clip. The render controller maps its alias to a numbered image sequence. The following example describes a mod, so supply its images and entity definition separately.

**resource_pack/entity/radish.entity.json**

```json
{
  "format_version": "1.0.0",
  "garden:client_entity": {
    "description": {
      "identifier": "ha_fist:radish",
      "textures": {"default": "textures/idle0.png", "card": "textures/card.png"},
      "card_label": true,
      "animations": {
        "idle": "animation.ha_fist.idle",
        "punch": "animation.ha_fist.punch",
        "main": "controller.animation.ha_fist.radish"
      },
      "scripts": {"animate": ["main"]},
      "render_controllers": ["controller.render.ha_fist.radish"]
    }
  }
}
```

**resource_pack/animations/radish.animation.json**

```json
{
  "format_version": "1.0.0",
  "animations": {
    "animation.ha_fist.idle": {"loop": true, "fps": 17, "frame_count": 36},
    "animation.ha_fist.punch": {"loop": false, "fps": 30, "frame_count": 18}
  }
}
```

**resource_pack/animation_controllers/radish.animation_controllers.json**

```json
{
  "format_version": "1.0.0",
  "animation_controllers": {
    "controller.animation.ha_fist.radish": {
      "initial_state": "idle",
      "states": {
        "idle": {"animations": ["idle"], "transitions": [{"punch": "query.mod.ha_fist_punch"}]},
        "punch": {"animations": ["punch"], "transitions": [{"idle": "query.all_animations_finished"}]}
      }
    }
  }
}
```

**resource_pack/render_controllers/radish.render_controllers.json**

```json
{
  "format_version": "1.0.0",
  "render_controllers": {
    "controller.render.ha_fist.radish": {
      "textures": {"idle": "textures/idle{frame}.png", "punch": "textures/jab{frame}.png"}
    }
  }
}
```

Register variables on the level and set them on the specific entity. For a punch, broadcast the attack from the server and set the variable in the client listener. Reset the trigger to zero during the next client update. C# checks transitions immediately when an unfrozen entity's value changes, even if the client resets the pulse before the next server step. The non-looping clip returns to idle after frame 17. Damage remains a server decision.

```python
import mod.client.extraClientApi as clientApi
CompFactory = clientApi.GetEngineCompFactory()
levelId = clientApi.GetLevelId()
key = 'query.mod.ha_fist_punch'
CompFactory.CreateQueryVariable(levelId).Register(key, 0.0)
query = CompFactory.CreateQueryVariable(entityId)
query.Set(key, 1.0)
current = query.Get(key)
```

## Custom goals

Use `python:<name>` for scripted goals. C# resolves the configuration, while Python loads the class. The class must inherit from `GetCustomGoalCls()` and call the base constructor if it overrides initialization. Only `arg_dict` goes into `GetArgs()`. Put scheduling fields outside it. Lower priority numbers run first. Goals sharing `move`, `look` or `jump` cannot run together. Keep `CanBeInterrupted` constant.

```json
{
  "python:producer": {
    "priority": 1,
    "module_path": "scripts.server.producer",
    "class_name": "Producer",
    "arg_dict": {"interval": 12, "value": 25},
    "control_flags": []
  }
}
```

```python
import mod.server.extraServerApi as serverApi
CompFactory = serverApi.GetEngineCompFactory()

class Producer(serverApi.GetCustomGoalCls()):

    def Start(self):
        self.pos = CompFactory.CreatePos(self.GetEntityId())
        self.game = CompFactory.CreateGame(serverApi.GetLevelId())
        self.remaining = 30 * (6 + self.pos.GetRow())

    def Tick(self):
        self.remaining -= 1
        if self.remaining <= 0:
            args = self.GetArgs()
            self.remaining = max(1, round(30 * args['interval']))
            x, y = self.pos.GetPos()
            self.game.DropSun(x + 34, y - 43, args['value'], y + 16)
```

The scheduler checks `CanUse` and `CanContinueToUse`. `Start` runs once per activation, `Tick` runs at 30 Hz and `Stop` runs on interruption, removal or teardown. The producer uses Python to decide when to drop sun. C# owns the balance, planting, digging, projectile motion, damage and victory conditions.

## Native UI proxies

The core resource pack lists its UI files in `ui/_ui_defs.json`. The menu scene loads `ha.home`, `ha.seeds`, `ha.book`, `ha.plants` and `ha.zombies` before Python starts. The battle HUD and pause panel share `ha.main`, which supports the proxy below.

This project supports a subset of Bedrock JSON UI. Each item in `controls` uses the control name as its key. For example, `back@ha.button` inherits the button in `common.json` and supplies its title through `$caption`. The layout uses a 1067 × 600 canvas. The offset runs from the parent anchor (`anchor_from`) to the child anchor (`anchor_to`). Use `uv` and `uv_size` to crop a texture in pixels from the top left. The first button mapping selects a C# action through `to_button_id`. Screen music (`$music`) and click sounds (`sound_name`) reference clip names under `Assets/Resources/Garden`. See `seeds.json` for a grid and custom enemy preview. Select up to five cards and remove a card to replace it when the tray is full.

The `hit_polygon` points in `home.json` are relative to the button center. The same polygon controls pointer hits and the hover outline. The plant grid in `plants.json` lists preferred identifiers in `item_order`, followed by all remaining registered cards. Add an optional `entity.<identifier>.guide` line to the language file for extra almanac text. Seed tooltips only display the short description.

Register a proxy before its screen opens. Use `OnCreate` to look up controls, `OnTick` for per-frame changes and `OnDestroy` to release references. A proxy can change labels, textures, visibility, position and hit areas.

```python
import mod.client.extraClientApi as clientApi

class GardenProxy(clientApi.GetUIScreenProxyCls()):

    def OnCreate(self):
        node = self.GetScreenNode()
        node.GetBaseUIControl('/start').SetText('Start challenge')
        node.GetBaseUIControl('/guide').SetVisible(False)
        node.GetBaseUIControl('/pause').SetPosition((1010, 36))
```

## Zen garden and battle visuals

The watering can opens `ha.zen`. The 32 shelf positions in `ui/zen.json` use the 1067 × 600 logical UI canvas, measured at each shelf center. Select an unlocked plant with the arrows, then place, move, swap, water or put away pots. The first visit previews unlocked plants. Edits persist in the local SQLite entry `Garden.Greenhouse`. Water drops last five minutes. Gardening has no effect on battle currency or rewards.

Menu audio settings last for the current run. Seed selection displays eight columns by six rows. Up to five of the ten tray slots are active. Opening the guide preserves the current selection.

The server credits sun and sends the built-in system message `GardenSunCollectedEvent`. The client animates a 0.42-second flight towards the HUD. Movement speed uses logical pixels per second with 80 pixels per column. The client samples the layers in `zombie_eat.json` using the server's chewing time. The server applies damage independently of rendering.

## Levels and rewards

`GardenOutcome.cs` reads `waves` from `day.json` or `morning.json`. Each entry is `[seconds from start, row, enemy identifier, optional x]`. The default x is 1010. Short names use the `core:` namespace. Times must be nondecreasing across the level. Entries at the same time follow file order. C# processes zero-time entries after planting and advances at 30 ticks per game second while playing. Restart resets the schedule.

Cancelling `ServerSpawnMobEvent` consumes the entry. For accepted spawns, the server attaches Python behaviors before `AddEntityServerEvent` and sends updates over TCP. `pvz.serverlevel.GetWaveState()` returns `wave`, `waves`, `count` (entries processed) and `total`. The host supplies these fields in every battle snapshot. `GetLevelConfig()`, `StartLevel()` and `ClearPendingWaves()` are internal level and test operations.

The main menu selects a level and deck. The debug scene exposes all cards and does not advance the campaign. Day definitions live in `Packs/core/behavior_pack/day.json` under StreamingAssets.

```python
game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
day = game.GetDay()
deck = game.GetCardList()
```

Extend a level with `behavior_pack/level_rewards.json`. Supply an object or list of objects. Use the ID of an already registered plant. This example adds Boxing Radish to the regular reward for level 1-3.

```json
{
  "identifier": "core:day_3",
  "rewards": {
    "unlock_plants": ["ha_fist:radish"]
  }
}
```

The host validates and deduplicates rewards. A breach takes priority over clearing all pending and active enemies. C# records cleared days and unlocked identifiers in one transaction before sending [LevelFinishedEvent](PvZ-Events.en.md#levelfinishedevent) once per side. Use `GetBattleResult()` for polling. Adding a mod after a victory can grant rewards for previously cleared levels.

```python
import mod.server.extraServerApi as serverApi
CompFactory = serverApi.GetEngineCompFactory()
levelId = serverApi.GetLevelId()
plants = CompFactory.CreatePlant(levelId)
owned = plants.GetUnlockedPlants()
ready = plants.IsPlantUnlocked('ha_fist:radish')
added = plants.UnlockPlant('ha_fist:radish')
```

## Battle and coordinates

The server event `core:level_started` provides `args["world"]`. This object belongs to the current built-in Battle implementation. Use rows 0 through 4 and columns 0 through 8. A cell center is `(214 + 80 * col, 128 + 99 * row)`. Inspect `world.sun`, `world.time` and `world.status`. Use `world.grid.get((row, col))` for plants, `world.entities.get(entity_id)` for instances and `world.GetLane(row, kind)` for a row by type. A custom enemy can be spawned with `world.Create("garden_demo:runner", 2, 1010)` once registered.

Area queries exclude the center actor. A rectangle needs increasing coordinates on both axes. Touching edges alone do not count as overlap. Client-only actors are queried separately. Text boards bound to the local player follow the pointer. Disable face-camera mode to apply rotation.

## LAN co-op planting

1. Enter a battle as host. Share the port and level ID shown at the bottom left. The ID is valid for this battle scene only
2. Choose **加入对局** (Join battle) on the guest's main menu. Enter the port and level ID. Leave IP blank for LAN discovery or enter the host's IPv4 address if broadcasts are blocked
3. Use matching game versions and mods. The handshake compares the mod, entity and effect catalogs. It does not compare all file contents or transfer scripts, assets or saves
4. Pick a seed independently from the shared deck and click a cell. The host's battle process checks the game state, open rows, occupancy, shared sun and cooldowns. Only the first valid placement on a cell costs sun. The host controls global pause, shoveling, restarts and progression

At startup the game listens on an OS-assigned IPv4 TCP port. Guests can join once a battle snapshot is available. UDP on the same port is for discovery only. Snapshots and planting requests travel over TCP. The plaintext level ID matches a session and does not authenticate a host. Use a trusted network and avoid public port forwarding.

The host retains a separate private connection to the battle process. Guests can run scripts only on their own client. The guest connection does not forward console commands or arbitrary mod events. Opening the guest menu does not pause the host's battle.

| Trigger | Server events in order | Player fields |
| --- | --- | --- |
| Guest ready | `AddServerPlayerEvent`, `ClientLoadAddonsFinishServerEvent` | `id`, `playerId` |
| Planting | `PlantBeforeEvent`, `PlantAfterEvent` | `playerId` |
| Disconnect | `PlayerIntendLeaveServerEvent`, `DelServerPlayerEvent` | `playerId`, `id` |

`GetPlayerList()` includes the host (`local:1`) and current guests such as `guest:1`. Clients use `GetLocalPlayerId()` for their own ID and `GetLevelId()` for the current session. Reconnecting assigns a new guest ID.

## In-battle Python console

In any build, pause a battle and select `>_ 脚本`. Choose the client or server and click Run or press Ctrl + Enter. Escape returns to the pause screen. Confirm the risk warning before the first use in each battle scene.

- Use `clientApi` on the client and `serverApi` on the server. Both expose `levelId` and `CompFactory`. Single expressions display their value. Use `print` for multi-line statements
- Drafts, variables and the latest output are separate for each side until the session ends. Clearing output keeps variables. Output includes stdout, stderr, logs and Python tracebacks
- Client code stays in Unity. Server code uses the existing authenticated local TCP connection to the battle process. Run trusted code only. Scripts have local process privileges and changes to saves or entities are not rolled back
- Input and regular output are each limited to 8192 characters. A Python trace hook attempts to interrupt loops after three seconds. Blocking native calls cannot be interrupted, so avoid `time.sleep` and interactive input

## Troubleshooting

- Look for `Local Python mods`, `Loaded garden pack` and `Garden ready` in the Unity Console. Python stdout and logging reach Unity. Use `logging.exception` inside exception handlers.
- `Mod load failed, returning to core pack` means external packs failed startup. Check the traceback and restart after editing. Unhandled callback errors can stop the game loop.
- Scripts have no hot reload or dependency resolver. Some plant effects use built-in IDs. Enemies share a layered rig, so a default texture alone cannot replace the complete rig.
- Run the Windows regression suite or Android static checks in the [runtime guide](../Native/Runtime.en.md).

## Effect configuration

Define each effect in a JSON file under `behavior_pack/effects/`. Effects load before projectile references. Duplicate IDs and unknown effect references fail pack validation.

```json
{
  "format_version": "1.0.0",
  "garden:effect": {
    "identifier": "ha:frost",
    "color": [131, 223, 255],
    "speed_multiplier": 0.5,
    "particles": 6,
    "instant_damage": 0
  }
}
```

RGB channels range from 0 to 255 and multiply when combined. The particle count is 0 to 32. Movement, attack and ability clocks scale by `speed_multiplier` raised to `amplifier + 1`, capped at 16. Duration uses battle seconds and pauses with combat. A duration of zero applies `instant_damage × (amplifier + 1)` through normal damage handling without creating a timed effect.

Frost projectiles slow a target for four seconds. Cancelling the hit prevents both damage and the effect. Cancelling [WillAddEffectServerEvent](PvZ-Events.en.md#willaddeffectserverevent) only prevents the effect. See [CreateEffect](PvZ-Interfaces.en.md#createeffect).

```json
{
  "ha:projectile": {
    "speed": 320,
    "damage": 35,
    "effect": "ha:frost",
    "effect_amplifier": 0,
    "effect_duration": 4
  }
}
```
