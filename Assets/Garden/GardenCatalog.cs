using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// 先登记全部类型，再解析跨包的弹体引用，只有加载期间和显式查询会传输 JSON
internal static partial class GardenEntities
{
    /// <summary>定义配置查询回调，返回由宿主分配的 UTF-8 字符串地址</summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate IntPtr CatalogCall(int operation, IntPtr data);
    internal static readonly CatalogCall CatalogCallback = AccessCatalog;
    static readonly Dictionary<string, Definition> byName = new Dictionary<string, Definition>();
    static readonly Dictionary<string, JArray> behaviors = new Dictionary<string, JArray>();
    const string PythonPrefix = "python:";

    /// <summary>执行配置查询并编码结果，操作码为零时释放上次返回的内存</summary>
    [AOT.MonoPInvokeCallback(typeof(CatalogCall))]
    static IntPtr AccessCatalog(int operation, IntPtr data)
    {
        if (operation == 0)
        {
            Marshal.FreeHGlobal(data);
            return IntPtr.Zero;
        }
        string response;
        try
        {
            string input = Marshal.PtrToStringUTF8(data);
            JToken output = QueryCatalog(operation, input);
            response = output.ToString(Formatting.None);
        }
        catch (Exception e)
        {
            response = "!" + e.Message;
        }
        byte[] bytes = Encoding.UTF8.GetBytes(response + "\0");
        IntPtr memory = Marshal.AllocHGlobal(bytes.Length);
        Marshal.Copy(bytes, 0, memory, bytes.Length);
        return memory;
    }

    /// <summary>读取实体 JSON，拒绝重复属性和对象后的多余内容</summary>
    static JObject ReadEntity(string file)
    {
        using (var reader = new JsonTextReader(File.OpenText(file)) { DateParseHandling = DateParseHandling.None })
        {
            var obj = JObject.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
            if (reader.Read() || !(obj["garden:entity"] is JObject entity))
                throw new InvalidDataException("缺少 garden:entity 或存在额外内容");
            return entity;
        }
    }

    /// <summary>先分配所有实体类型编号，再解析跨文件引用和行为列表</summary>
    static JArray LoadEntityDefinitions(JArray directories)
    {
        var definitions = new JArray();
        for (int pack = 0; pack < directories.Count; pack++)
        {
            string directory = (string)directories[pack];
            if (!Directory.Exists(directory)) continue;
            foreach (var file in Directory.GetFiles(directory, "*.json").OrderBy(p => p, StringComparer.Ordinal))
            {
                try
                {
                    var entity = ReadEntity(file);
                    var desc = (JObject)entity["description"];
                    string name = Field(desc, "identifier");
                    string kind = Field(desc, "kind");
                    if (byName.ContainsKey(name)) throw new InvalidDataException("重复实体 " + name);
                    if (kind != "plant" && kind != "enemy" && kind != "projectile")
                        throw new InvalidDataException("未知实体类型 " + kind);
                    var type = new Definition { Id = types.Count + 1, Kind = kind == "plant" ? Kind.Plant :
                                               kind == "enemy" ? Kind.Enemy : Kind.Projectile };
                    types.Add(type.Id, type);
                    byName.Add(name, type);
                    definitions.Add(new JObject { ["identifier"] = name, ["typeId"] = type.Id,
                                                  ["pack"] = pack, ["definition"] = entity });
                }
                catch (Exception ex) { throw new InvalidDataException(file + " / " + ex.Message, ex); }
            }
        }
        foreach (var item in definitions)
        {
            string name = (string)item["identifier"];
            var type = byName[name];
            var components = item["definition"]["components"] as JObject;
            if (components == null) throw new InvalidDataException(name + " 缺少 components");
            var goals = new List<JObject>();
            foreach (var entry in components.Properties())
            {
                try
                {
                    if (!(entry.Value is JObject config)) throw new InvalidDataException("组件必须是对象");
                    if (entry.Name.StartsWith(PythonPrefix, StringComparison.Ordinal))
                        goals.Add(ReadGoal(entry.Name, config));
                    else
                        Configure(type, entry.Name, config);
                }
                catch (Exception ex) { throw new InvalidDataException(name + " / " + entry.Name + " / " + ex.Message, ex); }
            }
            if (type.Kind != Kind.Projectile && type.Health <= 0) throw new InvalidDataException(name + " 缺少 ha:health");
            if (type.Kind == Kind.Plant && components["ha:plant"] == null) throw new InvalidDataException(name + " 缺少 ha:plant");
            if (type.Kind == Kind.Projectile && type.Speed <= 0) throw new InvalidDataException(name + " 缺少 ha:projectile");
            if (components["ha:attack"] is JObject attack) type.Damage = Number(attack,"damage");
            behaviors.Add(name, new JArray(goals.OrderBy(g => (int)g["priority"])));
        }
        return definitions;
    }

    /// <summary>返回指定类型按优先级排序的 Python 行为，未配置时返回空数组</summary>
    static JArray GetPythonBehaviors(string identifier)
    {
        return behaviors.TryGetValue(identifier, out var list) ? list : new JArray();
    }

    /// <summary>读取必填的非空字符串，类型或内容不合法时指出字段名</summary>
    static string Field(JObject obj, string key)
    {
        if (obj?[key]?.Type != JTokenType.String || string.IsNullOrWhiteSpace((string)obj[key]))
            throw new InvalidDataException("需要非空字符串 " + key);
        return (string)obj[key];
    }

