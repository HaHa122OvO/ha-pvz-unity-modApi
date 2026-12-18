using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEngine;

// ha.main 使用逻辑画布坐标，布局、命中测试和界面状态共用同一份控件定义
internal static class GardenScreen
{
    /// <summary>
    /// 定义按画布坐标、尺寸和颜色提交图像或文字的委托
    /// </summary>
    /// <param name="op">绘制操作编号</param>
    /// <param name="text">贴图路径或显示文字</param>
    /// <param name="x">中心横坐标</param>
    /// <param name="y">中心纵坐标</param>
    /// <param name="w">绘制宽度</param>
    /// <param name="h">绘制高度</param>
    /// <param name="parameter">图片旋转角度或文字字号</param>
    /// <param name="color">画布使用的 RGBA 颜色</param>
    internal delegate void Painter(int op, string text, float x, float y, float w, float h, float parameter, uint color);
    static Painter paint;
    static readonly List<Frame> flights = new List<Frame>();
    static string boardHint;
    static DateTime hintUntil;

    /// <summary>
    /// 界面跳转回调，零表示主菜单，正数表示目标关卡
    /// </summary>
    internal static Action<int> Navigate { get; set; }

    /// <summary>
    /// 对局调试入口，仅在暂停页响应
    /// </summary>
    internal static Action OpenConsole { get; set; }

    /// <summary>
    /// 显示棋盘操作提示，并根据操作结果播放反馈音效
    /// </summary>
    /// <param name="message">临时显示的操作提示</param>
    /// <param name="sound">需要播放的反馈音效名称</param>
    internal static void Feedback(string message, string sound)
    {
        if (message != null)
        {
            boardHint = message;
            hintUntil = DateTime.UtcNow.AddSeconds(1.4);
            sound = "unable";
        }
        if (sound != null) paint?.Invoke(2, sound, 0, 0, 0, 0, .35f, 0);
    }

    /// <summary>
    /// 在绘制实体之前显示草坪格子、选中范围和种植预览
    /// </summary>
    /// <param name="f">包含关卡进度和资源数量的战斗帧数据</param>
    static void Field(Frame f)
    {
        for (int row = 0; row < 5; row++)
            if (!GardenEntities.OpenRow(row)) Rect(534, 128 + 99 * row, 720, 99, 0x17283990);
        if (!GardenEntities.HasChoice) return;
        int r = (int)Math.Floor((f.y - 78) / 99), c = (int)Math.Floor((f.x - 174) / 80);
        if (!GardenEntities.OpenRow(r) || c < 0 || c >= 9) return;
        float x = 214 + 80 * c, y = 128 + 99 * r;
        bool free = GardenEntities.Free(r,c);
        Rect(x, y, 80, 98, free != GardenEntities.HasShovel ? 0xffffc452 : 0xeb482e68);
        if (free && !GardenEntities.HasShovel) Image(GardenEntities.Preview, x, y, 83, 83, 0xffffff99);
    }
    static string root;
    static readonly Dictionary<string, string> art = new Dictionary<string, string>();
    static readonly Dictionary<string, Control> nodes = new Dictionary<string, Control>();
    static Control[] controls;

#pragma warning disable CS0649 // 由界面配置填充字段
    [Serializable] sealed class Control
    {
        public string name, type, text, texture, when;
        public float[] offset, size, guest_offset;
        public int font;
        [NonSerialized] public bool Hidden;
        [NonSerialized] public string Override;

        /// <summary>
        /// 控件中心在画布上的横坐标
        /// </summary>
        public float X => GardenTransport.Guest && guest_offset?.Length==2 ? guest_offset[0] : offset[0];

        /// <summary>
        /// 控件中心在画布上的纵坐标
        /// </summary>
        public float Y => GardenTransport.Guest && guest_offset?.Length==2 ? guest_offset[1] : offset[1];

        /// <summary>
        /// 控件在画布上的显示宽度
        /// </summary>
        public float W => size[0];

        /// <summary>
        /// 控件在画布上的显示高度
        /// </summary>
        public float H => size[1];

        /// <summary>
        /// 判断输入点是否落在当前控件的实际显示范围内
        /// </summary>
        /// <param name="f">包含指针画布坐标的当前帧数据</param>
        /// <returns>输入点是否位于控件范围内</returns>
        public bool Contains(Frame f) => Math.Abs(f.x - X) <= W / 2 && Math.Abs(f.y - Y) <= H / 2;
    }
    [Serializable] sealed class SpriteDraw
    {
        public int entityId;
        public float x, y, width, height, angle, previewTime;
        public long color;
    }
    [Serializable] sealed class Variable { public string name; public float value; }
    [Serializable] sealed class Patch { public string name, prop, value; public float[] pair; }
    [Serializable] sealed class Frame
    {
        public string status, level, hint;
        public float x, y, progress;
        public int wave, waves, count, total, speed, sun;
        public double time, elapsed;
    }
#pragma warning restore CS0649

