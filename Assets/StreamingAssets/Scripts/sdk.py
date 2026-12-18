# -*- coding: utf-8 -*-
"""模组引擎、组件注册和事件分发"""
import pvz.engine
import pvz.net
import json
import math
from pathlib import Path
from collections import defaultdict
from contextlib import contextmanager
import traceback
from mod.common import log
from mod.common.entities import START_TICK, END_TICK, CLIENT_FRAME
from _garden_side import SIDE
if SIDE == "Client":
    from mod.client.ui.NativeScreenManager import NativeScreenManager
    from mod.client.component.engineCompFactoryClient import EngineCompFactoryClient
else:
    from mod.server.component.engineCompFactoryServer import EngineCompFactoryServer
    from mod.server.entityRuntime import EntityRuntime
from mod.loader import PackLoader, invoke
from mod.threads import Context


TICK_SECONDS = 1.0 / 30


def ReadJson(path):
    """
    读取 UTF-8 或带 BOM 的 JSON 文件
    :param path: JSON 文件路径
    :type path: pathlib.Path
    :return: 反序列化得到的 Python 值
    :rtype: dict|list|str|int|float|bool|None
    :raises OSError: 无法打开文件
    :raises ValueError: 文件编码或 JSON 格式错误
    """
    with path.open(encoding="utf-8-sig") as file:
        return json.load(file)


