using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;

// 本端事件同步调用，服务端发给客户端的通知通过 TCP 传递，返回 1 表示取消，伤害事件单独返回修改后的数值
internal static class GardenEvents
{
    /// <summary>
    /// 调用原生桥接层，持有解释器锁时将事件参数转换为 Python 对象
    /// </summary>
    /// <param name="client">客户端传一，服务端传零</param>
    /// <param name="name">事件名称</param>
    /// <param name="payload">仅本次调用有效的事件参数句柄</param>
    /// <param name="convert">负责转换托管事件参数的回调</param>
    /// <returns>脚本返回的取消标记或修改后的数值</returns>
    [DllImport("GardenNative", CallingConvention = CallingConvention.Cdecl)]
    static extern double garden_event_value(int client, [MarshalAs(UnmanagedType.LPUTF8Str)] string name,
                                      IntPtr payload, GardenValues.HostCall convert);

    /// <summary>
    /// 向指定端发送事件参数，返回脚本修改的数值或取消标记
    /// </summary>
    /// <param name="client">是否派发到客户端</param>
    /// <param name="name">引擎事件名称</param>
    /// <param name="args">事件参数，省略时发送空负载</param>
    /// <returns>本端回调结果，跨进程投递时返回负一</returns>
    internal static double Send(bool client, string name, JObject args = null)
    {
        if (client && GardenModApi.Server)
        {
            GardenTransport.Post(true, new JArray("native", name, (JToken)args ?? JValue.CreateNull()));
            return -1;
        }
        var handle = args == null ? default(GCHandle) : GCHandle.Alloc(args);
        try
        {
            IntPtr payload = handle.IsAllocated ? GCHandle.ToIntPtr(handle) : IntPtr.Zero;
            return garden_event_value(client ? 1 : 0, name, payload, GardenValues.Callback);
        }
        finally
        {
            if (handle.IsAllocated) handle.Free();
        }
    }

    /// <summary>
    /// 派发客户端事件，返回监听器是否取消默认行为
    /// </summary>
    /// <param name="name">客户端引擎事件名称</param>
    /// <param name="args">事件参数</param>
    /// <returns>本端监听器是否取消默认操作</returns>
    internal static bool Client(string name, JObject args = null) => Send(true, name, args) == 1;

    /// <summary>
    /// 派发服务端事件，返回监听器是否取消默认行为
    /// </summary>
    /// <param name="name">服务端引擎事件名称</param>
    /// <param name="args">事件参数</param>
    /// <returns>监听器是否取消默认操作</returns>
    internal static bool Server(string name, JObject args = null) => Send(false, name, args) == 1;

    static bool uiReady, pressed, held, dragged;
    static float startX, startY, elapsed;
    static int width, height;
    static readonly Stack<string> screens = new Stack<string>();

    /// <summary>
    /// 清除界面栈、指针和分辨率缓存，避免跨场景残留
    /// </summary>
    internal static void Reset()
    {
        screens.Clear();
        uiReady = pressed = held = dragged = false;
        width = height = 0;
    }

    /// <summary>
    /// 将界面全名拆分为事件使用的名称和完整定义
    /// </summary>
    /// <param name="fullName">带命名空间的完整界面名</param>
    /// <returns>界面事件使用的名称与完整定义</returns>
    static JObject ScreenData(string fullName)
    {
        int dot = fullName.IndexOf('.');
        return new JObject { ["screenDef"] = fullName, ["screenName"] = fullName.Substring(dot + 1) };
    }

    /// <summary>
    /// 记录新栈顶并发送界面入栈事件
    /// </summary>
    /// <param name="name">入栈界面的完整名称</param>
    static void Push(string name)
    {
        screens.Push(name);
        Client("PushScreenEvent", ScreenData(name));
    }

    /// <summary>
    /// 依次通知关闭前的界面和出栈后的新栈顶
    /// </summary>
    static void Pop()
    {
        Client("PopScreenEvent", ScreenData(screens.Peek()));
        screens.Pop();
        Client("PopScreenAfterClientEvent", ScreenData(screens.Count == 0 ? "" : screens.Peek()));
    }

    /// <summary>
    /// 首次打开时通知界面初始化完成，并确保主界面已入栈
    /// </summary>
    internal static void Open()
    {
        if (!uiReady)
        {
            uiReady = true;
            Client("UiInitFinished");
        }
        if (screens.Count == 0) Push("ha.main");
    }

    /// <summary>
    /// 根据战斗状态同步暂停、胜利或失败弹窗
    /// </summary>
    /// <param name="status">当前战斗状态</param>
    internal static void Dialog(string status)
    {
        bool show = status == "paused" || status == "won" || status == "lost";
        if (screens.Count > 1 && (!show || screens.Peek() != "ha." + status)) Pop();
        if (show && screens.Count == 1) Push("ha." + status);
    }

    /// <summary>
    /// 关闭所有界面并结束正在进行的按压操作
    /// </summary>
    internal static void Close()
    {
        while (screens.Count > 0) Pop();
        pressed = false;
    }

    /// <summary>
    /// 打包画布坐标、按压秒数和取消标记
    /// </summary>
    /// <param name="x">指针横坐标</param>
    /// <param name="y">指针纵坐标</param>
    /// <returns>携带坐标、按压时长与取消标记的事件参数</returns>
    static JObject Pointer(float x, float y) => new JObject {
        ["x"] = x, ["y"] = y, ["duration"] = elapsed, ["cancel"] = false
    };

    // 以未缩放时间区分短按和长按，长按不再补发短按
    /// <summary>
    /// 识别单击、拖动和长按，返回本帧是否允许处理默认点击
    /// </summary>
    /// <param name="w">当前屏幕宽度</param>
    /// <param name="h">当前屏幕高度</param>
    /// <param name="x">指针在画布上的横坐标</param>
    /// <param name="y">指针在画布上的纵坐标</param>
    /// <param name="dt">本帧经过的秒数</param>
    /// <param name="down">本帧是否刚按下</param>
    /// <param name="active">指针是否持续按下</param>
    /// <param name="up">本帧是否松开</param>
    /// <param name="canceled">本次输入是否被系统取消</param>
    /// <returns>是否允许继续处理默认点击</returns>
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

    /// <summary>
    /// 在播放内置音效或音乐前询问客户端监听器是否允许
    /// </summary>
    /// <param name="name">音效或音乐资源名</param>
    /// <param name="volume">预定播放音量，负值表示背景音乐</param>
    /// <returns>是否允许播放该音频</returns>
    internal static bool AllowAudio(string name, float volume)
    {
        var data = new JObject { ["name"] = name, ["cancel"] = false };
        if (volume < 0) return !Client("PlayMusicClientEvent", data);
        data["pos"] = new JArray(0.0, 0.0);
        data["volume"] = volume;
        data["pitch"] = 1.0;
        return !Client("PlaySoundClientEvent", data);
    }

    /// <summary>
    /// 通知客户端指定音轨已经停止
    /// </summary>
    /// <param name="name">已停止播放的音轨名称</param>
    internal static void MusicStopped(string name)
    {
        Client("OnMusicStopClientEvent", new JObject { ["musicName"] = name });
    }
}