    /// <summary>
    /// 设置界面绘制入口与资源根路径
    /// </summary>
    /// <param name="draw">图形与文本绘制回调</param>
    /// <param name="assets">包含内置模组的资源根目录</param>
    internal static void Init(Painter draw, string assets)
    {
        paint = draw;
        hintUntil = DateTime.MinValue;
        root = Path.Combine(assets, "Packs", "core", "resource_pack");
        art.Clear();
        foreach (string file in Directory.EnumerateFiles(Path.Combine(root, "textures")))
            if (file.EndsWith(".png") || file.EndsWith(".jpg"))
                art[Path.GetFileNameWithoutExtension(file)] = file;
    }

    /// <summary>
    /// 从资源包载入原生界面布局和贴图映射，重建控件索引
    /// </summary>
    static void Load()
    {
        nodes.Clear();
        controls = new GardenLayout(root).Load("ha.main").ConvertAll(item=>item.ToObject<Control>()).ToArray();
        foreach (var n in controls)
        {
            if (n.offset?.Length != 2 || n.size?.Length != 2) throw new InvalidDataException(n.name);
            nodes.Add(n.name, n);
        }
    }

    /// <summary>
    /// 解析脚本界面命令，处理绘制、点击、控件覆盖及渲染变量注册
    /// </summary>
    /// <param name="op">原生界面操作编号</param>
    /// <param name="data">脚本提交的控件名称或界面参数对象</param>
    /// <returns>操作结果、输入动作编号或变量槽位，执行异常时返回负一</returns>
    internal static int Execute(int op, JToken data)
    {
        try
        {
            if (op == 8)
            {
                var sprite = data.ToObject<SpriteDraw>();
                string texture = GardenEntities.SpritePath(sprite.entityId, Math.Max(0,sprite.previewTime));
                if (texture == null) return 0;
                paint(0,texture,sprite.x,sprite.y,sprite.width,sprite.height,sprite.angle,(uint)sprite.color);
                return 1;
            }
            if (op == 9)
            {
                var variable = data.ToObject<Variable>();
                return GardenEntities.RegisterVariable(variable.name,variable.value);
            }
            if (op == 10) { flights.Add(data.ToObject<Frame>()); return 1; }
            if (op == 11) { flights.Clear(); return 1; }
            if (op == 0) { flights.Clear(); Load(); GardenEvents.Open(); return 1; }
            if (op == 7) { flights.Clear(); GardenEvents.Close(); return 1; }
            if (op == 1) return Click(data.ToObject<Frame>());
            if (op == 2) { Draw(data.ToObject<Frame>()); return 1; }
            if (op == 4) return nodes.ContainsKey((string)data) ? 1 : 0;
            if (op == 5 || op == 6)
            {
                var f = data.ToObject<Frame>();
                if (op == 5)
                {
                    Field(f);
                    GardenEntities.PointerX=f.x;
                    GardenEntities.PointerY=f.y;
                    GardenTextBoards.Render(paint,true);
                }
                else
                {
                    Rect(f.x, f.y, 52, 6, 0x27160aff);
                    Rect(f.x - 24 + 24 * f.progress, f.y, 48 * f.progress, 3, 0x9eeb52ff);
                }
                return 1;
            }
            if (op != 3) return 0;
            var change = data.ToObject<Patch>();
            if (!nodes.TryGetValue(change.name, out var n)) return 0;
            switch (change.prop)
            {
                case "visible": n.Hidden = change.value == "0"; break;
                case "text": n.Override = change.value; break;
                case "offset": if (change.pair?.Length != 2) return 0; n.offset = change.pair; break;
                case "size": if (change.pair?.Length != 2) return 0; n.size = change.pair; break;
                case "texture": if (!art.ContainsKey(change.value)) return 0; n.texture = change.value; break;
                default: return 0;
            }
            return 1;
        }
        catch (Exception error) { Debug.LogException(error); return -1; }
    }

