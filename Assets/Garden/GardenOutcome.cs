using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    static readonly Queue<JArray> pendingEnemies = new Queue<JArray>();
    static bool breached;
    static string battleResult;

    /// <summary>清空上一局的波次队列和结算锁</summary>
    static void ResetOutcome()
    {
        pendingEnemies.Clear();
        breached = false;
        battleResult = null;
    }

    /// <summary>按关卡顺序登记待生成的敌人，返回本局总数</summary>
    static int BeginWaves(JArray waves)
    {
        ResetOutcome();
        for (int wave = 0; wave < waves.Count; wave++)
            foreach (var entry in waves[wave])
                pendingEnemies.Enqueue(new JArray(wave, entry.DeepClone()));
        return pendingEnemies.Count;
    }

    /// <summary>按游戏时间取出本步应生成的敌人，生成被取消也会消耗该项</summary>
    static JArray DueEnemies(double time)
    {
        var result = new JArray();
        while (pendingEnemies.Count > 0 && (double)pendingEnemies.Peek()[1][0] <= time)
            result.Add(pendingEnemies.Dequeue());
        return result;
    }

    /// <summary>越界优先于清场，每局只发一次结果、通关奖励和音效</summary>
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
