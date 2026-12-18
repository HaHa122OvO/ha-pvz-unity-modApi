using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// 入口发现、资源索引和基础组件都由宿主在 CPython 启动前加载
internal static partial class GardenEntities
{
    static string coreFolder;

    /// <summary>
    /// 已加载关卡的通关与植物解锁进度
    /// </summary>
    internal static GardenProgress Progress { get; private set; }
    static readonly Dictionary<string, string> translations = new Dictionary<string, string>(StringComparer.Ordinal);

    // 只切分第一个等号，保留译文中的空格、等号和单个 #
    /// <summary>
    /// 按语言文件规则读取中文键值，后加载的模组可覆盖已登记译文
    /// </summary>
    /// <param name="rp">资源包根目录</param>
    static void LoadTexts(string rp)
    {
        string file = Path.Combine(rp, "texts", "zh_CN.lang");
        if (!File.Exists(file)) return;
        foreach (string raw in File.ReadLines(file))
        {
            string line = raw;
            int comment = line.IndexOf("##", StringComparison.Ordinal);
            if (comment >= 0) line = line.Substring(0,comment);
            int tab = line.IndexOf("\t#",StringComparison.Ordinal);
            if (tab >= 0) line = line.Substring(0,tab);
            int split = line.IndexOf('=');
            if (split < 1 || line.TrimStart().StartsWith("#", StringComparison.Ordinal)) continue;
            string key = line.Substring(0,split).Trim();
            string value = line.Substring(split+1).TrimEnd('\t').Replace("\\n","\n");
            if (key.Length > 0 && !string.IsNullOrWhiteSpace(value)) translations[key] = value;
        }
    }

    /// <summary>
    /// 按语言键查询当前译文，找不到时返回调用方提供的后备文本
    /// </summary>
    /// <param name="key">语言文件中的翻译键</param>
    /// <param name="fallback">缺少译文时使用的文本</param>
    /// <returns>当前译文或后备文本</returns>
    internal static string Translate(string key, string fallback)
        => translations.TryGetValue(key, out var text) ? text : fallback;

    /// <summary>
    /// 读取实体中文名称，缺失时使用完整标识符
    /// </summary>
    /// <param name="id">实体类型标识符</param>
    /// <returns>本地化名称，缺少译文时返回标识符</returns>
    internal static string DisplayName(string id) => Translate("entity." + id + ".name", id);

    /// <summary>
    /// 判断该植物是否需要在卡面上额外绘制名称
    /// </summary>
    /// <param name="id">植物标识符</param>
    /// <returns>卡面是否需要补绘名称</returns>
    internal static bool CardLabel(string id) => clientDefinitions[id]["card_label"]?.Type == JTokenType.Boolean
        && (bool)clientDefinitions[id]["card_label"];

    /// <summary>
    /// 读取图鉴简介，缺失时返回空字符串
    /// </summary>
    /// <param name="id">实体类型标识符</param>
    /// <returns>本地化简介，缺少译文时返回空字符串</returns>
    internal static string Description(string id) => Translate("entity." + id + ".description", "");
    static readonly JArray mods = new JArray();
    static readonly JArray cards = new JArray();
    static readonly JArray bindings = new JArray();
    static readonly Dictionary<string, JObject> definitionsByName = new Dictionary<string, JObject>();
    static readonly Dictionary<string, JObject> clientDefinitions = new Dictionary<string, JObject>();
    static readonly Dictionary<int, string> identifiers = new Dictionary<int, string>();

    /// <summary>
    /// 加载内置包和已安装模组，附加包出错时恢复内置配置
    /// </summary>
    /// <param name="packs">内置模组所在目录</param>
    /// <param name="extras">用户安装的模组所在目录</param>
    internal static void Prepare(string packs, string extras)
    {
        coreFolder = Path.GetFullPath(Path.Combine(packs, "core"));
        var folders = new List<string> { coreFolder };
        try
        {
            folders.AddRange(Directory.GetDirectories(extras)
                .Where(dir => File.Exists(Path.Combine(dir, "manifest.json")))
                .OrderBy(dir => dir, StringComparer.Ordinal));
            LoadPacks(folders);
        }
        catch (Exception error) when (folders.Count > 1)
        {
            UnityEngine.Debug.LogWarning("Mod load failed, returning to core pack: " + error.Message);
            LoadPacks(new [] { coreFolder });
        }
        Progress.Save();
    }

