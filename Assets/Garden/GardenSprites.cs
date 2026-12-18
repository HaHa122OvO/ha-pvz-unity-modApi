using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

// 在载入包时解析引用和每帧路径，每个实体实例独立保存状态和时间
internal static partial class GardenEntities
{
    sealed class SpriteState
    {
        public string[] Frames;
        public double Fps;
        public bool Loop;
        public readonly List<Transition> Rules = new List<Transition>();
        public double Duration => Frames.Length / Fps;
    }

    sealed class Transition
    {
        public SpriteState Target;
        public Func<Unit,bool> Test;
    }

    sealed class SpriteGraph
    {
        public SpriteState Initial;
        public readonly Dictionary<string,SpriteState> States = new Dictionary<string,SpriteState>();
    }

    /// <summary>将相对路径解析到资源包内，阻止资源引用越过包目录</summary>
    static string ResourcePath(string root, string relative)
    {
        if (Path.IsPathRooted(relative)) throw new InvalidDataException("贴图必须相对资源包");
        string full = Path.GetFullPath(Path.Combine(root, relative));
        if (!full.StartsWith(Path.GetFullPath(root) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            || !File.Exists(full.Split('#')[0])) throw new InvalidDataException("贴图路径无效 " + relative);
        return full;
    }

    /// <summary>校验只允许一个资源名称的配置项并取出名称</summary>
    static string SingleName(JToken value, string field)
    {
        if (!(value is JArray list) || list.Count != 1 || list[0].Type != JTokenType.String)
            throw new InvalidDataException(field + " 需要一个名称");
        return (string)list[0];
    }

    /// <summary>将动画切换条件解析为对实体渲染变量的判断</summary>
    static Func<Unit,bool> Condition(string expression)
    {
        string text = expression.Trim();
        switch (text)
        {
            case "query.is_attacking": return u => u.Attack > 0;
            case "!query.is_attacking": return u => u.Attack <= 0;
            case "query.all_animations_finished": return u => u.Elapsed + 1e-8 >= u.Sprite.Duration;
        }
        if (text.StartsWith("query.mod.",StringComparison.Ordinal) || text.StartsWith("!query.mod.",StringComparison.Ordinal))
        {
            bool invert = text[0] == '!';
            string variable = invert ? text.Substring(1) : text;
            if (variable.Length <= 10 || variable.Any(c => !char.IsLetterOrDigit(c) && c != '.' && c != '_'))
                throw new InvalidDataException("变量条件需要 query.mod.名称");
            return u => variables.TryGetValue(variable,out int index) && (ReadVariable(u,index) != 0) != invert;
        }
        const string health = "query.health_ratio";
        if (text.StartsWith(health, StringComparison.Ordinal))
        {
            string test = text.Substring(health.Length).Trim();
            foreach (string op in new [] { "<=", ">=", "<", ">" })
            {
                if (!test.StartsWith(op, StringComparison.Ordinal)) continue;
                if (!double.TryParse(test.Substring(op.Length).Trim(), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double limit) || !(limit >= 0 && limit <= 1)) break;
                switch (op)
                {
                    case "<": return u => u.Health < limit * u.MaxHealth;
                    case ">": return u => u.Health > limit * u.MaxHealth;
                    case "<=": return u => u.Health <= limit * u.MaxHealth;
                    case ">=": return u => u.Health >= limit * u.MaxHealth;
                }
            }
        }
        throw new InvalidDataException("不支持的动画条件 " + text);
    }

    // 同一个资源包内可复用控制器，也可将这三个顶层字段直接写在客户端实体文件中
    sealed class SpriteLibrary
    {
        readonly string folder;
        readonly Dictionary<string,JObject> clips = new Dictionary<string,JObject>();
        readonly Dictionary<string,JObject> controllers = new Dictionary<string,JObject>();
        readonly Dictionary<string,JObject> renders = new Dictionary<string,JObject>();
        readonly Dictionary<string,JObject> sources = new Dictionary<string,JObject>();

        /// <summary>扫描资源包内的客户端实体、动画与控制器定义</summary>
        public SpriteLibrary(string rp)
        {
            folder = rp;
            foreach (string directory in new[]{"animations","animation_controllers","render_controllers","entity"})
            {
                string path = Path.Combine(rp,directory);
                if (!Directory.Exists(path)) continue;
                foreach (string file in Directory.EnumerateFiles(path,"*.json",SearchOption.AllDirectories)
                             .OrderBy(p=>p,StringComparer.Ordinal))
                {
                    var json = JObject.Parse(File.ReadAllText(file));
                    Read(json,"animations",clips);
                    Read(json,"animation_controllers",controllers);
                    Read(json,"render_controllers",renders);
                    if (directory == "entity")
                    {
                        var view = json["garden:client_entity"]?["description"] as JObject;
                        sources.Add(Field(view,"identifier"),view);
                    }
                }
            }
        }

        /// <summary>从资源文件的指定字段读取具名控制器或动画</summary>
        static void Read(JObject json, string key, Dictionary<string,JObject> table)
        {
            if (json[key] == null) return;
            if (!(json[key] is JObject entries)) throw new InvalidDataException(key + " 必须是对象");
            foreach (var p in entries.Properties())
            {
                if (!(p.Value is JObject data) || table.ContainsKey(p.Name))
                    throw new InvalidDataException("重复或无效的资源 " + p.Name);
                table.Add(p.Name,data);
            }
        }

        /// <summary>解析客户端贴图路径并为具有动画配置的实体登记状态图</summary>
        public void Register(Dictionary<string,SpriteGraph> graphs)
        {
            foreach (var pair in sources)
            {
                var view = pair.Value;
                if (!(view["textures"] is JObject textures)) throw new InvalidDataException("缺少 textures " + pair.Key);
                foreach (var prop in textures.Properties().ToList())
                    prop.Value = ResourcePath(folder, Field(textures,prop.Name));
                if (textures["default"] == null) throw new InvalidDataException("缺少默认贴图 " + pair.Key);
                clientDefinitions[pair.Key] = view;
                graphs.Remove(pair.Key);
                if (view["scripts"]?["animate"] == null && view["render_controllers"] == null)
                {
                    if (view["animations"] is JObject aliases && aliases.Count > 0)
                        throw new InvalidDataException(pair.Key + " 缺少 scripts.animate 和 render_controllers");
                    continue;
                }
                try { graphs[pair.Key] = Compile(view,textures); }
                catch (Exception ex) { throw new InvalidDataException(pair.Key + " / " + ex.Message,ex); }
            }
        }

        /// <summary>解析动画和控制器引用，建立初始状态、逐帧贴图与切换条件</summary>
        SpriteGraph Compile(JObject view, JObject textures)
        {
            var aliases = (JObject)view["animations"];
            string active = SingleName(view["scripts"]?["animate"],"scripts.animate");
            string render = SingleName(view["render_controllers"],"render_controllers");
            var selection = (JObject)renders[render]["textures"];
            var graph = new SpriteGraph();
            string initial = active;
            JObject states;
            if (controllers.TryGetValue(Field(aliases,active),out var controller))
            {
                initial = Field(controller,"initial_state");
                states = (JObject)controller["states"];
            }
            else
            {
                states = new JObject { [active] = new JObject { ["animations"] = new JArray(active) } };
            }
            foreach (var entry in states.Properties())
            {
                string alias = SingleName(entry.Value["animations"],entry.Name);
                var clip = clips[Field(aliases,alias)];
                if (clip["frame_count"]?.Type != JTokenType.Integer)
                    throw new InvalidDataException(alias + " 的 frame_count 必须为整数");
                int count = (int)clip["frame_count"];
                double fps = Number(clip,"fps",true);
                if (count < 1 || count > 1024 || fps > 240)
                    throw new InvalidDataException(alias + " 的帧数或帧率超出范围");
                string pattern = Field(selection,alias);
                var state = new SpriteState { Frames = new string[count], Fps = fps, Loop = (bool?)clip["loop"] ?? false };
                for (int i=0; i<count; i++)
                {
                    string path = pattern.Replace("{frame}",i.ToString(CultureInfo.InvariantCulture));
                    state.Frames[i] = path.StartsWith("Texture.",StringComparison.Ordinal)
                        ? Field(textures,path.Substring(8)) : ResourcePath(folder,path);
                }
                graph.States.Add(entry.Name,state);
            }
            graph.Initial = graph.States[initial];
            foreach (var entry in states.Properties())
            {
                if (entry.Value["transitions"] == null) continue;
                foreach (JObject rule in (JArray)entry.Value["transitions"])
                {
                    var edge = rule.Properties().Single();
                    graph.States[entry.Name].Rules.Add(new Transition {
                        Target = graph.States[edge.Name], Test = Condition(Field(rule,edge.Name))
                    });
                }
            }
            return graph;
        }
    }

    /// <summary>按经过的游戏时间更新当前状态并执行首个满足条件的切换</summary>
    static void AdvanceSprite(Unit unit, double dt)
    {
        if (unit.Sprite == null) return;
        unit.Elapsed += dt;
        foreach (var rule in unit.Sprite.Rules)
        {
            if (!rule.Test(unit)) continue;
            unit.Sprite = rule.Target;
            unit.Elapsed = 0;
            break;
        }
    }

    static readonly Dictionary<string,int> variables = new Dictionary<string,int>(StringComparer.Ordinal);
    static readonly List<float> defaults = new List<float>();

    /// <summary>登记自定义渲染变量，返回可在原生查询中复用的槽位</summary>
    internal static int RegisterVariable(string name, float value)
    {
        if (string.IsNullOrEmpty(name) || !name.StartsWith("query.mod.",StringComparison.Ordinal) ||
            name.Length <= 10 || name.Any(c => !char.IsLetterOrDigit(c) && c != '.' && c != '_') ||
            float.IsInfinity(value) || float.IsNaN(value)) return 0;
        if (variables.TryGetValue(name,out int index)) return index;
        defaults.Add(value);
        variables.Add(name,defaults.Count);
        return defaults.Count;
    }

    /// <summary>读取实例上的渲染变量，未赋值时使用登记的默认值</summary>
    static float ReadVariable(Unit u, int index)
        => u?.Variables != null && u.Variables.TryGetValue(index,out float value) ? value : defaults[index-1];

    /// <summary>按播放时间选取当前贴图帧，静态实体使用默认贴图</summary>
    internal static string SpritePath(int id, double previewTime)
    {
        if (!units.TryGetValue(id,out var u) && !clientActors.TryGetValue(id,out u)) return null;
        var state = u.Sprite;
        if (state == null) return Texture(Name(u));
        double seconds = u.Elapsed;
        if (state.Loop && state == u.Type.Sprites.Initial)
            seconds += (u.Frozen ? 0 : previewTime) + u.Id * 4.0 / state.Fps;
        double frame = Math.Floor(seconds * state.Fps + 1e-8);
        int count = state.Frames.Length;
        return state.Frames[state.Loop ? (int)(frame % count) : (int)Math.Min(frame,count-1)];
    }
}
