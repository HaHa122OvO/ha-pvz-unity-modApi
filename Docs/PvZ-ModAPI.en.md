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

The client runs on Unity's main thread. The local server runs on a worker thread. They share a process and an interpreter. Importing the opposite side's SDK raises `ModuleNotFoundError`. This check helps catch mistakes and cannot isolate untrusted code. Use client callbacks for input, audio and drawing, and server callbacks for game state.

Combat advances in 1/30 second steps. System updates stop during ready, pause and settlement. `EntityTickServerEvent` is separately limited to 20 Hz for registered types. Render events continue during pauses. Blocking the client with `time.sleep` stalls Unity. Blocking the server delays simulation. Use a timer on the correct side instead.

```python
import mod.server.extraServerApi as serverApi
game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
timer = game.AddTimer(2.0, print, 'Two seconds elapsed')
```

For example, look up an entity when it is added. A component binds the instance ID and delegates the operation to C# through `_unity`. Native callbacks can send cancellation flags or changed damage back before a synchronous operation finishes.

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
| `ha:projectile` | `speed` and `damage`. Optional `slow` halves speed for the specified seconds |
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

## Levels and rewards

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

## Troubleshooting

- Look for `Local Python mods`, `Loaded garden pack` and `Garden ready` in the Unity Console. Python stdout and logging reach Unity. Use `logging.exception` inside exception handlers.
- `Mod load failed, returning to core pack` means external packs failed startup. Check the traceback and restart after editing. Unhandled callback errors can stop the game loop.
- Scripts have no hot reload or dependency resolver. Some plant effects use built-in IDs. Enemies share a layered rig, so a default texture alone cannot replace the complete rig.
- Run the Windows regression suite or Android static checks in the [runtime guide](../Native/Runtime.en.md).
