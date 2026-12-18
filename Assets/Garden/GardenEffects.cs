using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    sealed class EffectType
    {
        internal string Name;
        internal uint Color;
        internal int Particles;
        internal double Speed, Damage;
    }

    sealed class Effect
    {
        internal EffectType Type;
        internal int Level;
        internal double Left;
        internal bool Show;
    }

    static readonly Dictionary<string,EffectType> effects=new Dictionary<string,EffectType>();

    /// <summary>
    /// 读取限定范围内的整数，不接受布尔值或浮点数
    /// </summary>
    /// <param name="token">待校验的整数配置</param>
    /// <param name="max">允许的最大值，包含该值</param>
    /// <returns>通过范围检查的整数</returns>
    static int EffectInt(JToken token,int max=255)
    {
        if (token?.Type!=JTokenType.Integer || (double)token<0 || (double)token>max)
            throw new InvalidDataException("需要 0 到 "+max+" 的整数");
        return (int)token;
    }

    /// <summary>
    /// 先加载所有模组的效果定义，再解析抛射物引用
    /// </summary>
    /// <param name="bp">行为包根目录</param>
    static void LoadEffects(string bp)
    {
        string dir=Path.Combine(bp,"effects");
        if (!Directory.Exists(dir)) return;
        foreach (string file in Directory.GetFiles(dir,"*.json",SearchOption.AllDirectories).OrderBy(x=>x,StringComparer.Ordinal))
        {
            var doc=(JObject)GardenModApi.Parse(File.ReadAllText(file));
            if ((string)doc["format_version"]!="1.0.0" || !(doc["garden:effect"] is JObject cfg))
                throw new InvalidDataException("无效状态效果 "+file);
            string name=Field(cfg,"identifier");
            if (effects.ContainsKey(name)) throw new InvalidDataException("重复的状态效果 "+name);
            var rgb=cfg["color"] ?? new JArray(255,255,255);
            if (!(rgb is JArray colors) || colors.Count!=3) throw new InvalidDataException("color 需要三项 RGB "+file);
            uint color=0;
            foreach (var v in colors) color=(color<<8)|(uint)EffectInt(v);
            var type=new EffectType { Name=name, Color=(color<<8)|255,
                Particles=EffectInt(cfg["particles"] ?? new JValue(0),32),
                Speed=cfg["speed_multiplier"]==null ? 1 : Number(cfg,"speed_multiplier"),
                Damage=cfg["instant_damage"]==null ? 0 : Number(cfg,"instant_damage") };
            if (type.Speed>16 || type.Damage>int.MaxValue) throw new InvalidDataException("状态效果数值超出范围 "+name);
            effects.Add(name,type);
        }
    }

    /// <summary>
    /// 抛射物的效果名、额外等级和秒数必须成组出现
    /// </summary>
    /// <param name="type">待配置的抛射物定义</param>
    /// <param name="cfg">抛射物组件中的命中效果配置</param>
    static void ProjectileEffect(Definition type,JObject cfg)
    {
        type.OnHit=null;
        if (cfg["effect"]==null && cfg["effect_amplifier"]==null && cfg["effect_duration"]==null) return;
        string name=Field(cfg,"effect");
        if (!effects.TryGetValue(name,out type.OnHit)) throw new InvalidDataException("未定义效果 "+name);
        type.Amplifier=EffectInt(cfg["effect_amplifier"]);
        type.Duration=Number(cfg,"effect_duration");
        if (type.Duration>int.MaxValue) throw new InvalidDataException("效果时长超出范围");
    }

    /// <summary>
    /// 按事件规范返回整数秒，剩余不足一秒时向上取整
    /// </summary>
    /// <param name="u">持有效果的实体</param>
    /// <param name="e">当前效果实例</param>
    /// <returns>包含实体编号、效果名称、剩余秒数和等级的事件参数</returns>
    static JObject EffectArgs(Unit u,Effect e) => new JObject {
        ["entityId"]=Id(u.Id), ["effectName"]=e.Type.Name, ["effectDuration"]=(int)Math.Ceiling(e.Left),
        ["effectAmplifier"]=e.Level };

    /// <summary>
    /// 先移除再通知监听器，允许在移除回调内再次添加效果
    /// </summary>
    /// <param name="u">持有效果的实体</param>
    /// <param name="name">要移除的效果标识符</param>
    /// <returns>是否找到并移除了该效果</returns>
    static bool EndEffect(Unit u,string name)
    {
        if (u.Effects==null || !u.Effects.TryGetValue(name,out var effect)) return false;
        u.Effects.Remove(name);
        GardenEvents.Server("RemoveEffectServerEvent",EffectArgs(u,effect));
        return true;
    }

    /// <summary>
    /// 按额外等级和剩余时间判定刷新，瞬时效果走标准伤害事件链
    /// </summary>
    /// <param name="u">目标实体</param>
    /// <param name="type">已注册的效果定义</param>
    /// <param name="seconds">持续秒数，零表示瞬时效果</param>
    /// <param name="level">从零开始的额外等级</param>
    /// <param name="show">是否显示粒子</param>
    /// <returns>是否新增、刷新或执行了效果</returns>
    static bool ApplyEffect(Unit u,EffectType type,double seconds,int level,bool show)
    {
        if ((u.Health<=0 && u.Type.Kind!=Kind.Projectile) || u.Applying) return false;
        var effect=new Effect { Type=type,Left=seconds,Level=level,Show=show };
        var args=EffectArgs(u,effect);
        double damage=seconds==0 ? type.Damage*(level+1) : 0;
        args["damage"]=damage;
        args["cancel"]=false;
        u.Applying=true;
        try
        {
            if (GardenEvents.Server("WillAddEffectServerEvent",args) || !units.ContainsKey(u.Id)) return false;
        }
        finally { u.Applying=false; }
        args.Remove("cancel");
        bool refresh=false;
        if (seconds==0)
        {
            double before=u.Health;
            if (damage>0) args["damage"]=before-ChangeHealth(u,damage,false,-1,"effect",type.Name);
        }
        else
        {
            if (u.Effects==null) u.Effects=new Dictionary<string,Effect>();
            refresh=u.Effects.TryGetValue(type.Name,out var old);
            if (refresh)
            {
                old.Show=show;
                if (level<old.Level || (level==old.Level && seconds<=old.Left)) return false;
            }
            u.Effects[type.Name]=effect;
        }
        GardenEvents.Server(refresh ? "RefreshEffectServerEvent" : "AddEffectServerEvent",args);
        return true;
    }

    /// <summary>
    /// 时长使用战斗逻辑时间，各效果的速度倍率按等级连乘
    /// </summary>
    /// <param name="u">持有效果的实体</param>
    /// <param name="dt">本步经过的游戏秒数</param>
    /// <returns>应用速度倍率后用于更新实体的时间步长，单位为秒</returns>
    static double TickEffects(Unit u,double dt)
    {
        if (u.Effects==null || u.Effects.Count==0) return dt;
        double scale=1;
        foreach (var e in u.Effects.Values.ToArray())
        {
            if (!u.Effects.TryGetValue(e.Type.Name,out var current) || current!=e) continue;
            scale=Math.Min(16,scale*Math.Pow(e.Type.Speed,e.Level+1));
            e.Left-=dt;
            if (e.Left<=1e-9) { e.Left=0; EndEffect(u,e.Type.Name); }
        }
        return dt*scale;
    }

    /// <summary>
    /// 传输活动状态列表，保留浮点时间和独立的粒子开关
    /// </summary>
    /// <param name="u">要查询的实体</param>
    /// <param name="snapshot">是否在快照中附带粒子开关等同步字段</param>
    /// <returns>当前效果列表，没有活动效果时返回空引用</returns>
    static JArray EffectList(Unit u,bool snapshot)
    {
        if (u.Effects==null || u.Effects.Count==0) return null;
        var list=new JArray();
        foreach (var e in u.Effects.Values)
        {
            var row=new JObject { ["effectName"]=e.Type.Name, ["duration"]=(int)Math.Ceiling(e.Left),
                ["duration_f"]=e.Left, ["amplifier"]=e.Level };
            if (snapshot) row["show"]=e.Show;
            list.Add(row);
        }
        return list;
    }

    /// <summary>
    /// 根据收到的快照恢复可查询的状态，同时生成整体彩色滤镜与粒子参数
    /// </summary>
    /// <param name="u">要更新的客户端实体</param>
    /// <param name="item">服务端快照中的实体数据</param>
    static void ReadEffects(Unit u,JObject item)
    {
        u.Effects?.Clear();
        uint r=255,g=255,b=255;
        var particles=new JArray();
        if (item["statuses"] is JArray list)
        {
            if (u.Effects==null) u.Effects=new Dictionary<string,Effect>();
            foreach (var row in list)
            {
                var type=effects[(string)row["effectName"]];
                var e=new Effect { Type=type,Level=(int)row["amplifier"],Left=(double)row["duration_f"],Show=(bool)row["show"] };
                u.Effects[type.Name]=e;
                r=r*(type.Color>>24)/255; g=g*((type.Color>>16)&255)/255; b=b*((type.Color>>8)&255)/255;
                if (e.Show && type.Particles>0) particles.Add(new JArray(type.Color,type.Particles));
            }
        }
        item["tint"]=(r<<24)|(g<<16)|(b<<8)|255;
        item["particles"]=particles;
    }

    /// <summary>
    /// 读请求访问本端实体，写请求只在服务端处理
    /// </summary>
    /// <param name="op">效果组件方法名</param>
    /// <param name="args">按方法签名排列的实体编号和效果参数</param>
    /// <returns>效果列表、状态查询值或操作结果</returns>
    static JToken EffectCall(string op,JArray args)
    {
        if (op=="GetLoadEffects") return new JArray(effects.Keys.OrderBy(x=>x,StringComparer.Ordinal));
        bool found=Lookup(args[0],!GardenTransport.Server,out var u);
        if (op=="GetAllEffects") return found ? EffectList(u,false) : null;
        if (!found || args[1].Type!=JTokenType.String || !effects.TryGetValue((string)args[1],out var type)) return false;
        if (op=="HasEffect") return u.Effects?.ContainsKey(type.Name)==true;
        if (op=="RemoveEffectFromEntity") return EndEffect(u,type.Name);
        if (!Scalar(args[2],out double seconds) || seconds<0 || seconds>int.MaxValue ||
            args[3].Type!=JTokenType.Integer || (double)args[3]<0 || (double)args[3]>255 || args[4].Type!=JTokenType.Boolean) return false;
        return ApplyEffect(u,type,seconds,(int)args[3],(bool)args[4]);
    }
}
