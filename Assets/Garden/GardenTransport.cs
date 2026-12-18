using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// 房主使用私有回环连接驱动战斗，访客通过受限会话接收快照并请求种植
/// </summary>
internal static class GardenTransport
{
    const int MaxPacket = 4 * 1024 * 1024;
    const int MaxPending = 16 * 1024 * 1024;
    static Endpoint peer;
    internal static GardenLan Room { get; set; }
    internal static int GuestPort { get; set; }
    internal static string Level="level:morning", Player="local:1";
    internal static bool Guest => Player!="local:1";
    internal static bool GuestPaused;
    internal static string Disconnected;
    static bool firstState;
    static long lastPing, lastState;

    /// <summary>
    /// 使用访客连接替代本机战斗进程，只允许本地执行客户端命令
    /// </summary>
    /// <param name="link">已校验关卡的访客连接</param>
    /// <param name="id">房主分配的访客编号</param>
    /// <param name="level">加入的关卡编号</param>
    internal static void AttachGuest(Endpoint link,string id,string level)
    {
        peer=link;
        Player=id;
        Level=level;
        Server=Closing=GuestPaused=false;
        firstState=consoleEnabled=true;
        lastState=DateTime.UtcNow.Ticks;
        lastPing=0;
        Disconnected=null;
    }

    /// <summary>
    /// 访客连接只传输种植请求，普通客户端事件和调试包不跨越联机边界
    /// </summary>
    /// <param name="packet">本地生成的脚本消息</param>
    static void GuestPost(JArray packet)
    {
        string kind=(string)packet[0];
        if (kind=="ready") peer.Send(new JArray("ready"));
        if (kind!="event" || (string)packet[1]!="core" || (string)packet[2]!="display" ||
            (string)packet[3]!="GardenActionEvent" || !(packet[4] is JObject input)) return;
        int key=(int)input["key"];
        if (key==3) { GuestPaused=!GuestPaused; return; }
        if (GuestPaused || firstState) return;
        var action=GardenEntities.GuestInput(key,(double)input["x"],(double)input["y"]);
        if (action!=null) peer.Send(action);
    }

    /// <summary>
    /// 仅将房主的战斗快照交给客户端渲染，拒绝远端传来的引擎指令和脚本
    /// </summary>
    /// <returns>本地构造的客户端事件</returns>
    static JArray GuestRead()
    {
        var batch=new JArray();
        long now=DateTime.UtcNow.Ticks;
        if (now-lastPing>TimeSpan.TicksPerSecond*4)
        {
            peer.Send(new JArray("ping"));
            lastPing=now;
        }
        foreach (JArray packet in peer.Receive())
        {
            if (packet.Count!=2) throw new InvalidDataException();
            if ((string)packet[0]=="result")
            {
                GardenEntities.GuestAnswer((bool)packet[1]);
                continue;
            }
            if ((string)packet[0]!="state" || !(packet[1] is JObject state))
                throw new InvalidDataException();
            GardenEntities.ValidateGuestState(state);
            if (firstState)
            {
                batch.Add(new JArray("screen",true));
                batch.Add(new JArray("native","LevelModLoadedEvent",new JObject { ["levelId"]=Level }));
                firstState=false;
            }
            lastState=now;
            batch.Add(new JArray("battle",state));
        }
        if (now-lastState>TimeSpan.TicksPerSecond*20) throw new TimeoutException();
        return batch;
    }
    static bool consoleEnabled;
    static JArray localCommand;
    static int commandId;
    static bool waitingServer;
    static Action<bool,string> finishCommand;

    /// <summary>
    /// 提交一条本机用户输入，客户端命令只进入本进程的下一帧
    /// </summary>
    /// <param name="server">为真时通过当前战斗连接交给服务端</param>
    /// <param name="source">多行 Python 源码</param>
    /// <param name="done">收到结果时回传成功标志和输出文本</param>
    internal static void RunConsole(bool server,string source,Action<bool,string> done)
    {
        if (Guest && server) throw new InvalidOperationException("访客只能执行本机客户端脚本");
        if (!consoleEnabled || Server || Closing || !Connected) throw new InvalidOperationException("调试会话未开启");
        if (finishCommand!=null) throw new InvalidOperationException("请等待上一条命令完成");
        if (string.IsNullOrWhiteSpace(source) || source.Length>8192) throw new ArgumentException("请输入 1 至 8192 个字符");
        if (done==null) throw new ArgumentNullException(nameof(done));
        var request=new JArray(server ? "console" : "localConsole",++commandId,source);
        if (server) Post(false,request);
        else localCommand=request;
        waitingServer=server;
        finishCommand=done;
    }

