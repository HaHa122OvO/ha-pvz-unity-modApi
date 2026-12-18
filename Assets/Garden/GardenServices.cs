using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

internal static partial class GardenEntities
{
    static string LevelId => GardenTransport.Level;
    static string LocalId => GardenTransport.Player;
    const string DataKey = "Garden.ExtraData";
    static JObject levelData;
    static bool levelDirty;
    static long timerId, tickStart;
    static double tickMillis;
#if UNITY_5_3_OR_NEWER
    static string gameVersion;
#endif
    sealed class TimerEntry { public double Left, Period; public bool Client; }
    static readonly Dictionary<long,TimerEntry> timers = new Dictionary<long,TimerEntry>();

    /// <summary>
    /// 开始测量本次服务端逻辑步，并按固定的三十分之一秒推进服务端定时器
    /// </summary>
    internal static void StartTick()
    {
        tickStart = System.Diagnostics.Stopwatch.GetTimestamp();
        AdvanceTimers(false, 1.0/30);
        AdvanceWaves();
    }

    /// <summary>
    /// 按端推进计时，使用快照允许回调新增或取消定时器，重复计时保留余量，避免在一帧内补发多次
    /// </summary>
    /// <param name="client">是否推进客户端定时器</param>
    /// <param name="dt">本步经过的秒数</param>
    static void AdvanceTimers(bool client, double dt)
    {
        if (timers.Count == 0) return;
        foreach (var pair in timers.ToArray())
        {
            var timer = pair.Value;
            if (timer.Client != client || !timers.ContainsKey(pair.Key)) continue;
            timer.Left -= dt;
            if (timer.Left > 1e-8) continue;
            if (timer.Period == 0) timers.Remove(pair.Key);
            else timer.Left = timer.Period - (-timer.Left % timer.Period);
            GardenEvents.Send(client, "_Timer", new JObject { ["id"]=pair.Key, ["once"]=timer.Period==0 });
        }
    }

    /// <summary>
    /// 将批量写入但还未提交的关卡数据保存到本地
    /// </summary>
    static void SaveWorldData()
    {
        if (!levelDirty) return;
        GardenStore.Write(DataKey,levelData.ToString(Formatting.None));
        levelDirty = false;
    }

    /// <summary>
    /// 读取 JSON 对象，未配置或无法解析时返回空对象
    /// </summary>
    /// <param name="name">持久化存储键名</param>
    /// <returns>已保存的数据对象，缺失时返回空对象</returns>
    static JObject ReadSaved(string name)
    {
        try { return GardenModApi.Parse(GardenStore.Read(name,"{}")) as JObject ?? new JObject(); }
        catch (JsonException) { return new JObject(); }
    }

    /// <summary>
    /// 根据关卡 ID 或实体 ID 分开保存附加数据，临时实体的数据不会被下一局复用
    /// </summary>
    /// <param name="op">宿主操作名</param>
    /// <param name="a">按接口定义排列的参数数组</param>
    /// <returns>附加数据或写入操作结果</returns>
    static JToken DataCall(string op,JArray a)
    {
        bool level = (string)a[0] == LevelId;
        Unit u = null;
        if (!level && !Lookup(a[0],false,out u))
            return op.StartsWith("Get",StringComparison.Ordinal) ? JValue.CreateNull() : new JValue(false);
        var data = level ? (levelData ?? (levelData=ReadSaved(DataKey)))
                         : (u.Data ?? (u.Data=u.SavedData==null ? new JObject() : (JObject)GardenModApi.Parse(u.SavedData)));
        if (op == "GetWholeExtraData") return data;
        if (op != "SaveExtraData")
        {
            string key = a[1].Type == JTokenType.String ? (string)a[1] : null;
            if (op == "GetExtraData") return key == null ? null : data[key];
            if (string.IsNullOrEmpty(key)) return false;
            if (op == "CleanExtraData") { if (!data.Remove(key)) return false; }
            else if (op == "SetExtraData") data[key] = a[2];
            else return false;
            if (level) levelDirty = true;
            if (op == "SetExtraData" && !(bool)a[3]) return true;
        }
        // 实例没有跨局身份，实体数据随本局实例保存，关卡数据独立持久化
        if (level) SaveWorldData();
        else
        {
            u.SavedData = data.ToString(Formatting.None);
            u.Data = null;
        }
        return true;
    }

    /// <summary>
    /// 仅接受字母、数字和下划线组成的键名，区分当前存档和全局配置
    /// </summary>
    /// <param name="op">宿主操作名</param>
    /// <param name="a">按接口定义排列的参数数组</param>
    /// <returns>读取到的配置或保存操作结果</returns>
    static JToken ConfigCall(string op,JArray a)
    {
        string name = (string)a[0];
        bool get = op=="GetConfigData";
        if (string.IsNullOrEmpty(name) || name.Any(c=>c!='_' && !char.IsLetterOrDigit(c)))
            return get ? (JToken)new JObject() : new JValue(false);
        string key = "Garden.Config."+((bool)a[1] ? "global." : "save.")+name;
        if (get) return ReadSaved(key);
        if (!(a[2] is JObject obj)) return false;
        GardenStore.Write(key,obj.ToString(Formatting.None));
        return true;
    }