    /// <summary>
    /// 判断当前战斗状态是否需要显示模态弹窗
    /// </summary>
    /// <param name="f">当前战斗帧数据</param>
    /// <returns>是否处于暂停、胜利或失败弹窗状态</returns>
    static bool Dialog(Frame f) => f.status == "paused" || f.status == "won" || f.status == "lost";

    /// <summary>
    /// 综合脚本隐藏标记和战斗状态判断控件是否显示
    /// </summary>
    /// <param name="n">待判断的界面控件</param>
    /// <param name="f">当前战斗帧数据</param>
    /// <returns>本帧是否显示该控件</returns>
    static bool Visible(Control n, Frame f)
    {
        if (GardenTransport.Guest)
        {
            if (n.name=="speed" || n.name=="start" || n.name=="shovel" || n.name=="restart" || n.name=="choose") return false;
            if (n.name=="continue" && (f.status!="paused" || !GardenTransport.GuestPaused)) return false;
        }
        if (n.name=="session" && !GardenTransport.Guest && GardenTransport.Room==null) return false;
        if (n.name=="console" && (OpenConsole==null || f.status!="paused")) return false;
        if (n.Hidden || (n.name == "page" && !GardenEntities.HasPages) || (n.name == "guide" && GardenEntities.HasChoice)) return false;
        if (n.type == "card" && n.name[4] - '0' >= GardenEntities.CardCount) return false;
        return string.IsNullOrEmpty(n.when) || (n.when == "dialog" ? Dialog(f) : f.status == n.when);
    }

    /// <summary>
    /// 把原生界面命中结果转换为游戏操作，优先处理模态弹窗
    /// </summary>
    /// <param name="f">包含本次点击坐标和战斗状态的帧数据</param>
    /// <returns>交给关卡系统的输入动作编号，界面已处理跳转时返回零</returns>
    static int Click(Frame f)
    {
        if (GardenTransport.GuestPaused) f.status="paused";
        for (int i = controls.Length - 1; i >= 0; --i)
        {
            var n = controls[i];
            if (!Visible(n, f) || !n.Contains(f)) continue;
            if (Dialog(f) && n.name != "continue" && n.name != "restart" && n.name != "home" && n.name != "choose" && n.name != "console") continue;
            switch (n.name)
            {
                case "console": OpenConsole?.Invoke(); return 0;
                case "pause": return 3;
                case "shovel": return 4;
                case "home": Navigate?.Invoke(0); return 0;
                case "choose": Navigate?.Invoke(Math.Max(1, GardenRun.Day)); return 0;
                case "continue":
                    if (GardenTransport.Guest) { GardenTransport.GuestPaused=false; return 0; }
                    if (f.status == "won" && GardenRun.Day > 0)
                    {
                        Navigate?.Invoke(GardenRun.Day < GardenEntities.Progress.Days.Count ? GardenRun.Day + 1 : 0);
                        return 0;
                    }
                    return 5;
                case "start": return 5;
                case "speed": return 6;
                case "page": return 7;
                case "restart": return 8;
            }
            if (n.type == "card") return 10 + n.name[4] - '0';
        }
        return 1;
    }

    /// <summary>
    /// 向绘制池提交指定贴图、位置、尺寸和颜色
    /// </summary>
    /// <param name="path">贴图路径，空字符串表示纯色矩形</param>
    /// <param name="x">图像中心横坐标</param>
    /// <param name="y">图像中心纵坐标</param>
    /// <param name="w">绘制宽度</param>
    /// <param name="h">绘制高度</param>
    /// <param name="color">叠加的 RGBA 颜色</param>
    static void Image(string path, float x, float y, float w, float h, uint color = 0xffffffff)
        => paint(0, path, x, y, w, h, 0, color);

