using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

// 关卡顺序来自内置包，附加包只能追加奖励，不会改写出怪表
internal sealed class GardenProgress
{
    const string WinsKey = "Garden.Day.Wins";
    const string PlantsKey = "Garden.Plants.Unlocked";
    readonly Dictionary<string,List<string>> rewards = new Dictionary<string,List<string>>();
    readonly List<string> initial = new List<string>();
    readonly List<string> defaults = new List<string>();
    readonly HashSet<string> saved = new HashSet<string>();
    readonly HashSet<string> available = new HashSet<string>();
    bool dirty;
    internal readonly JArray Days;

    /// <summary>
    /// 已注册且按选卡顺序排列的植物卡标识符
    /// </summary>
    internal string[] Cards { get; private set; }

    /// <summary>
    /// 当前已解锁且仍在已加载卡组中的植物标识符
    /// </summary>
    internal IEnumerable<string> Available => Cards.Where(IsUnlocked);

    /// <summary>
    /// 存档中已通过的最高白天关卡序号
    /// </summary>
    internal int Wins { get; private set; }

    /// <summary>
    /// 最近一次通关后生成的植物解锁提示
    /// </summary>
    internal string UnlockMessage { get; private set; }

    /// <summary>
    /// 读取白天关卡并建立关卡标识符与植物奖励的对应关系
    /// </summary>
    /// <param name="core">内置核心模组根目录</param>
    internal GardenProgress(string core)
    {
        Days = JArray.Parse(File.ReadAllText(Path.Combine(core,"behavior_pack","day.json")));
        if (Days.Count == 0) throw new InvalidDataException("白天关卡不能为空");
        foreach (var day in Days)
        {
            string id = (string)day["identifier"];
            if (string.IsNullOrWhiteSpace(id) || rewards.ContainsKey(id))
                throw new InvalidDataException("缺少或重复的关卡 identifier " + id);
            rewards.Add(id, new List<string>());
            AddRewards(day);
        }
    }

    /// <summary>
    /// 检查解锁配置中的植物标识符数组，拒绝空值和非字符串项
    /// </summary>
    /// <param name="value">待解析的配置数组</param>
    /// <param name="field">用于定位错误的配置字段名</param>
    /// <returns>按原顺序读取的植物标识符序列</returns>
    static IEnumerable<string> ReadList(JToken value, string field)
    {
        if (!(value is JArray list) || list.Any(x => x.Type != JTokenType.String || string.IsNullOrWhiteSpace((string)x)))
            throw new InvalidDataException(field + " 必须是植物标识符数组");
        return list.Values<string>();
    }

    /// <summary>
    /// 将附加奖励合并到指定关卡，保持顺序并去重
    /// </summary>
    /// <param name="entry">包含关卡标识符和奖励植物的配置条目</param>
    void AddRewards(JToken entry)
    {
        if (!(entry is JObject obj) || obj["identifier"]?.Type != JTokenType.String ||
            !rewards.TryGetValue((string)obj["identifier"], out var list))
            throw new InvalidDataException("奖励引用未知关卡 " + entry);
        if (!(obj["rewards"] is JObject data)) throw new InvalidDataException("缺少 rewards " + obj["identifier"]);
        foreach (string name in ReadList(data["unlock_plants"], "rewards.unlock_plants"))
            if (!list.Contains(name)) list.Add(name);
    }

    /// <summary>
    /// 读取起始植物与附加奖励，未声明初始列表时保留模组默认可用规则
    /// </summary>
    /// <param name="manifest">当前模组清单</param>
    /// <param name="bp">当前模组行为包目录</param>
    internal void AddPack(JObject manifest, string bp)
    {
        if (manifest["starting_plants"] != null)
            initial.AddRange(ReadList(manifest["starting_plants"], "starting_plants"));
        else if (manifest["cards"] != null)
            defaults.AddRange(ReadList(manifest["cards"], "cards"));
        string file = Path.Combine(bp,"level_rewards.json");
        if (!File.Exists(file)) return;
        var data = JToken.Parse(File.ReadAllText(file));
        if (data is JArray list) foreach (var entry in list) AddRewards(entry);
        else AddRewards(data);
    }

