using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// 本端事件同步调用，服务端发给客户端的通知通过 TCP 传递，返回 1 表示取消，伤害事件单独返回修改后的数值
internal static class GardenEvents
{
    /// <summary>调用原生桥接层，以 UTF-8 事件名和参数同步通知 Python</summary>
    [DllImport("GardenNative", CallingConvention = CallingConvention.Cdecl)]
    static extern double garden_event(int client, [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
                                      [MarshalAs(UnmanagedType.LPUTF8Str)] string payload);

    /// <summary>向指定端发送 JSON 参数，返回脚本修改的数值或取消标记</summary>
    internal static double Send(bool client, string name, JObject args = null)
    {
        if (client && GardenModApi.Server)
        {
            GardenTransport.Post(true, new JArray("native", name, (JToken)args ?? JValue.CreateNull()));
            return -1;
        }
        return garden_event(client ? 1 : 0, name, args?.ToString(Formatting.None) ?? "");
    }

    /// <summary>派发客户端事件，返回监听器是否取消默认行为</summary>
    internal static bool Client(string name, JObject args = null) => Send(true, name, args) == 1;
    /// <summary>派发服务端事件，返回监听器是否取消默认行为</summary>
    internal static bool Server(string name, JObject args = null) => Send(false, name, args) == 1;

    static bool uiReady, pressed, held, dragged;
    static float startX, startY, elapsed;
    static int width, height;
    static readonly Stack<string> screens = new Stack<string>();

    /// <summary>清除界面栈、指针和分辨率缓存，避免跨场景残留</summary>
    internal static void Reset()
    {
        screens.Clear();
        uiReady = pressed = held = dragged = false;
        width = height = 0;
    }

    /// <summary>将界面全名拆分为事件使用的名称和完整定义</summary>
    static JObject ScreenData(string fullName)
    {
        int dot = fullName.IndexOf('.');
        return new JObject { ["screenDef"] = fullName, ["screenName"] = fullName.Substring(dot + 1) };
    }

    /// <summary>记录新栈顶并发送界面入栈事件</summary>
    static void Push(string name)
    {
        screens.Push(name);
        Client("PushScreenEvent", ScreenData(name));
    }

    /// <summary>依次通知关闭前的界面和出栈后的新栈顶</summary>
    static void Pop()
    {
        Client("PopScreenEvent", ScreenData(screens.Peek()));
        screens.Pop();
        Client("PopScreenAfterClientEvent", ScreenData(screens.Count == 0 ? "" : screens.Peek()));
    }

    /// <summary>首次打开时通知界面初始化完成，并确保主界面已入栈</summary>
    internal static void Open()
    {
        if (!uiReady)
        {
            uiReady = true;
            Client("UiInitFinished");
        }
        if (screens.Count == 0) Push("ha.main");
    }

    /// <summary>根据战斗状态同步暂停、胜利或失败弹窗</summary>
    internal static void Dialog(string status)
    {
        bool show = status == "paused" || status == "won" || status == "lost";
        if (screens.Count > 1 && (!show || screens.Peek() != "ha." + status)) Pop();
        if (show && screens.Count == 1) Push("ha." + status);
    }

    /// <summary>关闭所有界面并结束正在进行的按压操作</summary>
    internal static void Close()
    {
        while (screens.Count > 0) Pop();
        pressed = false;
    }

    /// <summary>打包画布坐标、按压秒数和取消标记</summary>
    static JObject Pointer(float x, float y) => new JObject {
        ["x"] = x, ["y"] = y, ["duration"] = elapsed, ["cancel"] = false
    };

    // 以未缩放时间区分短按和长按，长按不再补发短按
    /// <summary>识别单击、拖动和长按，返回本帧是否允许处理默认点击</summary>
    internal static bool InputFrame(int w, int h, float x, float y, float dt,
                                    bool down, bool active, bool up, bool canceled)
    {
        Client("GameRenderTickEvent");
        if (width > 0 && (width != w || height != h))
            Client("ScreenSizeChangedClientEvent", new JObject {
                ["beforeX"] = (float)width, ["beforeY"] = (float)height,
                ["afterX"] = (float)w, ["afterY"] = (float)h });
        width = w;
        height = h;
        if (down)
        {
            pressed = true;
            held = dragged = false;
            startX = x;
            startY = y;
            elapsed = 0;
            Client("GetEntityByCoordEvent");
        }
        if (!pressed) return false;
        if (!down) elapsed += dt;
        if (Math.Abs(x - startX) > 10 || Math.Abs(y - startY) > 10) dragged = true;
        bool accepted = false;
        if (!canceled && !dragged && !held && elapsed >= .4f)
        {
            held = true;
            accepted = !Client("HoldBeforeClientEvent", Pointer(x, y));
        }
        if (up || canceled || !active)
        {
            pressed = false;
            if (!held && !dragged && !canceled && up)
                accepted = !Client("TapBeforeClientEvent", Pointer(x, y));
            Client("GetEntityByCoordReleaseClientEvent");
            Client("TapOrHoldReleaseClientEvent", new JObject {
                ["x"] = x, ["y"] = y, ["isHold"] = held, ["duration"] = elapsed,
                ["canceled"] = canceled || dragged });
        }
        return accepted;
    }

    /// <summary>在播放内置音效或音乐前询问客户端监听器是否允许</summary>
    internal static bool AllowAudio(string name, float volume)
    {
        var data = new JObject { ["name"] = name, ["cancel"] = false };
        if (volume < 0) return !Client("PlayMusicClientEvent", data);
        data["pos"] = new JArray(0.0, 0.0);
        data["volume"] = volume;
        data["pitch"] = 1.0;
        return !Client("PlaySoundClientEvent", data);
    }

    /// <summary>通知客户端指定音轨已经停止</summary>
    internal static void MusicStopped(string name)
    {
        Client("OnMusicStopClientEvent", new JObject { ["musicName"] = name });
    }
}