class Engine:
    """管理当前场景的模组、系统和监听器"""

    def __init__(self):
        """
        初始化系统表、事件监听表和组件工厂
        :return: 无返回值
        :rtype: None
        """
        self.side_systems = {SIDE: {}}
        self.instances = []
        self.hooks = []
        self.listeners = defaultdict(list)
        self.mods = []
        self.native = EntityRuntime(self) if SIDE == "Server" else None
        self.screens = NativeScreenManager(self) if SIDE == "Client" else None
        self.world = None
        self.tick_count = 0
        self.timers = {}
        self.dirty = False
        self.level_id = pvz.engine.GetLevelId()
        self.loader = PackLoader()
        self.factory = EngineCompFactoryServer(self) if SIDE == "Server" else EngineCompFactoryClient(self)
        self.logger = self.factory.CreateLog(self.level_id)
        self.player_id = pvz.engine.GetLocalPlayerId()
        self.client_factory = self.factory if SIDE == "Client" else None
        self.input = self.client_factory.CreateInput(self.level_id) if self.client_factory else None
        self.last_pointer = None
        self.client_elapsed = 0.0
        self.client_status = "ready"
        self.client_speed = 1
        self.closed = False
        self.console = None
        pvz.engine.SetEventHandler(self.OnNativeEvent)

    @property
    def active_pack(self):
        """
        读取本线程正在执行的模组
        :return: 当前模组根目录
        :rtype: Path|None
        """
        return getattr(Context, "pack", None)

    @contextmanager
    def scope(self, folder):
        """
        切换当前模组，退出时恢复之前的模组
        :param folder: 模组根目录
        :type folder: pathlib.Path
        :return: 切换模组的上下文管理器
        :rtype: ContextManager
        """
        previous = self.active_pack
        Context.pack = folder
        try:
            yield
        finally:
            Context.pack = previous

    def register_system(self, base, namespace, name, path):
        """
        加载系统类并检查继承关系和同端重名
        :param base: 当前端的系统基类
        :type base: type
        :param namespace: 模组命名空间
        :type namespace: str
        :param name: 发出事件的系统名称
        :type name: str
        :param path: 系统类导入路径
        :type path: str
        :return: 注册的系统实例
        :rtype: ServerSystem|ClientSystem
        """
        systems = self.side_systems[base.side]
        key = (namespace, name)
        if key in systems:
            raise ValueError(f"Duplicate {base.side} system {key}")
        cls = self.loader.resolve(self.active_pack, path)
        if not isinstance(cls, type) or not issubclass(cls, base):
            raise TypeError(f"{path} must inherit {base.__name__}")
        obj = cls(namespace, name)
        systems[key] = obj
        self.instances.append((self.active_pack, obj))
        return obj

    def initialize(self):
        """
        只在本进程初始化当前端的系统
        :return: 无返回值
        :rtype: None
        """
        self.InitSide(SIDE)
        pvz.net.SessionJoin(pvz.engine.GetPlatform() == 2)
        if SIDE == "Server":
            self.StartBattle()
        else:
            pvz.net.SessionReady()

    def InitSide(self, side):
        """
        在本端线程创建入口与系统
        :param side: 系统所属端
        :type side: str
        :return: 无返回值
        :rtype: None
        """
        for folder, cls in self.loader.entries:
            with self.scope(folder):
                entry = cls()
                self.hooks.append((folder, entry, side))
                invoke(entry, "Init" + side)

    def StartBattle(self):
        """
        在服务端创建首局并启动计时
        :return: 无返回值
        :rtype: None
        """
        self.native.BindBehaviors()
        self.side_systems["Server"]["core", "game"].Start()

    def DestroySide(self, side):
        """
        在各自线程逆序释放入口和系统
        :param side: 系统所属端
        :type side: str
        :return: 无返回值
        :rtype: None
        """
        if side == "Server":
            self.native.Reset()
        for folder, obj in reversed(self.instances):
            if obj.side == side:
                with self.scope(folder):
                    try:
                        obj.Destroy()
                    except Exception:
                        self.logger.Log(traceback.format_exc())
        for folder, entry, owner in reversed(self.hooks):
            if owner == side:
                with self.scope(folder):
                    try:
                        invoke(entry, "Destroy" + side)
                    except Exception:
                        self.logger.Log(traceback.format_exc())

    def shutdown(self):
        """
        在当前进程释放玩家、系统和原生回调
        :return: 无返回值
        :rtype: None
        """
        if self.closed:
            return
        self.closed = True
        pvz.net.SessionLeave()
        if self.screens:
            self.screens.Close()
        self.DestroySide(SIDE)
        pvz.engine.SetEventHandler(None)
        self.timers.clear()
        self.listeners.clear()
        self.instances.clear()
        self.hooks.clear()
        for systems in self.side_systems.values():
            systems.clear()
        self.loader.close()
        self.world = None

    def listen(self, side, namespace, system, name, instance, handler, priority, owner=None):
        """
        记录事件监听器并按优先级从高到低排序
        :param side: 运行端，取 Server 或 Client
        :type side: str
        :param namespace: 事件来源的命名空间
        :type namespace: str
        :param system: 发出事件的系统名称
        :type system: str
        :param name: 事件名称
        :type name: str
        :param instance: 回调所属的实例，通常传 self
        :type instance: object
        :param handler: 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典
        :type handler: Callable
        :param priority: 回调优先级，默认 0，值越大越先执行
        :type priority: int
        :param owner: 注册监听的系统实例
        :type owner: BaseSystem|None
        :return: 无返回值
        :rtype: None
        """
        listeners = self.listeners[side, namespace, system, name]
        listeners.append((priority, instance, handler, self.active_pack, owner))
        listeners.sort(key=lambda item: -item[0])

    def unlisten(self, side, namespace, system, name, instance, handler, priority, owner=None):
        """
        移除所有与参数匹配的监听器
        :param side: 运行端，取 Server 或 Client
        :type side: str
        :param namespace: 事件来源的命名空间
        :type namespace: str
        :param system: 发出事件的系统名称
        :type system: str
        :param name: 事件名称
        :type name: str
        :param instance: 回调所属的实例，通常传 self
        :type instance: object
        :param handler: 事件回调函数，无参数事件直接调用，其他事件传入一个参数字典
        :type handler: Callable
        :param priority: 回调优先级，默认 0，值越大越先执行
        :type priority: int
        :param owner: 注册监听的系统实例
        :type owner: BaseSystem|None
        :return: 无返回值
        :rtype: None
        """
        listeners = self.listeners[side, namespace, system, name]
        listeners[:] = [item for item in listeners if item[4] is not owner or item[:3] != (priority, instance, handler)]

    def unlisten_all(self, side, owner):
        """
        按注册系统实例隔离监听，保留同一回调在其他系统的注册
        :param side: 客户端或服务端
        :type side: str
        :param owner: 注册监听的系统
        :type owner: BaseSystem
        :return: 无返回值
        :rtype: None
        """
        for key, items in list(self.listeners.items()):
            if key[0] != side:
                continue
            items[:] = [item for item in items if item[4] is not owner]
            if not items:
                del self.listeners[key]

    def dispatch(self, side, namespace, system, name, args):
        """
        向本端匹配的监听器同步派发事件
        :param side: 运行端，取 Server 或 Client
        :type side: str
        :param namespace: 事件来源的命名空间
        :type namespace: str
        :param system: 发出事件的系统名称
        :type system: str
        :param name: 事件名称
        :type name: str
        :param args: 事件参数，传 None 时回调不接收参数
        :type args: dict|None
        :return: 监听器处理后的事件参数
        :rtype: dict|None
        """
        items = self.listeners.get((side, namespace, system, name), ())
        for item in tuple(items):
            if item not in items:
                continue
            _, _, handler, folder, _ = item
            with self.scope(folder):
                if args is None:
                    handler()
                else:
                    handler(args)
        return args

    def OnNativeEvent(self, client, name, payload):
        """
        接收 C# 同步事件，将允许修改的结果返回宿主
        :param client: 客户端为 1，服务端为 0
        :type client: int
        :param name: 引擎事件名
        :type name: str
        :param payload: 本端直接转换的事件字典，无参数时为 None
        :type payload: dict|None
        :return: 取消标记、伤害数值或表示维持原值的 -1
        :rtype: float
        """
        if name == "_GuestPlant" and not client:
            if self.world and self.world.status in ("ready", "playing"):
                if self.world.Plant(payload["identifier"], payload["row"], payload["col"], paid=True):
                    self.world.status = "playing"
                    self.dirty = True
                    return 1
            return 0
        if name == "_AttachEntity" and not client:
            self.world.AttachEntity(**payload)
            return 1
        if name == "LevelFinishedEvent":
            result = payload["result"]
            if client:
                self.client_status = result
            elif self.world is not None:
                self.world.status = result
        if name == "_BoardFeedback":
            data = payload
            pvz.clientnet.BoardFeedback(data["message"], data["sound"])
            return -1
        if name == "_Feedback":
            data = payload
            pvz.engine.Emit(2, data["sound"], 0, 0, 0, 0, data["volume"], 0)
            return -1
        if name == "_Timer":
            data = payload
            timer = self.timers.get(data["id"])
            if timer:
                if data["once"]:
                    del self.timers[data["id"]]
                folder, callback, args, kwargs = timer
                with self.scope(folder):
                    callback(*args, **kwargs)
            return -1
        if name in ("_Move", "_Freeze", "_Components"):
            data = payload
            unit = self.world.entities.get(data["id"])
            if unit:
                if name == "_Move":
                    if unit.col is not None:
                        self.world.grid.pop((unit.row, unit.col), None)
                        unit.col = data["col"]
                        self.world.grid[data["row"], unit.col] = unit
                    unit.row, unit.x, unit.y = data["row"], data["x"], data["y"]
                    vars(unit).pop("landing", None)
                elif name == "_Freeze":
                    unit.frozen = self.world.time if data["frozen"] else None
                else:
                    unit.components, unit.max_hp = data["components"], data["max"]
                    if "ha:health" in unit.components:
                        unit.components["ha:health"]["value"] = data["hp"]
                self.dirty = True
            return -1
        side = "Client" if client else "Server"
        # 即使没有模组监听，血量和移除事件也必须同步脚本镜像
        sync = name in ("HealthChangeServerEvent", "EntityRemoveEvent")
        if not sync and not self.listeners.get((side, "pvz", "engine", name)):
            return -1
        args = payload
        if name == "EntityRemoveEvent" and self.world:
            self.dirty = True
            try:
                self.world.OnEntityRemoved(int(args["entityId"]))
            except Exception:
                # 模组行为的 Stop 抛出异常时，其他监听器仍须收到移除事件
                self.logger.Log(traceback.format_exc())
        if name == "HealthChangeServerEvent" and self.world:
            unit = self.world.entities.get(int(args["entityId"]))
            if unit:
                unit.components["ha:health"]["value"] = args["to"]
        if name == "PlaySoundClientEvent":
            args["pos"] = tuple(args["pos"])
        self.engine_event(side, name, args)
        if name in ("DamageEvent", "ActuallyHurtServerEvent"):
            try:
                damage = float(args["damage"])
            except (ValueError, TypeError, KeyError, OverflowError):
                return -1
            return damage if math.isfinite(damage) and damage >= 0 else -1
        return 1 if args and args.get("cancel") is True else 0

    def engine_event(self, side, name, args=None):
        """
        以引擎身份向指定端派发事件
        :param side: 运行端，取 Server 或 Client
        :type side: str
        :param name: 事件名称
        :type name: str
        :param args: 事件参数，传 None 时回调不接收参数
        :type args: dict|None
        :return: 监听器处理后的事件参数
        :rtype: dict|None
        """
        return self.dispatch(side, "pvz", "engine", name, args)

    def notify(self, name, **args):
        """
        发送服务端战斗事件
        :param name: 事件名称
        :type name: str
        :param args: 传给监听器的关键字参数
        :type args: dict
        :return: 各监听器共用的事件参数字典
        :rtype: dict
        """
        return self.engine_event("Server", name, args)

    def SendEvent(self, sender, targetId, eventName, eventData):
        """
        通过 C# 本机 TCP 连接异步传递 JSON，事件来源固定为发送系统
        :param sender: 发送事件的系统
        :type sender: BaseSystem
        :param targetId: 接收玩家 ID，广播或发往服务端时传 None
        :type targetId: str|None
        :param eventName: 事件名
        :type eventName: str
        :param eventData: JSON 字典
        :type eventData: dict
        :return: 无返回值
        :rtype: None
        """
        if not isinstance(eventData, dict):
            raise TypeError("跨端事件参数必须是字典")
        if sender.side == "Server" and targetId not in (None, self.player_id):
            return
        server = sender.side == "Server"
        pvz.net.PostPacket(server, ["event", sender.namespace, sender.systemName, eventName, eventData])

    def Receive(self, server):
        """
        在接收端派发 C# 从 TCP 读出的完整消息
        :param server: 当前是否为服务端
        :type server: bool
        :return: 是否收到消息
        :rtype: bool
        """
        packets = pvz.net.ReceivePackets(server)
        for packet in packets:
            kind = packet[0]
            if kind == "quit" and server:
                break
            if kind == ("console" if server else "localConsole"):
                from mod.common.console import Execute
                if self.console is None:
                    self.console = {"__name__": "__console__", "levelId": self.level_id, "CompFactory": self.factory}
                ok, output = Execute(self.console, SIDE, packet[2])
                pvz.net.PostPacket(server, ["consoleResult", packet[1], ok, output])
            elif kind == "ready" and server:
                pvz.net.SessionReady()
            elif kind == "pointer" and server:
                pvz.servernet.ServerPointer(*packet[1:])
            elif kind == "log" and not server:
                pvz.engine.Emit(packet[1], packet[2], 0, 0, 0, 0, 0, 0)
            elif kind == "battle" and not server:
                data = packet[1]
                data = pvz.clientnet.ReadBattle(data)
                self.client_status, self.client_speed = data["status"], data["speed"]
                self.dispatch("Client", "core", "game", "GardenStateEvent", data)
            elif kind == "native" and not server:
                _, name, data = packet
                pvz.clientnet.ReadNative(name, data)
                self.OnNativeEvent(1, name, data)
            elif kind == "screen" and not server:
                if packet[1]:
                    self.screens.Open()
                else:
                    self.screens.Close()
                    self.client_elapsed = 0
            elif kind == "event":
                _, namespace, system, name, data = packet
                if server:
                    data["playerId"] = self.player_id
                self.dispatch("Server" if server else "Client", namespace, system, name, data)
        return bool(packets)

    def tick(self, side="Server"):
        """
        在本端推进一个固定逻辑步
        :param side: 当前执行端
        :type side: str
        :return: 无返回值
        :rtype: None
        """
        if side == "Server":
            pvz.engine.EntityCommand(START_TICK)
            self.tick_count += 1
        self.engine_event(side, "OnScriptTick" + side)
        for obj in tuple(self.side_systems[side].values()):
            with self.scope(obj.folder):
                obj.Update()
        pvz.engine.CheckHits()
        if side == "Server":
            pvz.engine.EntityCommand(END_TICK)

    def ServerFrame(self, dt):
        """
        接收客户端命令，推进固定逻辑步并发送快照
        :param dt: 服务端实际经过的秒数
        :type dt: float
        :return: 无返回值
        :rtype: None
        """
        changed = self.Receive(True)
        previous = self.tick_count
        if self.world.status == "playing":
            self.accumulator += dt * self.world.speed
            while self.accumulator + 1e-9 >= TICK_SECONDS and self.world.status == "playing":
                self.accumulator -= TICK_SECONDS
                self.tick()
        if previous != self.tick_count or changed or self.dirty:
            self.dirty = False
            self.engine_event("Server", "GameStateSyncEvent")

    def GetComponent(self, entity_id, name):
        """
        获取实体的组件数据
        :param entity_id: 本局实体实例的整数 ID
        :type entity_id: int
        :param name: 带命名空间的组件标识符，例如 ha:health
        :type name: str
        :return: 该实例的组件字典，实体或组件不存在时返回 None
        :rtype: dict|None
        """
        entity = self.world.entities.get(int(entity_id)) if self.world else None
        from copy import deepcopy
        return deepcopy(entity.components[name]) if entity and name in entity.components else None

    def Frame(self, dt, x, y, key):
        """
        接收 Unity 帧数据，处理客户端消息、输入和绘制
        :param dt: 渲染帧间隔，单位为秒
        :type dt: float
        :param x: 指针横坐标
        :type x: float
        :param y: 指针纵坐标
        :type y: float
        :param key: 按键编号，-1 表示宿主退出
        :type key: int
        :return: 无返回值
        :rtype: None
        """
        log.Drain()
        if key == -1:
            try:
                self.shutdown()
            finally:
                log.Flush()
            return
        if SIDE == "Server":
            self.ServerFrame(dt)
            return
        if key == -2:
            # 控制台保持双端消息流动，编辑代码不会派发棋盘输入
            self.Receive(False)
            return
        if (x, y) != self.last_pointer:
            self.last_pointer = (x, y)
            pvz.net.PostPacket(False, ["pointer", x, y])
        self.Receive(False)
        pvz.engine.EntityCommand(CLIENT_FRAME, 0, dt, x, y)
        self.input.position = (x, y)
        self.input.key = key
        self.input.dt = dt
        self.engine_event("Client", "GameInputEvent")
        if self.client_status == "playing":
            self.client_elapsed += dt * self.client_speed
            while self.client_elapsed + 1e-9 >= TICK_SECONDS:
                self.client_elapsed -= TICK_SECONDS
                self.tick("Client")
        self.screens.Tick()
        self.engine_event("Client", "GameDrawEvent")
        self.engine_event("Client", "GameRenderAfterEvent")