    /// <summary>
    /// 匹配当前请求编号和执行端，忽略过期响应
    /// </summary>
    /// <param name="server">结果是否来自服务端</param>
    /// <param name="packet">结果类型、序号、是否成功和文本</param>
    static void FinishConsole(bool server,JArray packet)
    {
        if (finishCommand==null || server!=waitingServer || packet.Count!=4 ||
            packet[1].Type!=JTokenType.Integer || (long)packet[1]!=commandId ||
            packet[2].Type!=JTokenType.Boolean || packet[3].Type!=JTokenType.String) return;
        var done=finishCommand;
        finishCommand=null;
        done((bool)packet[2],(string)packet[3]);
    }

    /// <summary>
    /// 模组消息不能提交控制台指令，本地输出直接回到当前界面
    /// </summary>
    /// <param name="server">消息发送端</param>
    /// <param name="packet">脚本提交的消息</param>
    internal static void PostScript(bool server,JArray packet)
    {
        string kind=(string)packet[0];
        if (kind=="console" || kind=="localConsole" || kind=="visitor") throw new InvalidOperationException("控制台命令只接受本机界面输入");
        if (kind=="consoleResult" && !Server && !server) FinishConsole(false,packet);
        else Post(server,packet);
    }

    /// <summary>
    /// 当前会话的客户端是否为移动设备
    /// </summary>
    internal static bool Mobile { get; set; }
    internal static string Version = "1.0";

    /// <summary>
    /// 当前进程是否为服务端
    /// </summary>
    internal static bool Server { get; private set; }

    /// <summary>
    /// 当前进程是否持有已接管的连接
    /// </summary>
    internal static bool Connected => peer != null;

    /// <summary>
    /// 当前会话是否正在关闭
    /// </summary>
    internal static bool Closing { get; private set; }

    internal sealed class Endpoint : IDisposable
    {
        internal readonly Socket socket;
        readonly Queue<byte[]> pending = new Queue<byte[]>();
        readonly byte[] buffer = new byte[32768];
        readonly MemoryStream input = new MemoryStream();
        int sent, queued;
        readonly int incoming;
        internal bool Backlogged => queued>0;

        /// <summary>
        /// 启用无延迟非阻塞收发，让发送端无需等待接收端回调
        /// </summary>
        /// <param name="connection">已完成握手的本端套接字</param>
        /// <param name="limit">单条接收消息的字节上限</param>
        internal Endpoint(Socket connection,int limit=MaxPacket)
        {
            incoming=limit;
            socket = connection;
            socket.NoDelay = true;
            socket.Blocking = false;
        }

        /// <summary>
        /// JSON 内换行会被转义，使用单独的换行字节标记消息边界
        /// </summary>
        /// <param name="packet">将按顺序写入连接的消息数组</param>
        internal void Send(JArray packet)
        {
            var data = Encoding.UTF8.GetBytes(packet.ToString(Formatting.None) + "\n");
            if (data.Length > MaxPacket || queued + data.Length > MaxPending)
                throw new IOException("TCP 消息或发送队列超出容量");
            pending.Enqueue(data);
            queued += data.Length;
            Flush();
        }

        /// <summary>
        /// 保留短写的剩余字节，下一次轮询时继续发送
        /// </summary>
        void Flush()
        {
            while (pending.Count > 0)
            {
                byte[] data = pending.Peek();
                int count = socket.Send(data,sent,data.Length-sent,SocketFlags.None,out SocketError error);
                if (error == SocketError.WouldBlock) return;
                if (error != SocketError.Success || count == 0) throw new IOException("TCP 写入失败 " + error);
                queued -= count;
                sent += count;
                if (sent == data.Length) { pending.Dequeue(); sent = 0; }
            }
        }

        /// <summary>
        /// 处理半包、粘包及跨缓冲区的中文，限制单次读取工作量
        /// </summary>
        /// <returns>本轮接收并解析完毕的完整消息列表</returns>
        internal JArray Receive()
        {
            if (socket.Poll(0,SelectMode.SelectRead) && socket.Available==0)
                throw new EndOfStreamException("TCP 对端已退出");
            Flush();
            var messages = new JArray();
            for (int pass=0; pass<32 && socket.Available>0; pass++)
            {
                int n = socket.Receive(buffer,0,buffer.Length,SocketFlags.None,out SocketError error);
                if (error == SocketError.WouldBlock) break;
                if (error != SocketError.Success || n==0) throw new IOException("TCP 已断开");
                if (incoming<MaxPacket && n>4096) throw new InvalidDataException();
                int start=0;
                for (int i=0; i<n; i++)
                {
                    if (buffer[i]!=10) continue;
                    input.Write(buffer,start,i-start);
                    if (input.Length>incoming) throw new InvalidDataException("TCP 消息过长");
                    var json = Encoding.UTF8.GetString(input.GetBuffer(),0,(int)input.Length);
                    if (incoming<MaxPacket && messages.Count>=16) throw new InvalidDataException();
                    messages.Add(GardenModApi.Parse(json));
                    input.SetLength(0);
                    start=i+1;
                }
                input.Write(buffer,start,n-start);
                if (input.Length>incoming) throw new InvalidDataException("TCP 消息过长");
            }
            return messages;
        }

