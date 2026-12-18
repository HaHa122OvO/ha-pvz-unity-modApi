using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

// ha.main 使用逻辑画布坐标，布局、命中测试和界面状态共用同一份控件定义
internal static class GardenScreen
{
    /// <summary>定义脚本访问原生界面时的命令回调</summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int ScreenCall(int op, IntPtr json);
    internal static readonly ScreenCall Callback = Execute;
    /// <summary>定义按画布坐标、尺寸和颜色提交图像或文字的委托</summary>
    internal delegate void Painter(int op, string text, float x, float y, float w, float h, float parameter, uint color);
    static Painter paint;
    static string boardHint;
    static DateTime hintUntil;
    internal static Action<int> Navigate { get; set; }

    /// <summary>显示棋盘操作提示，并根据操作结果播放反馈音效</summary>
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

    /// <summary>在绘制实体之前显示草坪格子、选中范围和种植预览</summary>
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

#pragma warning disable CS0649 // JsonUtility 填充这些字段
    [Serializable] sealed class Layout { public string @namespace; public Screen main; }
    [Serializable] sealed class Screen { public string type; public Control[] controls; }
    [Serializable] sealed class Control
    {
        public string name, type, text, texture, when;
        public float[] offset, size;
        public int font;
        [NonSerialized] public bool Hidden;
        [NonSerialized] public string Override;
        public float X => offset[0];
        public float Y => offset[1];
        public float W => size[0];
        public float H => size[1];
        /// <summary>判断输入点是否落在当前控件的实际显示范围内</summary>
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
        public double time;
    }
#pragma warning restore CS0649

    /// <summary>设置界面绘制入口与资源根路径</summary>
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

    /// <summary>从资源包载入原生界面布局和贴图映射，重建控件索引</summary>
    static void Load()
    {
        var layout = JsonUtility.FromJson<Layout>(File.ReadAllText(Path.Combine(root, "ui", "main.json")));
        if (layout.@namespace != "ha" || layout.main.type != "screen")
            throw new InvalidDataException("Expected screen ha.main");
        nodes.Clear();
        controls = layout.main.controls;
        foreach (var n in controls)
        {
            if (n.offset?.Length != 2 || n.size?.Length != 2) throw new InvalidDataException(n.name);
            nodes.Add(n.name, n);
        }
    }