    /// <summary>
    /// 按从一开始的关卡序号查找合并后的奖励列表
    /// </summary>
    /// <param name="day">从一开始的关卡序号</param>
    /// <returns>该关合并去重后的奖励植物标识符列表</returns>
    internal List<string> Rewards(int day) => rewards[(string)Days[day-1]["identifier"]];

    // 预检 ZIP 时只计算结果，正式载入后才允许写存档，卸载的模组也保留已获得的标识符
    /// <summary>
    /// 校验已注册卡片，读取独立植物存档并按旧通关进度补发奖励
    /// </summary>
    /// <param name="registered">本次加载成功的植物卡标识符集合</param>
    internal void Load(IEnumerable<string> registered)
    {
        var all = new HashSet<string>(registered);
        var ordered = Enumerable.Range(1, Days.Count).SelectMany(i => Rewards(i)).Distinct().ToArray();
        foreach (string name in initial.Concat(ordered))
            if (!all.Contains(name)) throw new InvalidDataException("解锁配置引用未注册的植物卡 " + name);
        Cards = initial.Concat(ordered).Concat(registered).Distinct().ToArray();
        Wins = int.TryParse(GardenStore.Read(WinsKey, "0"),out int wins) ? Math.Max(0,wins) : 0;
        try
        {
            var records = JArray.Parse(GardenStore.Read(PlantsKey,"[]"));
            saved.UnionWith(records.Where(x => x.Type == JTokenType.String).Values<string>());
        }
        catch (JsonException)
        {
            Debug.LogWarning("植物存档不可读，将按已通过的关卡恢复");
            dirty = true;
        }
        available.UnionWith(saved.Where(all.Contains));
        // 未声明起始卡的模组，非奖励卡默认可用，显式声明 [] 可保留纯脚本解锁的卡片
        available.UnionWith(defaults.Except(ordered));
        foreach (var name in initial) Grant(name);
        for (int i=1; i<=Math.Min(Wins, Days.Count); i++)
            foreach (var name in Rewards(i)) Grant(name);
        if (available.Count == 0) throw new InvalidDataException("至少需要一张初始植物卡");
    }

    /// <summary>
    /// 判断当前加载的植物卡是否可供玩家选择
    /// </summary>
    /// <param name="name">植物标识符</param>
    /// <returns>当前是否允许选用该植物</returns>
    internal bool IsUnlocked(string name) => available.Contains(name);

    /// <summary>
    /// 将卡片加入持久记录和可用集合，返回本次是否新增可选卡
    /// </summary>
    /// <param name="name">待发放的植物标识符</param>
    /// <returns>本次是否新增了可选植物</returns>
    bool Grant(string name)
    {
        if (saved.Add(name)) dirty = true;
        return available.Add(name);
    }

    /// <summary>
    /// 主动解锁已登记的植物并立即保存，重复发放返回失败
    /// </summary>
    /// <param name="name">要解锁的植物标识符</param>
    /// <returns>是否成功解锁新植物，未注册或已解锁时返回假</returns>
    internal bool Unlock(string name)
    {
        if (!Cards.Contains(name) || IsUnlocked(name)) return false;
        Grant(name);
        Save();
        return true;
    }

    /// <summary>
    /// 结算本关奖励与最高通关进度，调试场景不推进存档
    /// </summary>
    /// <param name="day">本次通关的白天关卡序号，零表示调试关</param>
    internal void Win(int day)
    {
        UnlockMessage = null;
        if (day < 1 || day > Days.Count) return;
        var added = new List<string>();
        foreach (string name in Rewards(day))
            if (Grant(name)) added.Add(name);
        if (added.Count > 0)
        {
            string first = GardenEntities.DisplayName(added[0]);
            UnlockMessage = added.Count == 1 ? "解锁了 " + first : $"解锁了 {first} 等 {added.Count} 株植物";
        }
        if (day > Wins)
        {
            Wins = day;
            dirty = true;
        }
        Save();
    }

    /// <summary>
    /// 仅在进度发生变化时写入本机存档
    /// </summary>
    internal void Save()
    {
        if (!dirty) return;
        GardenStore.SaveProgress(Wins, new JArray(saved.OrderBy(x => x, StringComparer.Ordinal)).ToString(Formatting.None));
        dirty = false;
    }
}