        /// <summary>
        /// 释放本端连接和缓存
        /// </summary>
        public void Dispose() { socket.Dispose(); input.Dispose(); }
    }

    /// <summary>
    /// 接管已认证的单个连接，进程内不保留对端套接字
    /// </summary>
    /// <param name="socket">已通过身份校验的本端套接字</param>
    /// <param name="server">当前进程是否为服务端</param>
    /// <param name="console">握手时确定的调试开关，默认关闭</param>
    internal static void Attach(Socket socket, bool server, bool console=false)
    {
        if (peer != null) throw new InvalidOperationException("重复连接");
        peer = new Endpoint(socket);
        Server = server;
        consoleEnabled=console;
        Closing = false;
    }

    /// <summary>
    /// 同步交换启动参数，每条握手消息都有独立的长度限制和超时
    /// </summary>
    /// <param name="socket">本机回环连接套接字</param>
    /// <param name="outbound">发给对端的握手数据</param>
    /// <returns>从对端读取的握手对象</returns>
    internal static JObject Exchange(Socket socket, JObject outbound)
    {
        socket.ReceiveTimeout = socket.SendTimeout = 30000;
        using (var stream = new NetworkStream(socket,false))
        {
            using (var writer = new BinaryWriter(stream,Encoding.UTF8,true))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(outbound.ToString(Formatting.None));
                writer.Write(bytes.Length);
                writer.Write(bytes);
            }
            using (var reader = new BinaryReader(stream,Encoding.UTF8,true))
            {
                int n = reader.ReadInt32();
                if (n <= 0 || n > 65536) throw new InvalidDataException("握手消息大小无效");
                byte[] bytes = reader.ReadBytes(n);
                if (bytes.Length != n) throw new EndOfStreamException();
                return (JObject)GardenModApi.Parse(Encoding.UTF8.GetString(bytes));
            }
        }
    }

    /// <summary>
    /// 发送方向由进程确定，服务端结束后不再向已退出的客户端投递
    /// </summary>
    /// <param name="fromServer">消息是否由服务端发出</param>
    /// <param name="packet">按协议排列的消息类型和内容</param>
    internal static void Post(bool fromServer, JArray packet)
    {
        if (fromServer != Server) throw new InvalidOperationException("消息发送端错误");
        if (Closing) return;
        if (!Guest) { peer.Send(packet); return; }
        try { GuestPost(packet); }
        catch (Exception) { Disconnected="与房主的连接已断开"; }
    }

    /// <summary>
    /// 按 TCP 顺序接收消息，调试会话单独校验控制台请求和响应
    /// </summary>
    /// <param name="onServer">是否读取服务端接收队列</param>
    /// <returns>按到达顺序排列的本端消息列表</returns>
    internal static JArray Drain(bool onServer)
    {
        if (onServer != Server) throw new InvalidOperationException("消息接收端错误");
        JArray batch;
        if (Guest)
        {
            try { batch=GuestRead(); }
            catch (Exception) { Disconnected="对局已结束或与房主的连接中断"; return new JArray(); }
        }
        else batch=peer.Receive();
        if (Server)
            foreach (JArray packet in batch)
            {
                string kind = (string)packet[0];
                if (kind=="visitor") { GardenEntities.Visit(packet); continue; }
                if (kind=="quit") { Closing=true; break; }
                if (kind=="console" && consoleEnabled && packet.Count==3 &&
                    packet[1].Type==JTokenType.Integer && packet[2].Type==JTokenType.String &&
                    ((string)packet[2]).Length<=8192) continue;
                if (kind=="ready" || kind=="pointer") continue;
                if (kind!="event" || packet.Count!=5 || !(packet[4] is JObject) ||
                    ((string)packet[1]=="pvz" && (string)packet[2]=="engine"))
                    throw new InvalidDataException("拒绝非法客户端消息");
            }
        else
        {
            for (int i=0;i<batch.Count;)
            {
                var packet=(JArray)batch[i];
                string kind=(string)packet[0];
                if (kind=="battle" && !Guest) Room?.Publish((JObject)packet[1]);
                if (kind=="visitorResult") Room?.Answer((string)packet[1],(bool)packet[2]);
                else if (kind=="consoleResult") FinishConsole(true,packet);
                else if (kind!="console" && kind!="localConsole") { i++; continue; }
                batch.RemoveAt(i);
            }
            if (localCommand!=null) { batch.Add(localCommand); localCommand=null; }
        }
        return batch;
    }

    /// <summary>
    /// 释放当前进程持有的连接
    /// </summary>
    internal static void Close()
    {
        Player="local:1";
        Level="level:morning";
        GuestPaused=false;
        Disconnected=null;
        consoleEnabled=false;
        localCommand=null;
        finishCommand=null;
        Closing = true;
        peer?.Dispose();
        peer = null;
    }
}
