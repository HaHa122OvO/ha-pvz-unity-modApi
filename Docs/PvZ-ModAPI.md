# 植物大战僵尸 · PvZ ModAPI 开发指南

**简体中文** · [English](PvZ-ModAPI.en.md)

[接口索引](./PvZ-Interfaces.md) · [事件索引](./PvZ-Events.md) · [二维坐标及运行限制](#二维坐标及运行限制)

Windows x64 使用 CPython 3.13，Android ARM64 使用 CPython 3.14。包清单 format_version 为 1。服务端负责本地对局，客户端负责表现，两端共享当前游戏进程。

第一次开发模组时，可以先[安装示例包](#安装与入口)，再了解[双端系统的注册和生命周期](#系统和生命周期)。

[接口调用原理](#接口调用原理) · [主线程与延迟执行](#主线程与延迟执行) · [双端通信](#双端通信) · [SQLite 存档](#sqlite-存档) · [绘制界面](#在界面上显示指针坐标) · [添加植物](#用-json-新增植物) · [关卡和解锁](#白天篇与关前选卡) · [排错](#日志与排错)

## 安装与入口

脚本目录使用带 UTF-8 编码声明的 `__init__.py`。将工程根目录的 `ExampleMods/SunBonus` 复制到游戏数据目录下的 `Mods`。具体路径见 Unity 日志里的 `Local Python mods`。游戏启动时扫描 Mods 下带 manifest.json 的直接子目录。重启游戏或重新进入 Unity 播放模式，查看日志中的 `Loaded garden pack sun_bonus`。每 5 次命中会额外掉落 25 点阳光。

```text
Mods/SunBonus/
├── manifest.json
├── behavior_pack/
│   ├── modconfigs/bonus.json
│   └── scripts/
│       ├── __init__.py
│       ├── modMain.py
│       └── server.py
└── resource_pack/              可选
    └── modconfigs/             客户端配置
```

行为包下递归发现所有 `modMain.py`，目录名使用合法 Python 标识符。每个入口只做绑定和注册。类路径从行为包根目录算起，例如 `scripts.server.SunBonus`。多个包可以各自使用 scripts 目录，包内引用相邻模块时优先使用相对导入。每个脚本包使用唯一的 namespace。纯 JSON 包可以省略脚本。

**manifest.json**

```json
{"namespace": "sun_bonus", "format_version": 1}
```

**behavior_pack/scripts/modMain.py**

```python
# -*- coding: utf-8 -*-
"""阳光奖励模组入口"""
from mod.common.mod import Mod
import mod.server.extraServerApi as serverApi


@Mod.Binding(name="sun_bonus", version="1.0.0")
class SunBonusMod:
    """注册阳光奖励系统"""

    @Mod.InitServer()
    def InitServer(self):
        """
        在服务端初始化时注册奖励系统
        :return: 无返回值
        :rtype: None
        """
        serverApi.RegisterSystem("sun_bonus", "bonus", "scripts.server.SunBonus")
```

**behavior_pack/modconfigs/bonus.json**

```json
{"hits": 5, "sun": 25}
```

**behavior_pack/scripts/server.py**

```python
# -*- coding: utf-8 -*-
"""阳光奖励模组服务端逻辑"""
import mod.server.extraServerApi as serverApi

ServerSystem = serverApi.GetServerSystemCls()
levelId = serverApi.GetLevelId()
CompFactory = serverApi.GetEngineCompFactory()


class SunBonus(ServerSystem):
    """按弹体累计命中次数掉落阳光"""

    def __init__(self, namespace, systemName):
        """
        读取奖励配置，监听关卡就绪和命中事件
        :param namespace: 模组命名空间
        :type namespace: str
        :param systemName: 系统名称
        :type systemName: str
        :return: 无返回值
        :rtype: None
        """
        super().__init__(namespace, systemName)
        config = serverApi.GetModConfigJson("bonus")
        self.interval = max(1, int(config.get("hits", 5)))
        self.amount = int(config.get("sun", 25))
        self.game = CompFactory.CreateGame(levelId)
        self.logger = CompFactory.CreateLog(levelId)
        ns = serverApi.GetEngineNamespace()
        engine = serverApi.GetEngineSystemName()
        self.ListenForEvent(ns, engine, "LevelModLoadedEvent", self, self.Reset)
        self.ListenForEvent(ns, engine, "core:hit", self, self.OnHit)

    def Reset(self, args):
        """
        每局重新统计命中次数
        :param args: 关卡就绪事件参数，包含 levelId
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        self.hits = 0

    def OnHit(self, args):
        """
        命中次数达到配置的间隔时在目标附近掉落阳光
        :param args: 命中事件参数，target 为目标实体 ID，projectile 为弹体 ID
        :type args: dict
        :return: 无返回值
        :rtype: None
        """
        self.hits += 1
        if self.hits % self.interval == 0:
            pos = CompFactory.CreatePos(args["target"]).GetPos()
            if pos:
                x, y = pos
                self.game.DropSun(x, y - 33, self.amount, y + 10)
                self.logger.Log(f"SunBonus: +{self.amount}")
```

## 系统和生命周期

1. 引擎先读 core，再按目录顺序读外部包。入口用 `@Mod.Binding(name=..., version=...)` 标记顶层类，支持从父类继承生命周期方法。服务端、客户端分别创建入口实例。
2. `@Mod.InitServer()` 和 `@Mod.InitClient()` 内分别调用该端的 `RegisterSystem(namespace, systemName, clsPath)`。返回构造好的系统实例。同一端重复名称会报错。服务端类必须继承 `serverApi.GetServerSystemCls()`，客户端类必须继承 `clientApi.GetClientSystemCls()`。在 `__init__(self, namespace, systemName)` 内先执行 `super().__init__(namespace, systemName)`。
3. 对局数据准备好后，两端依次触发 [`LoadServerAddonScriptsAfter`](./PvZ-Events.md#loadserveraddonscriptsafter)、[`LoadClientAddonScriptsAfter`](./PvZ-Events.md#loadclientaddonscriptsafter)。每次进入关卡或重开，两端各收到一次 [`LevelModLoadedEvent`](./PvZ-Events.md#levelmodloadedevent)，参数字典含 `levelId`。重开时系统实例复用，在该事件里清理每局状态。
4. 两端分别以每游戏秒 30 步执行本端的 [服务端 Tick](./PvZ-Events.md#onscripttickserver) 或 [客户端 Tick](./PvZ-Events.md#onscripttickclient)，随后调用本端系统的 `Update()`。两端之间没有逐帧等待或固定先后顺序。暂停、等待开局和结算期间停止战斗计时。
5. 离开场景时先在服务端停止战斗和行为、销毁系统、执行入口销毁钩子，再回收客户端和解释器。每一端都按逆序释放。关卡重开保留系统实例。

退出时可在系统的 `Destroy()` 中调用 [`UnListenAllEvents()`](./PvZ-Interfaces.md#unlistenallevents)，一次移除当前系统在本端注册的监听。

## 接口调用原理

服务端和客户端运行在同一个 Unity 进程中。服务端负责战斗规则，客户端负责表现和输入。客户端在 Unity 主线程运行，服务端在 GardenServer 工作线程运行。它们共享一个 CPython 解释器和全局解释器锁。

### 引擎如何启动 Python

1. 加载战斗场景时，`GardenHost.cs` 调用原生库 `GardenNative` 导出的 `garden_start`，传入脚本路径和 C# 回调。
2. `Native/Garden.c` 注册内置模块 `_unity`，启动 CPython 并调用 `Scripts/boot.py` 的 `Start()`。该函数加载模组并返回绑定到当前引擎的 `Engine.Frame`。
3. 创建 `Engine` 时，`Scripts/sdk.py` 通过 `_unity.entity(BIND_API)` 通知 C#。随后 `GardenModApi.Bind()` 用 CPython 的 `PyModule_AddFunctions` 把 C# 回调注册为 `_unity.Call`。模组只需要导入公开的 `serverApi` 或 `clientApi`。

### 以读取实体坐标为例

```python
import mod.server.extraServerApi as serverApi

CompFactory = serverApi.GetEngineCompFactory()


def OnEntityAdded(self, args):
    """
    在实体加入事件中读取该实体当前的二维坐标
    :param args: 实体加入事件参数，包含实例 ID
    :type args: dict
    :return: 无返回值
    :rtype: None
    """
    pos = CompFactory.CreatePos(args["entityId"]).GetPos()
    if pos is not None:
        x, y = pos
        print("实体坐标", x, y)
```

假设 [AddEntityServerEvent](./PvZ-Events.md#addentityserverevent) 传入的实体 ID 为 `"17"`。

| 步骤 | 代码位置 | 处理过程 |
| --- | --- | --- |
| 创建组件 | `mod/common/components.py` | `CreatePos("17")` 返回绑定实体 ID 的 `ServerPosition`，此时还没有查询坐标 |
| 发起查询 | `mod/common/actor.py` | `GetPos()` 调用 `Call("GetPos", "17", False)`，最后一项表示从服务端查询 |
| 传递参数 | `mod/common/bridge.py` | 把方法名和参数编码为 `["GetPos", ["17", false]]`，调用 `_unity.Call` |
| 查找实体 | `GardenModApi.cs`、`GardenServices.cs`、`GardenActors.cs` | `Invoke` 校验调用线程并解析请求，`ModCall` 转到 `ActorCall`，按实例 ID 和调用端查询实体表 |
| 返回结果 | `mod/common/actor.py` | C# 返回 JSON 数组，例如 `[515, 227]`。Python 将其转换为元组 `(515, 227)`。找不到实体时返回 `None` |

每次执行 `GetPos()` 都重新查询，因此同一个组件能读到移动后的坐标。`_unity.Call` 返回以 `!` 开头的错误消息时，`bridge.Call` 会抛出 `ValueError`。

其他接口也有各自的调用路径。例如 `IsEntityAlive` 通过 `_unity.entity` 传递操作编号和实例 ID，由 `Native/Garden.c` 调用 C# 的实体回调。`GetModConfigJson` 则由 `mod/runtime.py` 根据当前模组和调用端直接读取配置文件。

### 事件如何返回模组

本端事件由 C# 通过 `GardenEvents.Send` 调用 `garden_event`。原生桥接层同步调用 `Engine.OnNativeEvent`，SDK 再按调用端、来源和事件名查找监听器。例如 [PlantBeforeEvent](./PvZ-Events.md#plantbeforeevent) 的监听器可以设置 `args["cancel"] = True`。监听器执行结束后，SDK 将取消结果返回给 C#，引擎据此决定是否继续种植。可修改的字段见[事件索引](./PvZ-Events.md)。

### 主线程与延迟执行

Unity 每帧经 `GardenHost.Update()` 和 `garden_frame` 调用客户端 `Engine.Frame()`。服务器在独立线程中使用单调时钟，每个逻辑步为 1/30 秒。单次恢复最多累计 0.25 秒，避免长时间阻塞后瞬间补算整段战斗。

在服务端回调里调用 `time.sleep(2)` 会暂停服务端约两秒。客户端仍可绘制最后收到的状态，输入等服务端恢复后处理。客户端回调里调用 `sleep` 仍会卡住 Unity 画面。持续占用解释器锁的扩展也会影响两端。场景启动和退出需要等待服务端完成初始化或清理。

要在两秒后执行一次操作，可以在系统初始化或一次性事件中登记[定时器](./PvZ-Interfaces.md#addtimer)。

```python
import mod.server.extraServerApi as serverApi

game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
timer = game.AddTimer(2.0, print, "已过去两秒战斗时间")
```

- 服务端按每秒 30 个逻辑步推进。暂停战斗时停止计时，双倍速下两秒战斗时间约为一秒现实时间。
- 客户端使用 `clientApi` 获取游戏组件，按传入的帧时间推进。游戏内暂停菜单打开时，只要场景仍在更新，客户端定时器就继续计时。
- 提前取消可调用 [`game.CancelTimer(timer)`](./PvZ-Interfaces.md#canceltimer)。定时器在创建它的那一端执行，耗时操作会阻塞该端。

## 宿主与模组列表

C# 在 CPython 启动前扫描内置包和外部模组，读取清单，递归查找行为包的 `modMain.py`，构建卡片列表、客户端贴图索引和实体类型表。Python 根据入口模块路径注册系统，按已整理的行为列表加载类。调用以下接口即可读取数据副本，无需自行扫描目录或维护类型编号。

```python
import mod.server.extraServerApi as serverApi

mods = serverApi.GetModList()
game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
cards = game.GetCardList()
flower = game.GetEntityConfig("core:flower")
goals = game.GetPythonBehaviors("core:flower")
```

`clientApi.GetModList()` 和 `serverApi.GetModList()` 返回按实际加载顺序排列的列表。每项包含 `namespace`、`folder`、`behaviorPack`、`resourcePack` 和 `entries`。例如内置包的 `entries` 是 `["scripts.modMain"]`，纯数据包的入口列表为空。行为配置按优先级升序返回，包含 `name`、`module_path`、`class_name`、`priority`、`arg_dict` 和 `control_flags`。构造行为实例时仅传实体 ID 和参数字典。

## SQLite 存档

游戏在数据目录的 `Garden.db3` 中用 `garden_data` 表保存进度。默认使用 `Application.persistentDataPath`。Windows 新安装的目录为 `%USERPROFILE%\AppData\LocalLow\哈氏集团\植物大战僵尸`。若旧目录 `%USERPROFILE%\AppData\LocalLow\DefaultCompany\pvz` 已有 Garden.db3 或 Mods，继续使用旧目录中的存档、模组和模组数据库。安卓使用 Unity 返回的应用持久目录。

| 数据 | 存储键 |
| --- | --- |
| 最高通关关卡、已解锁植物 | `Garden.Day.Wins`、`Garden.Plants.Unlocked` |
| 关卡附加数据 | `Garden.ExtraData` |
| 客户端配置 | `Garden.Config.save.配置名`、`Garden.Config.global.配置名` |

首次创建数据库时复制旧 PlayerPrefs 中的进度、植物和关卡附加数据。旧的客户端自定义键在第一次按名称读取时迁移，旧值保留。内置配置名仍由所有模组共享，建议用命名空间作前缀。战场临时实体和波次不会跨进程恢复。模组清单、关卡定义和静态配置继续使用 JSON。

游戏启动时将 `sqlite3` 绑定到 `mod.common.sqlite`。两端均可 `import sqlite3`，在模组回调中调用 [sqlite3.Open](./PvZ-Interfaces.md#open)。Python 通过 `_unity.Call` 把操作交给 C#，由 sqlite-net 创建连接、绑定参数、执行查询和管理事务，不加载 CPython 的 `_sqlite3`。这里只提供项目文档列出的接口，无法直接替换完整的 Python DB-API。每个模组使用 `ModData/命名空间.db3`，同模组的两端分别创建连接。优先使用参数绑定，及时结束事务并关闭连接。不要把连接对象发给另一端。

## 读取 JSON

`GetModConfigJson(path)` 自动定位当前模组的 `modconfigs/` 目录。传入配置名即可，子目录用 `/` 分隔，文件名的 `.json` 后缀可以省略。

| 调用 | 实际读取的文件 |
| --- | --- |
| `serverApi.GetModConfigJson("bonus")` | `behavior_pack/modconfigs/bonus.json` |
| `serverApi.GetModConfigJson("monster")` | `behavior_pack/modconfigs/monster.json` |
| `serverApi.GetModConfigJson("monster/walker")` | `behavior_pack/modconfigs/monster/walker.json` |
| `clientApi.GetModConfigJson("monster/walker.json")` | `resource_pack/modconfigs/monster/walker.json` |

在对应端的系统初始化或事件回调中读取配置。每次调用都会重新读取 UTF-8 文件，支持 BOM。文件不存在、路径越界、格式错误或顶层不是对象时返回 `{}`。修改返回值不会写回文件。

## 双端通信

把服务端和客户端代码分别放进 `scripts/server` 和 `scripts/client`。共用的 `modMain.py` 顶层建议只导入装饰器，在对应的初始化方法里导入本端 API。客户端导入 `mod.server.extraServerApi`、服务端导入 `mod.client.extraClientApi` 都会抛出 `ModuleNotFoundError`。普通导入和 `importlib.import_module` 都检查当前端。此检查用于发现误用，模组仍有本机脚本权限。

`GardenTransport.cs` 在回环地址上建立一对 TCP 套接字，连接完成后关闭监听。跨端事件按 UTF-8 JSON 逐行传输，每条消息上限 4 MiB，每端待发送缓存上限 16 MiB。每个方向独立保序。只有本机客户端可以连接，未开放远程联机。

发送函数返回时对方可能尚未处理消息。需要结果时，请先监听回复事件，再发送请求。参数必须是可序列化为 JSON 的字典。接收方得到独立副本，来源填写发送方的命名空间和系统名。战斗快照、音效和服务端产生的客户端实体通知也经 TCP 投递。本端可取消事件仍同步派发。

| 接口 | 用途 |
| --- | --- |
| `self.CreateEventData()` | 返回一个空字典。 |
| `ClientSystem.NotifyToServer(eventName, eventData)` | 发送请求，引擎填入真实的本地 `playerId`。 |
| `ServerSystem.NotifyToClient(targetId, eventName, eventData)` | 将消息发给指定玩家，单机模式只投递给本机 ID。 |
| `ServerSystem.BroadcastToAllClient(eventName, eventData)` | 广播给当前客户端。 |
| `clientApi.GetLocalPlayerId()` | 获取本机玩家 ID。 |
| `self.BroadcastEvent(eventName, eventData)` | 在同一端派发事件，回调共享参数字典。 |

下面的客户端与服务端类分别注册为 `demo` 的 `client` 和 `server` 系统。客户端在关卡就绪后调用 `RequestSun()`。

```python
import mod.client.extraClientApi as clientApi


class Client(clientApi.GetClientSystemCls()):
    def __init__(self, namespace, systemName):
        super().__init__(namespace, systemName)
        self.ListenForEvent("demo", "server", "SunReply", self, self.OnSun)

    def RequestSun(self):
        self.NotifyToServer("QuerySun", self.CreateEventData())

    def OnSun(self, args):
        self.sun = args["sun"]
```

```python
import mod.server.extraServerApi as serverApi


class Server(serverApi.GetServerSystemCls()):
    def __init__(self, namespace, systemName):
        super().__init__(namespace, systemName)
        self.ListenForEvent("demo", "client", "QuerySun", self, self.OnQuery)

    def OnQuery(self, args):
        game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
        self.NotifyToClient(args["playerId"], "SunReply", {"sun": game.GetSun()})
```

内置客户端通过 `GardenActionEvent` 发送按键与画布坐标。服务端自行计算行列并校验请求，使用 `GardenStateEvent` 广播绘制快照，通过 `PlaySoundEvent`、`GardenHintEvent` 通知客户端播放声音和显示提示。客户端不持有服务端的 Game 或 Battle 对象。

## 在界面上显示指针坐标

在客户端系统的构造函数中获取组件。下面的示例用输入组件读取指针位置，再用画布组件绘制坐标。将类保存为 `behavior_pack/scripts/hud.py`。在已绑定的入口类里添加 `@Mod.InitClient()` 方法，在方法内导入 clientApi 并调用 `clientApi.RegisterSystem("sun_bonus", "hud", "scripts.hud.Hud")`。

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
        self.ListenForEvent(clientApi.GetEngineNamespace(),
                            clientApi.GetEngineSystemName(),
                            "GameRenderAfterEvent", self, self.OnRender)

    def OnRender(self):
        x, y = self.pointer.GetMousePosition()
        self.ui.DrawRect(535, 100, 182, 32, 0x181E22CC)
        self.ui.DrawText(f"坐标 {x:.0f}, {y:.0f}", 535, 100, 18)
```

[`GameRenderAfterEvent`](./PvZ-Events.md#gamerenderafterevent) 在客户端每个 Unity 渲染帧绘制完关卡后触发一次，包括暂停期间。回调无参数。每帧重新提交需要显示的内容。坐标原点在画布左上，图片、矩形与文字的坐标均表示中心点。颜色采用 `0xRRGGBBAA`。

只在游戏主线程上调用 Unity 组件。输入键码见 [`GetKeyDown`](./PvZ-Interfaces.md#getkeydown)，图片路径和绘制参数见 [`DrawImage`](./PvZ-Interfaces.md#drawimage)。

## 用 JSON 新增植物

以下是独立的 `garden_demo` 包，使用已有的射击组件和弹体。准备两张自己的 PNG，分别放到 `resource_pack/textures/sprout.png` 和 `resource_pack/textures/card.png`。卡面图片需自带费用数字，示例费用为 75。

**`manifest.json`**

```json
{
  "format_version": 1,
  "namespace": "garden_demo",
  "cards": ["garden_demo:sprout"]
}
```

**`behavior_pack/entities/sprout.json`**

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

**`resource_pack/entity/sprout.entity.json`**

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

从主菜单进入选卡，找到清单中声明的植物。行为包和资源包的 identifier 必须一致。静态植物只需提供默认贴图和种子卡。下文以拳拳萝卜为例说明动画配置。

### 植物名称和简介

每个资源包可提供 UTF-8 编码的 `resource_pack/texts/zh_CN.lang`。键中的标识符保留命名空间。

```text
## 名称和图鉴简介
entity.ha_fist:radish.name=拳拳萝卜
entity.ha_fist:radish.description=挥拳攻击同排前方最近的地面敌人，每拳造成 85 点伤害。
```

第一个等号分隔键值。支持 UTF-8 BOM、`##` 注释、制表符加 `#` 的行尾注释和 `\n` 换行。按模组加载顺序合并，后加载包中的同名键覆盖先前值。缺少名称时显示完整标识符，缺少简介时图鉴留空。选卡时把指针移到任一卡片即可看名称与简介。图鉴依次展示初始植物、各关卡的奖励植物和其余已注册植物，重复项只显示一次。

客户端和服务端都可以调用 `CreateGame(levelId).GetChinese(key)`。参数和返回值均为 `str`，找不到译文时原样返回键。C# 按加载顺序合并各包的语言文件，Python 通过组件接口查询内存中的译文。编辑语言文件后重新进入关卡即可刷新。

```python
import mod.server.extraServerApi as serverApi

CompFactory = serverApi.GetEngineCompFactory()
levelId = serverApi.GetLevelId()
GetChinese = CompFactory.CreateGame(levelId).GetChinese
name = GetChinese("entity.core:pea.name")  # 豌豆射手
tip = GetChinese("level.day.1.tip")
```

客户端脚本中用 `import mod.client.extraClientApi as clientApi` 取得本端的组件工厂和关卡 ID，调用方法相同。任意自定义键都可以查询。比如语言文件写入 `ha_fist.ui.title=训练场`，即可用 `GetChinese("ha_fist.ui.title")` 读取。

客户端调用 `CompFactory.CreateGame(levelId).GetClientEntityConfig(identifier)`，可从返回字典读取 `display_name` 和 `description`。若种子卡顶部留白，可以在客户端实体 description 设置 `"card_label": true`，战斗卡栏会在上方绘制名称。内置关卡提示也来自同一个语言文件，键为 `level.day.1.tip` 至 `level.day.10.tip`。

### 逐帧动画与贴图切换

同一植物的待机、受损和攻击共用一个实体 ID。C# 在读取资源包时检查帧文件和控制器引用，每个实体各自计时，暂停冻结。可将下列三个控制器和动画定义区放在独立目录中，供包内多个实体复用。也可以把 `animations`、`animation_controllers` 和 `render_controllers` 的顶层对象合并到一个客户端实体 JSON 中，与 `garden:client_entity` 同级。相同资源只声明一次。

**客户端实体** `resource_pack/entity/radish.entity.json`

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

**动作片段** `resource_pack/animations/radish.animation.json`

```json
{
  "format_version": "1.0.0",
  "animations": {
    "animation.ha_fist.idle": {"loop": true, "fps": 17, "frame_count": 36},
    "animation.ha_fist.punch": {"loop": false, "fps": 30, "frame_count": 18}
  }
}
```

**状态切换** `resource_pack/animation_controllers/radish.animation_controllers.json`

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

每个逻辑帧只执行首个满足条件的转换。支持 `query.is_attacking`、`!query.is_attacking`、`query.all_animations_finished`、`query.health_ratio` 与 0 到 1 数值的大小比较，以及 `query.mod.*` 的非零判断和前缀 `!` 取反。仅有待机的实体可直接在 `scripts.animate` 写 `["idle"]`，省去状态控制器。

**贴图选择** `resource_pack/render_controllers/radish.render_controllers.json`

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

`textures` 的键为动作别名。`{frame}` 从 0 起算，也可写成 `Texture.default` 等客户端贴图引用。每个动作支持 1 至 1024 帧。战斗按每秒 30 个逻辑帧采样，高帧率片段可能跳过中间帧。内置示例见 `resource_pack/animation_controllers/core.animation_controllers.json`，其中豌豆射手按攻击状态切换，坚果墙按剩余血量比例切换。

### 客户端查询变量

```python
import mod.client.extraClientApi as clientApi
CompFactory = clientApi.GetEngineCompFactory()
levelId = clientApi.GetLevelId()
key = "query.mod.ha_fist_punch"
CompFactory.CreateQueryVariable(levelId).Register(key, 0.0)

# 收到服务端的出拳事件，entityId 为本次出拳的植物实例编号
query = CompFactory.CreateQueryVariable(entityId)
query.Set(key, 1.0)
current = query.Get(key)
```

变量随关卡组件注册，实体各自保存单精度数值。未赋值时读取注册默认值，未注册或实例已移除时读取结果为 None。C# 在变量变化时立即检查未冻结实体的动画切换，不额外推进播放时间。拳拳萝卜在客户端 Update 中将触发值重置为 0，动作结束后由控制器回到待机。客户端只控制画面，伤害由服务端行为判定。自绘时也可使用 `CreateUI(levelId).DrawEntity(entityId, x, y, width, height)`。

### 与网易客户端渲染接口的对应关系

本工程实现了上述查询变量和二维逐帧配置，每个实体使用一个动画入口和一个渲染控制器。网易文档中的 `CreateActorRender`、`AddActorTexture`、`AddActorAnimation`、`AddActorAnimationController`、`AddActorScriptAnimate`、`AddActorRenderController`、`RebuildActorRender` 仅作为接口设计参考，当前没有开放动态增改控制器、完整 Molang、骨骼动画或材质混合。

### C# 内置组件字段

| 组件 | 字段与含义 |
|---|---|
| `ha:plant` | `cost` 阳光费用、`cooldown` 卡片恢复秒数。 |
| `ha:health` | `value` 初始血量，运行时保存当前血量。植物和敌人需要正数血量。 |
| `ha:shooter` | `interval` 发射间隔、`projectile` 弹体类型 ID、`direction` 朝向，`burst` 每轮发射数量，默认 1，范围 1 至 8。 |
| `ha:walker` | `speed` 每秒移动距离、`dps` 每秒伤害。每半秒咬一次。可选 `vault: true`，第一次遇到植物时跳过，落地减速。 |
| `ha:projectile` | `speed` 每秒移动距离、`damage` 单次命中伤害。可选 `slow` 为命中后减速持续秒数，速度减半。 |
| `ha:blast` | `delay` 等待秒数、`damage` 伤害、`radius` 横向半径、`rows` 上下各影响的行数。开启 `trigger` 后等待敌人进入范围再引爆。 |
| `ha:chomp` | `range` 吞食距离，`digest` 消化秒数。吞食会走正常伤害事件。 |
| `ha:ignite` | `projectile` 穿过该植物时转化成的弹体类型 ID。 |
| `ha:slam` | `range` 触发距离、`damage` 落地伤害。 |

### Python 自定义行为

本项目将 C# 基础组件命名为 `ha:<组件名>`，自定义行为使用 `python:<行为名>`。实体 ID、贴图引用和事件继续沿用资源包自己的命名空间。自定义行为直接放在 `garden:entity.components` 内。一个实体可配置多个不同名称的节点。

向日葵的生产计时由 `behavior_pack/scripts/server/producer.py` 实现。它只生成可收集的阳光，拾取才会增加 C# 保存的余额。下面是 `flower.json` 中的行为片段。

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

| 字段 | 约定 |
| --- | --- |
| `priority` | 必填整数，值越小优先级越高。同级冲突时保留已运行节点，同时启动时按配置顺序。 |
| `module_path` | 必填，相对当前行为包的模块路径，不写 .py。 |
| `class_name` | 必填，继承 `serverApi.GetCustomGoalCls()`。重写构造函数时调用 `super().__init__(entityId, argsJson)`。 |
| `arg_dict` | 可选字典，默认空字典。每个实例收到独立深拷贝，只有其中的值传给构造函数的第二个参数。 |
| `control_flags` | 可选字符串列表，可用 move、look、jump。任一标志相同即互斥。空列表允许与其他行为并行。move 也接管本步的基础行走或弹体移动。 |

下面的类与上面的配置配套。生产行为在第 6 秒加行号时首次触发，之后按参数间隔生产。每个实例独立计时。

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
            self.remaining = max(1, round(30 * args["interval"]))
            x, y = self.pos.GetPos()
            self.game.DropSun(x + 34, y - 43, args["value"], y + 16)
```

服务端每秒处理 30 个逻辑步，暂停时停止。待机行为通过 `CanUse()` 判断是否开始，取得控制权后执行一次 `Start()`。运行中的行为每步检查 `CanContinueToUse()`，通过后可执行 `Tick()`。高优先级节点可以打断与其冲突且允许打断的低优先级节点。`CanBeInterrupted()` 应返回固定布尔值。停止、被打断、移除、重开或退出时调用 `Stop()`。

### 阳光和弹体

使用 `factory.CreateGame(levelId)` 的 `GetSun()`、`SetSun(amount)` 和 `AddSun(amount)` 读写 C# 中的整数余额。`AddSun` 返回操作后的余额。购买判定、扣费和冷却由 C# 在同一次调用中处理。

在行为中调用 `CompFactory.CreateProjectile(self.GetEntityId()).Fire("core:seed", "left")` 可直接发射一颗弹体。成功返回实例 ID。自动发射用 `ha:shooter`，方向 `right` 或 `left`，默认向右。C# 按每步经过的整段路径检查同一行的目标。转化后保留方向。命中事件与可修改伤害的事件仍在 Python 派发。

### 原生界面代理

原生布局位于 `Packs/core/resource_pack/ui/main.json`，全名 `ha.main`。这是本项目的 JSON UI 子集。控件数组按顺序绘制，使用 `name`、`type`、`offset`、`size`、`texture`、`text` 等字段。坐标为控件中心，来自左上角的像素偏移。按钮命中区域跟随控件中心和大小。卡槽、进度条以及弹窗的显示逻辑由 C# 处理。

在客户端系统的构造函数中调用 `clientApi.GetNativeScreenManagerCls().instance().RegisterScreenProxy("ha.main", "scripts.hud.GardenProxy")`，在同一模组的 `behavior_pack/scripts/hud.py` 内定义代理。

```python
import mod.client.extraClientApi as clientApi


class GardenProxy(clientApi.GetUIScreenProxyCls()):
    def OnCreate(self):
        node = self.GetScreenNode()
        node.GetBaseUIControl("/start").SetText("开始挑战")
        node.GetBaseUIControl("/guide").SetVisible(False)
        node.GetBaseUIControl("/pause").SetPosition((1010, 36))
```

`RegisterScreenProxy` 注册成功返回 True，重复或无效注册返回 False。`UnRegisterScreenProxy(screenName, proxyClassName)` 取消后续创建。每局重新创建代理，依次调用 `OnCreate()`、每个渲染帧的 `OnTick()` 和关闭前的 `OnDestroy()`。旧控件在重开后失效。找不到控件时 `GetBaseUIControl` 返回 None。支持 `SetVisible`、`SetPosition`、`SetSize`、标签或按钮的 `SetText`、图片或按钮的 `SetSprite`。贴图传原生 textures 下的文件名，不带扩展名。常用路径包括 `/sun`、`/card0` 至 `/card4`、`/shovel`、`/wave`、`/speed`、`/pause`、`/continue` 和 `/restart`。自定义叠加绘制仍可使用 `GameRenderAfterEvent`。

## 白天篇与关前选卡

在 Unity 中打开 `Assets/Scenes/GardenMenu.unity` 进入主界面。直接运行 `MorningGarden.unity` 时保留独立的调试关。主菜单从 `Packs/core/behavior_pack/day.json` 读取关卡。每关配置 `identifier` 唯一标识符、`rewards.unlock_plants` 通关奖励、`rows` 开放行、`sun` 初始阳光、`plants` 初始布阵和 `waves` 出怪表。行列均从 0 开始，时间以开战后的秒数计算。白天篇通关进度保存在本机 SQLite 的 `Garden.Day.Wins`。

从主菜单选择“载入 Mod ZIP”，选择根目录或唯一一级目录包含 `manifest.json` 的压缩包。确认信任后安装到数据目录下的 `Mods/<namespace>`，同名目录不会覆盖。每包最多 4096 项，单文件最大 32 MiB，解压总量不超过 128 MiB。安装时校验静态配置，进入关卡时才执行脚本。Python 拥有本机用户权限，仅安装可信来源的模组。

模组在清单的 `cards` 中声明植物标识符，资源包为对应实体提供 `textures.default` 和 `textures.card`。使用图集时可在图片路径末尾添加 `#左,上,宽,高`，单位是像素。模组卡可以在关前选卡中翻页查找，最多携带五张。点击已选卡取消，选满后点击新卡替换第 5 张。进入关卡后，按 1 至 5 选种，S 切换铲子，右键取消，空格或 Esc 暂停。

```python
game = serverApi.GetEngineCompFactory().CreateGame(serverApi.GetLevelId())
day = game.GetDay()  # 1 至 10，调试关为 0
deck = game.GetCardList()  # 本局携带的卡片标识符
```

### 通关奖励与植物解锁

`manifest.json` 中的 `cards` 注册全部卡片，`starting_plants` 指定开局可选的卡片。内置包只发放 `core:pea`。模组未配置 `starting_plants` 时，未列为通关奖励的模组卡默认可用。显式填写空数组 `[]` 时，模组卡要靠奖励或脚本解锁。

内置关卡在 `day.json` 对应关卡中填写奖励。模组可以在自己的 `behavior_pack/level_rewards.json` 写入一个对象或对象数组，按关卡标识符追加奖励。下面的配置会让玩家在通过 1-3 后同时获得内置坚果墙和拳拳萝卜，要求已注册 `ha_fist:radish`，且它没有作为初始植物发放。

```json
{
  "identifier": "core:day_3",
  "rewards": {
    "unlock_plants": ["ha_fist:radish"]
  }
}
```

宿主校验关卡和植物卡标识符，按包加载顺序合并、去重。C# 维护波次队列，每步检查越界和场上敌人。越界判负优先，待生成队列和场上敌人都为空才判胜。每局只结算一次。通过 [GetBattleResult](./PvZ-Interfaces.md#getbattleresult) 查询，或监听 双端引擎事件 [LevelFinishedEvent](./PvZ-Events.md#levelfinishedevent)。胜利时 C# 在同一个 SQLite 事务内写入 `Garden.Day.Wins` 和 `Garden.Plants.Unlocked`。存档以植物标识符记录，不依赖运行时类型编号。加载时会按已通过的关卡补发奖励，包括旧存档和后安装的模组。卸载模组后相应卡片不显示，已保存的记录保留。重玩早期关卡也能选择已经解锁的卡片。独立调试关展示所有卡片，胜利不推进白天篇。

```python
import mod.server.extraServerApi as serverApi

CompFactory = serverApi.GetEngineCompFactory()
levelId = serverApi.GetLevelId()
plants = CompFactory.CreatePlant(levelId)
owned = plants.GetUnlockedPlants()  # 按选卡顺序返回 list[str]
ready = plants.IsPlantUnlocked("ha_fist:radish")  # bool
# 仅在模组需要主动发奖时调用，通关奖励无需再发一次
added = plants.UnlockPlant("ha_fist:radish")  # 仅首次解锁返回 True
```

`CreatePlant` 仅服务端提供，关卡 ID 无效时返回 `None`。未知标识符和非植物卡查询、解锁均返回 `False`。新解锁的卡在下一次选卡时可用，本局的 `GetCardList()` 保持不变。

C# 管理选种、冷却、格子占用、扣费及铲除。模组可通过 [`PlantBeforeEvent`](./PvZ-Events.md#plantbeforeevent) 取消种植，通过 [`PlantAfterEvent`](./PvZ-Events.md#plantafterevent) 和 [`EntityRemoveEvent`](./PvZ-Events.md#entityremoveevent) 观察变化。客户端原生 UI 代理支持 `/pause`、`/continue`、`/restart`、`/choose` 和 `/home` 控件。

## 二维坐标及运行限制

位置、范围查询、形状和偏移量使用 `(x, y)`。左上角为原点，向右和向下递增，场地宽 1067、高 600。旋转为顺时针角度。颜色使用 0 至 1 的 RGB 或 RGBA，缩放使用两个正数。板面深度测试用实体前后两层表示，绑定本地玩家会跟随指针。`SetBoardFaceCamera(False)` 后才应用旋转角。

- `GetPvZVersion()` 读取 Unity 项目发布版本，当前为 `1.0`。`GetEngineVersion()` 读取 Unity 引擎版本。`GetPlatform()` 在 Windows、iOS、Android 分别返回 0、1、2，其他平台返回 -1。当前随项目提供 Windows x64 和 Android ARM64 运行库。
- 本地玩家是消息和指针的标识符，没有独立战斗模型、装备、附魔或攻击力。`GetEntityDamage` 返回直接攻击的配置值，普通敌人使用每秒伤害，抛射物与技能不计入。`targetEntityId` 预留给目标加成。免伤仅阻止普通伤害，实例及其状态随对局清空。
- `GetEngineEnum().EntityType` 支持 `Plant`、`Enemy`、`Zombie`、`Projectile`、`Mob`、`All`。周围查询不含中心实体，矩形查询要求两个轴上的终点都大于起点，碰撞盒仅接触边缘时不计入。战斗实体和纯客户端实体分别查询。
- 过滤器可嵌套 `all_of`、`any_of`、`none_of`。条件包括 `is_family`、`is_type`、`is_identifier`、`has_component` 和 `has_tag`。`operator` 可用 `not` 或 `!=` 反选。`subject` 按候选实体处理。没有装备系统，`has_equipment` 直接判为不具有装备。
- 动态组件使用行为包的 `ha:` 名称，攻击覆盖使用 `ha:attack`。也可按名称操作实体 JSON 的 `component_groups`。每次修改先验证整个实例定义，不能删除必需组件、动态加载 `python:` 行为或向其他实例传播。标签和实例附加数据随实体释放。关卡附加数据和客户端配置存入本机 SQLite，支持全局和当前存档两个配置区。
- 服务端定时器按每秒 30 次的战斗逻辑步运行，暂停时停止。客户端定时器按渲染帧时间推进。重复回调最多每步一次，场景退出时释放。`GetServerTickTime` 返回上一步耗时，单位毫秒。
- 声音可用内置 `Resources/Garden` 资源名或 `resource_pack/sounds/sound_definitions.json` 定义。每个定义使用 `sounds` 的第一条，支持本地 WAV、OGG、MP3。背景音乐使用 `category` 为 `music` 的定义。Unity 音源的 pitch 上限为 3。音频文件异步解码，返回编号表示已受理。位置衰减以画布中心为听音点，一格按 80 画布单位折算。
- 音效错误码是字符串。`"-2"` 表示位置无效或界面音效播放失败，`"-3"` 表示已有同名背景音乐，`"-4"` 表示场景声音不可用，`"-5"` 表示绑定目标不存在，`"-6"` 表示超出距离。
- 图形使用客户端画布，圆不需要平面参数，球使用二维线框投影。分段上限 512。`GetEngineEnum().ShapeType` 的 Box、Line、Arrow、Circle、Sphere、Text 依次为 0 至 5。创建后持续显示，直至删除或重开。

## 内置对局对象 Battle

可从服务端 [`core:level_started`](./PvZ-Events.md#corelevel_started) 的 `args["world"]` 取得本局对象。以下方法来自当前的 `Battle` 实现，直接调用会依赖游戏内部结构。行号从 0 到 4，列号从 0 到 8。逻辑画布为 1067 × 600，左上为原点，向右和向下递增。格子中心为 `(214 + 80 * col, 128 + 99 * row)`。

| 属性或方法 | 用途 |
|---|---|
| `world.sun`、`world.time`、`world.status` | 阳光余额、战斗秒数、状态。状态可为 ready、playing、paused、won、lost。 |
| `world.grid.get((row, col))` | 取格子中的植物对象，空格返回 `None`。 |
| `world.entities.get(entity_id)` | 取实例对象，可读取 `id, name, kind, row, col, x, age, components, max_hp`。 |
| `world.GetLane(row, kind)` | 返回指定行与类型的实例列表。类型为 `plant`、`enemy` 或 `projectile`。 |
| `world.Create(identifier, row, x)` | 创建并返回实例，横坐标使用画布坐标。适合弹体或敌人。 |
| `world.Plant(name, row, col)` | 放置植物并触发种植事件。调用方需检查范围、空格、费用与冷却。该方法直接写入格子，返回 `None`。 |
| `world.Damage(target, amount, source)` | 对目标结算伤害并处理死亡。target 和 source 都传实例对象。 |
| `world.Remove(unit)` | 移除实例对象并发送事件。 |
| `world.DropSun(x, y, amount, target)` | 生成可收集阳光。最后一个参数是落点的纵坐标。 |

## 日志与排错

模组入口导入前已安装标准输出和 Python 根日志处理器。直接使用 `print("阳光", amount)` 或 `logging.getLogger(__name__)` 即可在 Unity Console 查看。无需调用 `basicConfig`。默认记录 DEBUG 及以上级别，工作线程的完整日志在主线程下一帧转发。未换行的输出可用 `print(..., flush=True)` 立即提交。

| Python | Unity |
| --- | --- |
| `print()`、`logging.debug()`、`logging.info()`、`Log()` | `Debug.Log` |
| `logging.warning()`、`LogWarning()` | `Debug.LogWarning` |
| 标准错误流、`logging.error()`、`logging.exception()`、`logging.critical()`、`LogError()` | `Debug.LogError` |

`logging.exception()` 在异常处理块中保留回溯。记录错误后仍会继续更新。未经处理并传到宿主的异常会停止本次游戏更新。

### 常见问题与当前限制

- 在 Unity Console 或游戏的 `%USERPROFILE%\AppData\LocalLow\哈氏集团\植物大战僵尸\Player.log` 查找 `Local Python mods`、`Loaded garden pack` 和 `Garden ready`。前者给出实际扫描路径。
- 出现 `Mod load failed, returning to core pack` 表示启动加载时发生异常，本次会跳过全部外部包，重新加载内置包。运行过程中回调抛错可能中断游戏更新。先查日志中的 Python 回溯。
- 当前加载器按启动时的目录读取文件。修改后需要重新启动。暂未提供脚本热重载或依赖版本解析接口。
- 目前敌人使用共用的分层骨骼，支持 `textures.hat`。部分植物形变和弹体尺寸由 `view.py` 按内置 ID 判断。自定义敌人的 `textures.default` 无法直接换掉整套骨骼。
- 内置关卡 `morning.json` 的初始植物和波次条目会自动补 `core:`。外部敌人可在脚本中用 `world.Create("garden_demo:runner", 2, 1010)` 生成，前提是已定义对应实体。
- 工程源码相对 `Assets/StreamingAssets/` 可查 `Scripts/sdk.py`、`Scripts/boot.py` 和 `Packs/core/behavior_pack/scripts/` 下的 `server/battle.py`、`server/game.py`、`client/display.py`、`client/view.py`。Windows 包里的对应根目录是 `Garden_Data/StreamingAssets/`。

在项目根目录用 PowerShell 7 运行 `./Tests/NativeEvents/Verify.ps1` 可进行两轮回归。测试调用实际项目的 C# 事件代码、桥接 DLL 和内置 Python，在内存中以模拟输入与音频指令验证事件，不生成游戏包。