    /// <summary>校验 Python 行为类路径、优先级、控制标记和参数字典</summary>
    static JObject ReadGoal(string key, JObject config)
    {
        string name = key.Substring(PythonPrefix.Length);
        if (name.Length == 0 || char.IsDigit(name[0]) || name.Any(c => c != '_' && !char.IsLetterOrDigit(c)))
            throw new InvalidDataException("行为名应为 python:名称");
        foreach (var prop in config.Properties())
            if (prop.Name != "priority" && prop.Name != "module_path" && prop.Name != "class_name" &&
                prop.Name != "arg_dict" && prop.Name != "control_flags")
                throw new InvalidDataException(prop.Name + " 必须放入 arg_dict");
        if (config["priority"]?.Type != JTokenType.Integer) throw new InvalidDataException("priority 需要整数");
        if (!((config["arg_dict"] ?? new JObject()) is JObject args)) throw new InvalidDataException("arg_dict 需要字典");
        if (!((config["control_flags"] ?? new JArray()) is JArray flags) ||
            flags.Any(t => t.Type != JTokenType.String || ((string)t != "move" && (string)t != "look" && (string)t != "jump")))
            throw new InvalidDataException("control_flags 仅支持 move、look、jump");
        return new JObject { ["name"] = key, ["priority"] = (int)config["priority"],
            ["module_path"] = Field(config, "module_path"), ["class_name"] = Field(config, "class_name"),
            ["control_flags"] = flags, ["arg_dict"] = args };
    }

    /// <summary>读取有限的非负数，启用正数约束时不允许零</summary>
    static double Number(JObject obj, string key, bool positive = false)
    {
        var token = obj[key];
        if (token == null || (token.Type != JTokenType.Float && token.Type != JTokenType.Integer))
            throw new InvalidDataException(key + " 需要数值");
        double value = (double)token;
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0 || (positive && value == 0))
            throw new InvalidDataException(key + " 超出范围");
        return value;
    }

    /// <summary>校验抛射物引用并返回已登记的类型编号</summary>
    static int ProjectileId(JObject config)
    {
        string name = Field(config, "projectile");
        if (!byName.TryGetValue(name, out var ammo) || ammo.Kind != Kind.Projectile)
            throw new InvalidDataException("无效抛射物 " + name);
        return ammo.Id;
    }

    /// <summary>根据组件键把经过校验的配置写入宿主实体定义</summary>
    static void Configure(Definition type, string key, JObject cfg)
    {
        switch (key)
        {
            case "ha:health" when type.Kind != Kind.Projectile:
                type.Health = Number(cfg, "value", true);
                break;
            case "ha:plant" when type.Kind == Kind.Plant:
                type.Cost = Number(cfg, "cost");
                if (cfg["cost"].Type != JTokenType.Integer || type.Cost > int.MaxValue)
                    throw new InvalidDataException("cost 需要非负整数");
                type.Cooldown = Number(cfg, "cooldown");
                break;
            case "ha:shooter" when type.Kind == Kind.Plant:
                type.Ammo = ProjectileId(cfg);
                if (cfg["burst"] != null)
                {
                    if (cfg["burst"].Type != JTokenType.Integer || (int)cfg["burst"] < 1 || (int)cfg["burst"] > 8)
                        throw new InvalidDataException("burst 必须为 1 至 8 的整数");
                    type.Burst = (int)cfg["burst"];
                }
                type.Interval = Number(cfg, "interval", true);
                string dir = cfg["direction"] == null ? "right" : Field(cfg, "direction");
                if (dir != "left" && dir != "right") throw new InvalidDataException("direction 仅支持 left、right");
                type.Facing = dir == "right" ? 1 : -1;
                break;
            case "ha:ignite" when type.Kind == Kind.Plant:
                type.Ignite = ProjectileId(cfg);
                break;
            case "ha:attack":
                type.Damage = Number(cfg,"damage");
                break;
            case "ha:walker" when type.Kind == Kind.Enemy:
                type.Walker = true;
                type.Vault = (bool?)cfg["vault"] ?? false;
                type.Speed = Number(cfg, "speed");
                type.Damage = Number(cfg, "dps");
                break;
            case "ha:projectile" when type.Kind == Kind.Projectile:
                type.Speed = Number(cfg, "speed", true);
                type.Damage = Number(cfg, "damage");
                type.Slow = cfg["slow"] == null ? 0 : Number(cfg, "slow");
                break;
            case "ha:blast" when type.Kind == Kind.Plant:
                type.Fuse = Number(cfg, "delay");
                type.Radius = Number(cfg, "radius", true);
                type.BlastDamage = Number(cfg, "damage", true);
                type.BlastRows = (int?)cfg["rows"] ?? 0;
                type.Trigger = (bool?)cfg["trigger"] ?? false;
                break;
            case "ha:chomp" when type.Kind == Kind.Plant:
                type.Chomp = Number(cfg, "range", true);
                type.Digest = Number(cfg, "digest", true);
                break;
            case "ha:slam" when type.Kind == Kind.Plant:
                type.Range = Number(cfg, "range", true);
                type.SlamDamage = Number(cfg, "damage");
                break;
            default: throw new InvalidDataException("未知组件或不适用的实体类型 " + type.Kind);
        }
    }
}