    /// <summary>
    /// 以单色纹理绘制矩形区域
    /// </summary>
    /// <param name="x">矩形中心横坐标</param>
    /// <param name="y">矩形中心纵坐标</param>
    /// <param name="w">矩形宽度</param>
    /// <param name="h">矩形高度</param>
    /// <param name="color">填充颜色</param>
    static void Rect(float x, float y, float w, float h, uint color) => Image("", x, y, w, h, color);

    /// <summary>
    /// 在指定位置绘制居中的原生界面文字
    /// </summary>
    /// <param name="value">标签文字</param>
    /// <param name="x">标签横坐标</param>
    /// <param name="y">标签纵坐标</param>
    /// <param name="font">标签字号</param>
    /// <param name="color">文字颜色</param>
    static void Label(string value, float x, float y, int font, uint color = 0xfff6cdff)
        => paint(1, value, x, y, 500, 70, font, color);

    /// <summary>
    /// 根据当前帧状态生成控件文字，脚本设置的覆盖值优先
    /// </summary>
    /// <param name="n">要读取的文本控件</param>
    /// <param name="f">当前战斗帧数据</param>
    /// <returns>脚本覆盖的文字或按本帧状态计算的文字</returns>
    static string Text(Control n, Frame f)
    {
        if (n.Override != null) return n.Override;
        switch (n.name)
        {
            case "title" when GardenTransport.Guest && f.status=="paused":
                return GardenTransport.GuestPaused ? "访客菜单" : "房主已暂停";
            case "session":
                int port=GardenTransport.Guest ? GardenTransport.GuestPort : GardenTransport.Room?.Port??0;
                return (GardenTransport.Guest ? "访客  " : "")+"端口 "+port+"   关卡 ID "+GardenTransport.Level;
            case "sun": return f.sun.ToString();
            case "level": return f.level;
            case "wave": return $"第 {f.wave} / {f.waves} 波";
            case "speed": return $"{f.speed} 倍";
            case "pause": return f.status == "ready" ? "菜单" : "暂停";
            case "hint": return hintUntil > DateTime.UtcNow ? boardHint : f.hint;
            case "title": return f.status == "paused" ? "暂停" : f.status == "won" ? "庭院守住了！" : "防线失守";
            case "summary":
                if (f.status == "won" && GardenEntities.RewardMessage != null)
                    return GardenEntities.RewardMessage;
                return $"已出场 {f.count} / {f.total}   ·   阳光 {f.sun}";
            case "continue": return f.status == "paused" ? "继续游戏" :
                f.status == "won" && GardenRun.Day > 0 ? (GardenRun.Day < GardenEntities.Progress.Days.Count ? "下一关" : "白天篇完成") : "重新挑战";
            default: return n.text;
        }
    }

    /// <summary>
    /// 从拾取点缓出飞向阳光槽，动画只读客户端时间与当前界面位置
    /// </summary>
    /// <param name="frame">当前画面时间和战斗状态</param>
    static void DrawSunFlights(Frame frame)
    {
        if (flights.Count==0) return;
        var bank=nodes["bank"];
        var counter=nodes["sun"];
        for (int i=flights.Count-1;i>=0;i--)
        {
            var item=flights[i];
            float t=(float)((frame.elapsed-item.elapsed)/.42);
            if (t>=1 || t<0) { flights.RemoveAt(i); continue; }
            if (bank.Hidden || counter.Hidden) continue;
            float blend=t*(2-t);
            float x=item.x+(counter.X-item.x)*blend;
            float y=item.y+(bank.Y-bank.H*.12f-item.y)*blend;
            float size=82-43*blend;
            int step=(int)(t*13)%13;
            Image(art["sun"+step],x,y,size,size);
        }
    }