    /// <summary>
    /// 将 Python 组件请求分派给对应的宿主功能，平台信息取自正在运行的 Unity 实例
    /// </summary>
    /// <param name="op">宿主操作名</param>
    /// <param name="a">按接口定义排列的参数数组</param>
    /// <returns>宿主返回的值，无返回值时为空引用</returns>
    internal static JToken ModCall(string op, JArray a)
    {
        CheckSide(op);
        switch (op)
        {
            case "GetModList": return mods;
            case "GetPythonBehaviors": return GetPythonBehaviors((string)a[0]);
            case "GetCardList": return GetCardList();
            case "GetEntityConfig": return definitionsByName.TryGetValue((string)a[0], out var def) ? def : null;
            case "GetClientEntityConfig": return clientDefinitions.TryGetValue((string)a[0], out var view) ? view : null;
            case "GetBehaviorBindings": return bindings;
            case "GetEntityTypeId": return byName[(string)a[0]].Id;
            case "GetEntityIdentifier": return identifiers[(int)a[0]];
            case "GetEntityCount": return types.Count;
            case "Hurt": return Hurt((JObject)a[0]);
#if !GARDEN_SERVER
            case "Screen": return GardenScreen.Execute((int)a[0], a[1]);
#endif
            case "AddEffectToEntity": case "GetAllEffects": case "HasEffect":
            case "GetLoadEffects": case "RemoveEffectFromEntity": return EffectCall(op,a);
            case "ServerPointer":
                if (GardenTransport.Server && Scalar(a[0],out double x) && Scalar(a[1],out double y))
                { PointerX=x; PointerY=y; }
                return null;
            case "SessionJoin": Join(GardenTransport.Server ? GardenTransport.Mobile : (bool)a[0]); return null;
            case "SessionReady": Ready(); return null;
            case "SessionLeave": Leave(); return null;
            case "GetPlayerList": return Players();
            case "WatchHits": return WatchHits((string)a[0],(bool)a[1]);
            case "CheckHits": CheckHits(); return null;
            case "SyncBattle": SendBattle((JObject)a[0]); return null;
            case "ReadBattle": ReadBattle((JObject)a[0]); return a[0];
            case "ReadNative": ReadNative((string)a[0],a[1] as JObject); return null;
            case "PostPacket":
                GardenTransport.PostScript((bool)a[0],(JArray)a[1]);
                return null;
            case "ReceivePackets": return GardenTransport.Drain((bool)a[0]);
            case "BoardFeedback": GardenScreen.Feedback((string)a[0],(string)a[1]); return null;
            case "GetLevelConfig": return GetLevelConfig();
            case "StartLevel": StartLevel(); return null;
            case "GetWaveState": return GetWaveState();
            case "ClearPendingWaves": pendingEnemies.Clear(); enemyCount = spawnedCount; return null;
            case "GetBattleResult": return battleResult;
            case "SQLite":
                if (!mods.Any(pack => (string)pack["namespace"] == (string)a[0]))
                    throw new ArgumentException("模组尚未加载");
                return GardenSqlite.Call(a);
            case "GetLocalPlayerId": return LocalId;
            case "GetLevelId": return LevelId;
            case "GetServerTickTime": return tickMillis;
            case "GetChinese": return Translate((string)a[0],(string)a[0]);
            case "GetPlatform":
#if UNITY_IOS && !UNITY_EDITOR
                return 1;
#elif UNITY_ANDROID && !UNITY_EDITOR
                return 2;
#elif UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN || !UNITY_5_3_OR_NEWER
                return 0;
#else
                return -1;
#endif
#if UNITY_5_3_OR_NEWER
            case "GetPvZVersion": return gameVersion;
            case "GetEngineVersion": return Application.unityVersion;
            case "GetFps": return Time.unscaledDeltaTime>0 ? 1.0/Time.unscaledDeltaTime : 0.0;
            case "GetClipboardContent":
                try { return GUIUtility.systemCopyBuffer ?? ""; } catch { return null; }
            case "SetClipboardContent":
                if (a[0].Type != JTokenType.String) return false;
                try { GUIUtility.systemCopyBuffer=(string)a[0]; return true; } catch { return false; }
            case "GetIP":
                try {
                    var ip = System.Net.Dns.GetHostAddresses(System.Net.Dns.GetHostName()).FirstOrDefault(x=>
                        x.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork && !System.Net.IPAddress.IsLoopback(x));
                    return ip?.ToString() ?? "127.0.0.1";
                } catch { return ""; }
#endif
#if !UNITY_5_3_OR_NEWER
            case "GetPvZVersion": return GardenTransport.Version;
#endif
            case "GetConfigData": case "SetConfigData": return ConfigCall(op,a);
            case "GetExtraData": case "GetWholeExtraData": case "SetExtraData":
            case "SaveExtraData": case "CleanExtraData": return DataCall(op,a);
            case "AddTimer":
                if (!Scalar(a[1],out double seconds) || seconds < 0) return null;
                timers[++timerId] = new TimerEntry { Client=(bool)a[0], Left=seconds,
                    Period=(bool)a[2] ? Math.Max(1e-6,seconds) : 0 };
                return timerId;
            case "CancelTimer":
                return timers.TryGetValue((long)a[1], out var timer) && timer.Client==(bool)a[0] && timers.Remove((long)a[1]);
            case "Audio": return AudioCall?.Invoke((string)a[0],(JArray)a[1]) ?? new JValue(false);
            case "TextBoard": return GardenTextBoards.Call((string)a[0],(JArray)a[1]);
            case "Draw": return GardenDrawing.Call((string)a[0],(JArray)a[1]);
            default: return ActorCall(op,a);
        }
    }
    /// <summary>
    /// 按资源包覆盖顺序向音频宿主提供资源目录
    /// </summary>
    internal static IEnumerable<string> ResourceFolders => mods.Select(m=>(string)m["resourcePack"]);

    /// <summary>
    /// 客户端每帧更新音源位置与播放状态的回调，参数为经过的秒数
    /// </summary>
    internal static System.Action<float> AudioUpdate { get; set; }

    /// <summary>
    /// 客户端音频组件的命令处理回调
    /// </summary>
    internal static Func<string,JArray,JToken> AudioCall { get; set; }
}