    /// <summary>
    /// 清除上次加载的资源、实体、脚本入口和本地化索引
    /// </summary>
    static void ClearPacks()
    {
        Progress = null;
        translations.Clear();
        variables.Clear();
        defaults.Clear();
        GardenSqlite.CloseAll();
        effects.Clear();
        mods.Clear();
        cards.Clear();
        bindings.Clear();
        clientDefinitions.Clear();
        definitionsByName.Clear();
        identifiers.Clear();
    }

    /// <summary>
    /// 按顺序解析模组清单、显示资源和实体，交叉校验后初始化进度
    /// </summary>
    /// <param name="folders">按加载顺序排列的模组根目录</param>
    static void LoadPacks(IList<string> folders)
    {
        Clear();
        var progress = new GardenProgress(folders[0]);
        var namespaces = new HashSet<string>();
        var directories = new JArray();
        var graphs = new Dictionary<string,SpriteGraph>();
        foreach (string folder in folders)
        {
            var manifest = JObject.Parse(File.ReadAllText(Path.Combine(folder, "manifest.json")));
            string ns = Field(manifest, "namespace");
            if (manifest["format_version"]?.Type != JTokenType.Integer || (int)manifest["format_version"] != 1 ||
                char.IsDigit(ns[0]) || ns.Any(c => c != '_' && !char.IsLetterOrDigit(c)) || !namespaces.Add(ns))
                throw new InvalidDataException("无效或重复的模组清单 " + folder);
            string bp = Path.Combine(folder, "behavior_pack");
            string rp = Path.Combine(folder, "resource_pack");
            progress.AddPack(manifest, bp);
            LoadTexts(rp);
            LoadEffects(bp);
            var entries = new JArray();
            if (Directory.Exists(bp))
            {
                foreach (string file in Directory.GetFiles(bp, "modMain.py", SearchOption.AllDirectories)
                             .OrderBy(path => path, StringComparer.Ordinal))
                {
                    string relative = file.Substring(bp.Length + 1);
                    string path = relative.Substring(0, relative.Length - 3);
                    if (path.Contains(".")) throw new InvalidDataException("入口目录不能包含点 " + file);
                    entries.Add(path.Replace(Path.DirectorySeparatorChar, '.').Replace('/', '.'));
                }
            }
            mods.Add(new JObject { ["namespace"] = ns, ["folder"] = folder, ["behaviorPack"] = bp,
                                   ["resourcePack"] = rp, ["entries"] = entries });
            directories.Add(Path.Combine(bp, "entities"));
            if (manifest["cards"] != null)
            {
                if (!(manifest["cards"] is JArray list)) throw new InvalidDataException("cards 必须是数组 " + ns);
                foreach (var card in list) cards.Add(card);
            }
            new SpriteLibrary(rp).Register(graphs);
        }
        foreach (var pair in clientDefinitions)
        {
            pair.Value["display_name"] = DisplayName(pair.Key);
            pair.Value["description"] = Description(pair.Key);
        }
        foreach (var item in LoadEntityDefinitions(directories))
        {
            string name = (string)item["identifier"];
            if (!clientDefinitions.ContainsKey(name)) throw new InvalidDataException("缺少客户端实体 " + name);
            if (graphs.TryGetValue(name,out var graph)) byName[name].Sprites = graph;
            definitionsByName.Add(name, (JObject)item["definition"]);
            identifiers.Add((int)item["typeId"], name);
            if (behaviors[name].Count > 0)
                bindings.Add(new JObject { ["identifier"] = name, ["folder"] = folders[(int)item["pack"]],
                                           ["behaviors"] = behaviors[name] });
        }
        foreach (var card in cards)
        {
            string name = (string)card;
            if (!byName.TryGetValue(name, out var type) || type.Kind != Kind.Plant ||
                clientDefinitions[name]["textures"]["card"] == null)
                throw new InvalidDataException("卡片定义不完整 " + name);
        }
        progress.Load(AllCards);
        Progress = progress;
        ResetBoard();
    }

    /// <summary>
    /// 读取本局卡组或调试关的完整植物目录
    /// </summary>
    /// <returns>按卡槽排列的植物标识符列表</returns>
    static JArray GetCardList() => GardenRun.Day > 0 ? new JArray(deck) : cards;
}