    /// <summary>
    /// 按布局顺序绘制客户端实体、图形、文字面板和原生界面
    /// </summary>
    /// <param name="f">本帧战斗状态及界面显示数据</param>
    static void Draw(Frame f)
    {
        if (GardenTransport.GuestPaused) f.status="paused";
        GardenEntities.DrawClientActors(paint);
        GardenDrawing.Render(paint);
        GardenTextBoards.Render(paint,false);
        GardenEvents.Dialog(f.status);
        foreach (var n in controls)
        {
            if (!Visible(n, f)) continue;
            float x = n.X, y = n.Y, w = n.W, h = n.H;
            switch (n.type)
            {
                case "image":
                    Image(art[n.texture], x, y, w, h);
                    if (n.name == "shovel" && !GardenEntities.HasShovel) Image(art["Shovel"], x, y, w - 9, h - 11);
                    break;
                case "panel": Rect(x, y, w, h, 0x11182b99); break;
                case "label":
                    if (n.name=="session") Rect(x,y,w,h,0x20180cd9);
                    string value = Text(n, f);
                    if (!string.IsNullOrEmpty(value)) paint(1, value, x, y, w, h, n.font, n.name == "sun" ? 0xffffffff : 0xfff6cdff);
                    break;
                case "button":
                    bool hover = n.name == "start" || n.name == "continue" || (n.Contains(f) && (!Dialog(f) || n.when == "dialog" || n.when == "paused"));
                    Image(art[!string.IsNullOrEmpty(n.texture) ? n.texture : hover ? "button_highlighted" : "button_normal"], x, y, w, h);
                    Label(Text(n, f), x - 2, y - 3, n.font, hover ? 0xffef93ff : 0xf5f8caff);
                    break;
                case "card":
                    string name = GardenEntities.CardAt(n.name[4] - '0');
                    bool selected = GardenEntities.Selected(name);
                    int price = GardenEntities.Price(name);
                    float remaining = (float)GardenEntities.Remaining(name, f.time);
                    bool bright = remaining <= 0 && price <= GardenEntities.Sun;
                    string path = GardenEntities.Texture(name, "card");
                    if (selected) Rect(x, y + 2, w + 7, h + 6, 0xffdd42ff);
                    string portrait = GardenEntities.Texture(name, "portrait");
                    if (!string.IsNullOrEmpty(portrait) || (path?.Contains("#") ?? false))
                    {
                        uint tint = bright ? 0xffffffff : 0x85858bff;
                        Image(art["SeedPacket_Larger"], x, y, w, h, tint);
                        Image(portrait ?? path, x, y - h*.13f, w*.85f, h*.66f, tint);
                        paint(9,price.ToString(),x-w*.11f,y+h*.36f,14,0,0,0x422512ff);
                    }
                    else Image(path, x, y + (selected ? 2 : 0), w, h, bright ? 0xffffffff : 0x85858bff);
                    if (GardenEntities.CardLabel(name))
                    {
                        string label = GardenEntities.DisplayName(name);
                        Label(label.Length > 5 ? label.Substring(0,4) + "…" : label, x, y-h/2+5+(selected ? 2 : 0), 10);
                    }
                    if (remaining > 0)
                    {
                        float height = h * remaining / (float)GardenEntities.Cooldown(name);
                        Rect(x, y - h / 2 + height / 2, w, height, 0x140e28aa);
                        Label(((int)remaining + 1).ToString(), x, y - 3, 24);
                    }
                    break;
                case "progress":
                    Image(art["FlagMeter"]+"#0,0,158,23",x,y,w,h);
                    float fraction=Math.Min(1f,(float)f.count/Math.Max(1,f.total));
                    float span=w*144/158, right=x+span/2, length=span*fraction;
                    if (length>0)
                    {
                        int pixels=Math.Max(1,(int)(144*fraction));
                        Image(art["FlagMeter"]+"#"+(151-pixels)+",34,"+pixels+",9",right-length/2,y,length,h*9/23);
                    }
                    for (int wave=1;wave<=f.waves;wave++)
                    {
                        float marker=right-span*wave/f.waves;
                        Image(art["FlagMeterParts"]+"#26,0,6,25",marker,y-10,6,25);
                        Image(art["FlagMeterParts"]+"#52,0,22,23",marker+10,y-15,22,23);
                    }
                    Image(art[n.texture],right-length,y-1,28,29);
                    break;
            }
        }
        DrawSunFlights(f);
        if (Dialog(f)) return;
        if (GardenEntities.HasShovel) Image(art["Shovel"], f.x, f.y, 60, 60);
        else if (GardenEntities.HasChoice && !(f.x >= 174 && f.x < 894 && f.y >= 78 && f.y < 573)) Image(GardenEntities.Preview, f.x, f.y, 70, 70, 0xffffffe0);
    }
}