    /// <summary>解析脚本界面命令，处理绘制、点击、控件覆盖及渲染变量注册</summary>
    [AOT.MonoPInvokeCallback(typeof(ScreenCall))]
    static int Execute(int op, IntPtr json)
    {
        try
        {
            string data = Marshal.PtrToStringUTF8(json);
            if (op == 8)
            {
                var sprite = JsonUtility.FromJson<SpriteDraw>(data);
                string texture = GardenEntities.SpritePath(sprite.entityId, Math.Max(0,sprite.previewTime));
                if (texture == null) return 0;
                paint(0,texture,sprite.x,sprite.y,sprite.width,sprite.height,sprite.angle,(uint)sprite.color);
                return 1;
            }
            if (op == 9)
            {
                var variable = JsonUtility.FromJson<Variable>(data);
                return GardenEntities.RegisterVariable(variable.name,variable.value);
            }
            if (op == 0) { Load(); GardenEvents.Open(); return 1; }
            if (op == 7) { GardenEvents.Close(); return 1; }
            if (op == 1) return Click(JsonUtility.FromJson<Frame>(data));
            if (op == 2) { Draw(JsonUtility.FromJson<Frame>(data)); return 1; }
            if (op == 4) return nodes.ContainsKey(data) ? 1 : 0;
            if (op == 5 || op == 6)
            {
                var f = JsonUtility.FromJson<Frame>(data);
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
            var change = JsonUtility.FromJson<Patch>(data);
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

    /// <summary>判断当前战斗状态是否需要显示模态弹窗</summary>
    static bool Dialog(Frame f) => f.status == "paused" || f.status == "won" || f.status == "lost";

    /// <summary>综合脚本隐藏标记和战斗状态判断控件是否显示</summary>
    static bool Visible(Control n, Frame f)
    {
        if (n.Hidden || (n.name == "page" && !GardenEntities.HasPages) || (n.name == "guide" && GardenEntities.HasChoice)) return false;
        if (n.type == "card" && n.name[4] - '0' >= GardenEntities.CardCount) return false;
        return string.IsNullOrEmpty(n.when) || (n.when == "dialog" ? Dialog(f) : f.status == n.when);
    }

    /// <summary>把原生界面命中结果转换为游戏操作，优先处理模态弹窗</summary>
    static int Click(Frame f)
    {
        for (int i = controls.Length - 1; i >= 0; --i)
        {
            var n = controls[i];
            if (!Visible(n, f) || !n.Contains(f)) continue;
            if (Dialog(f) && n.name != "continue" && n.name != "restart" && n.name != "home" && n.name != "choose") continue;
            switch (n.name)
            {
                case "pause": return 3;
                case "shovel": return 4;
                case "home": Navigate?.Invoke(0); return 0;
                case "choose": Navigate?.Invoke(Math.Max(1, GardenRun.Day)); return 0;
                case "continue":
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

    /// <summary>向绘制池提交指定贴图、位置、尺寸和颜色</summary>
    static void Image(string path, float x, float y, float w, float h, uint color = 0xffffffff)
        => paint(0, path, x, y, w, h, 0, color);
    /// <summary>以单色纹理绘制矩形区域</summary>
    static void Rect(float x, float y, float w, float h, uint color) => Image("", x, y, w, h, color);
    /// <summary>在指定位置绘制居中的原生界面文字</summary>
    static void Label(string value, float x, float y, int font, uint color = 0xfff6cdff)
        => paint(1, value, x, y, 500, 70, font, color);

    /// <summary>根据当前帧状态生成控件文字，脚本设置的覆盖值优先</summary>
    static string Text(Control n, Frame f)
    {
        if (n.Override != null) return n.Override;
        switch (n.name)
        {
            case "sun": return f.sun.ToString();
            case "level": return f.level;
            case "wave": return $"第 {f.wave} / {f.waves} 波";
            case "speed": return $"{f.speed} 倍";
            case "pause": return f.status == "ready" ? "菜单" : "暂停";
            case "hint": return hintUntil > DateTime.UtcNow ? boardHint : f.hint;
            case "title": return f.status == "paused" ? "暂停" : f.status == "won" ? "庭院守住了！" : "防线失守";
            case "summary":
                if (f.status == "won" && GardenEntities.Progress.UnlockMessage != null)
                    return GardenEntities.Progress.UnlockMessage;
                return $"已出场 {f.count} / {f.total}   ·   阳光 {f.sun}";
            case "continue": return f.status == "paused" ? "继续游戏" :
                f.status == "won" && GardenRun.Day > 0 ? (GardenRun.Day < GardenEntities.Progress.Days.Count ? "下一关" : "白天篇完成") : "重新挑战";
            default: return n.text;
        }
    }

    /// <summary>按布局顺序绘制客户端实体、图形、文字面板和原生界面</summary>
    static void Draw(Frame f)
    {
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
                    if (path.Contains("#"))
                    {
                        uint tint = bright ? 0xffffffff : 0x85858bff;
                        Image(art["CardSlot"]+"#1,13,98,126", x, y, w, h, tint);
                        Image(path, x, y - 9, w - 2, h - 19, tint);
                        Label(price.ToString(), x - 8, y + 26, 14);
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
                    Rect(x, y, w, h, 0x351f14ff);
                    float length = (w - 6) * f.count / Math.Max(1, f.total);
                    float left = x - w / 2 + 3;
                    Rect(left + length / 2, y, length, h - 5, 0xa3d932ff);
                    Image(art[n.texture], left + length, y + 1, 23, 24);
                    break;
            }
        }
        if (Dialog(f)) return;
        if (GardenEntities.HasShovel) Image(art["Shovel"], f.x, f.y, 60, 60);
        else if (GardenEntities.HasChoice && !(f.x >= 174 && f.x < 894 && f.y >= 78 && f.y < 573)) Image(GardenEntities.Preview, f.x, f.y, 70, 70, 0xffffffe0);
    }
}
