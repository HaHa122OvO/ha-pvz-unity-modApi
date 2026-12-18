using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    /// <summary>
    /// 已解析的出怪计划，时间使用从开局起算的逻辑步数
    /// </summary>
    struct EnemyEntry
    {
        internal int Tick, Wave, Type, Row;
        internal double X;
    }

    static readonly Queue<EnemyEntry> pendingEnemies = new Queue<EnemyEntry>();
    static int levelTick, currentWave, waveCount, enemyCount, spawnedCount;
    static bool breached, levelStarted;
    static string battleResult;
    static JObject levelConfig;

    /// <summary>
    /// 读取本关配置并保留服务端出怪表，脚本只接收布阵和关卡信息
    /// </summary>
    /// <returns>去除出怪表的关卡配置副本</returns>
    static JObject GetLevelConfig()
    {
        levelConfig = GardenRun.Day > 0 ? (JObject)Progress.Days[GardenRun.Day - 1]
            : JObject.Parse(File.ReadAllText(Path.Combine(coreFolder, "behavior_pack", "morning.json")));
        var config = (JObject)levelConfig.DeepClone();
        config.Remove("waves");
        return config;
    }

    /// <summary>
    /// 清空上一局的出怪计划、进度和结算锁
    /// </summary>
    static void ResetOutcome()
    {
        pendingEnemies.Clear();
        levelTick = currentWave = waveCount = enemyCount = spawnedCount = 0;
        breached = levelStarted = false;
        battleResult = null;
    }

    /// <summary>
    /// 校验各波的时间、行号、敌人类型和可选横坐标，初始布阵完成后生成零时刻的敌人
    /// </summary>
    static void StartLevel()
    {
        if (levelStarted) throw new InvalidOperationException("本局已开始");
        if (!(levelConfig?["waves"] is JArray waves))
            throw new InvalidDataException("关卡缺少 waves 数组");
        var entries = new List<EnemyEntry>();
        int previous = 0;
        for (int i = 0; i < waves.Count; i++)
        {
            if (!(waves[i] is JArray wave)) throw new InvalidDataException($"第 {i + 1} 波必须为数组");
            foreach (var token in wave)
            {
                if (!(token is JArray e) || e.Count < 3 || e.Count > 4 || !IsWaveNumber(e[0]) ||
                    e[1].Type != JTokenType.Integer || e[2].Type != JTokenType.String ||
                    (e.Count == 4 && !IsWaveNumber(e[3])))
                    throw new InvalidDataException($"第 {i + 1} 波出怪格式错误 {token}");
                double seconds = (double)e[0], x = e.Count == 4 ? (double)e[3] : 1010;
                int row = (int)e[1];
                string name = (string)e[2];
                if (!name.Contains(":")) name = "core:" + name;
                if (!(seconds >= 0 && seconds <= int.MaxValue / 30.0) ||
                    double.IsNaN(x) || double.IsInfinity(x) || !OpenRow(row) || !byName.TryGetValue(name, out var type) ||
                    type.Kind != Kind.Enemy)
                    throw new InvalidDataException($"第 {i + 1} 波出怪参数无效 {token}");
                int tick = checked((int)Math.Ceiling(seconds * 30));
                if (tick < previous) throw new InvalidDataException($"第 {i + 1} 波出怪时间倒序");
                entries.Add(new EnemyEntry { Tick = tick, Wave = i + 1, Type = type.Id, Row = row, X = x });
                previous = tick;
            }
        }
        levelStarted = true;
        waveCount = waves.Count;
        currentWave = waveCount > 0 ? 1 : 0;
        enemyCount = entries.Count;
        foreach (var entry in entries) pendingEnemies.Enqueue(entry);
        SpawnDueEnemies();
    }

    /// <summary>
    /// 判断出怪参数是否为数值类型
    /// </summary>
    /// <param name="token">待检查的配置项</param>
    /// <returns>整数或浮点数返回真</returns>
    static bool IsWaveNumber(JToken token) => token.Type == JTokenType.Integer || token.Type == JTokenType.Float;

    /// <summary>
    /// 在服务端固定逻辑步内推进计时，暂停和结算期间不推进
    /// </summary>
    static void AdvanceWaves()
    {
        if (battleResult != null || pendingEnemies.Count == 0) return;
        levelTick++;
        SpawnDueEnemies();
    }

    /// <summary>
    /// 按配置顺序生成本步到期的敌人，取消生成仍消耗该条目，切换波次时通知客户端播放音效
    /// </summary>
    static void SpawnDueEnemies()
    {
        while (pendingEnemies.Count > 0 && pendingEnemies.Peek().Tick <= levelTick)
        {
            var entry = pendingEnemies.Dequeue();
            spawnedCount++;
            if (entry.Wave != currentWave)
            {
                currentWave = entry.Wave;
                GardenEvents.Client("_Feedback", new JObject {
                    ["sound"] = currentWave == waveCount ? "FinalWave" : "groan1", ["volume"] = .4 });
            }
            var unit = TrySpawn(entry.Type, entry.Row, entry.X, 1);
            if (unit == null) continue;
            if (!GardenEvents.Server("_AttachEntity", new JObject {
                ["entityId"] = unit.Id, ["identifier"] = Name(unit), ["row"] = unit.Row, ["x"] = unit.X }))
            {
                units.Remove(unit.Id);
                throw new InvalidOperationException($"无法挂接实体行为 {Name(unit)}");
            }
            if (units.ContainsKey(unit.Id)) Announce(unit);
        }
    }

    /// <summary>
    /// 获取同步到客户端的波次进度，已处理数量包含被模组取消的生成请求
    /// </summary>
    /// <returns>当前波次、总波数、已处理条目数和总条目数</returns>
    static JObject GetWaveState() => new JObject {
        ["wave"] = currentWave, ["waves"] = waveCount, ["count"] = spawnedCount, ["total"] = enemyCount };

    /// <summary>
    /// 越界优先于清场，每局只发一次结果、通关奖励和音效
    /// </summary>
    static void ResolveBattle()
    {
        if (battleResult != null) return;
        if (!breached && (pendingEnemies.Count != 0 || units.Values.Any(u => u.Type.Kind == Kind.Enemy)))
            return;
        if (!breached) Progress.Win(GardenRun.Day);
        battleResult = breached ? "lost" : "won";
        GardenEvents.Client("_Feedback",new JObject {
            ["sound"] = breached ? "loseMusic" : "winMusic", ["volume"] = .55
        });
        var data = new JObject {
            ["levelId"] = LevelId, ["day"] = GardenRun.Day, ["result"] = battleResult
        };
        GardenEvents.Server("LevelFinishedEvent", data);
        GardenEvents.Client("LevelFinishedEvent", data);
    }
}
