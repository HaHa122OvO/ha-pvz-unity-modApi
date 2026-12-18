using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json.Linq;

/// <summary>
/// 独立的联机入口，只交换对局快照、玩家生命周期和种植请求
/// </summary>
internal sealed class GardenLan : IDisposable
{
    const string Protocol="ha-garden/1";
    readonly TcpListener listener;
    readonly UdpClient beacon;
    readonly Action<JArray> relay;
    readonly List<Visitor> visitors=new List<Visitor>();
    readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();
    int nextId;
    double broadcastAt;
    JObject latest;
    string catalog;
    internal string Level { get; private set; }
    internal int Port { get; private set; }
    internal int Players => visitors.Count(v=>v.Joined)+1;

    sealed class Visitor
    {
        internal GardenTransport.Endpoint Pipe;
        internal string Id;
        internal bool Joined, Mobile;
        internal double Deadline, NextPlant;
    }

    /// <summary>
    /// 启动时分配 TCP 端口，同号 UDP 仅用于局域网发现
    /// </summary>
    /// <param name="send">将已校验的操作送入房主私有战斗连接</param>
    internal GardenLan(Action<JArray> send)
    {
        relay=send;
        listener=new TcpListener(IPAddress.Any,0);
        listener.Start(8);
        Port=((IPEndPoint)listener.LocalEndpoint).Port;
        try { beacon=new UdpClient(Port); }
        catch (SocketException) { beacon=null; }
    }

    /// <summary>
    /// 创建本局独立的加入标识，切换战斗场景时旧标识立即失效
    /// </summary>
    /// <param name="day">关卡序号</param>
    /// <param name="identity">双方需要匹配的资源和模组目录摘要</param>
    internal void Begin(int day,string identity)
    {
        End();
        Level=day.ToString()+"-"+Guid.NewGuid().ToString("N").Substring(0,8).ToUpperInvariant();
        catalog=identity;
    }

    /// <summary>
    /// 只比较模组、实体与效果标识符，不发送文件或本机目录
    /// </summary>
    /// <returns>本地资源目录摘要</returns>
    internal static string Catalog()
    {
        var bytes=Encoding.UTF8.GetBytes(GardenEntities.CatalogIdentity().ToString(Newtonsoft.Json.Formatting.None));
        using (var hash=System.Security.Cryptography.SHA256.Create())
            return Convert.ToBase64String(hash.ComputeHash(bytes));
    }

    /// <summary>
    /// 缓存最近一帧，访客只收到渲染所需状态
    /// </summary>
    /// <param name="state">房主收到的权威快照</param>
    internal void Publish(JObject state)
    {
        if (Level==null) return;
        latest=state;
        broadcastAt=0;
    }

    /// <summary>
    /// 将种植结果发送给对应玩家
    /// </summary>
    /// <param name="id">服务端登记的玩家编号</param>
    /// <param name="success">是否成功</param>
    internal void Answer(string id,bool success)
    {
        var v=visitors.Find(item=>item.Joined && item.Id==id);
        if (v==null) return;
        try { v.Pipe.Send(new JArray("result",success)); }
        catch (Exception) { Remove(v); }
    }

    /// <summary>
    /// 由房主为连接分配身份，远端只能按卡组索引和行列请求种植
    /// </summary>
    /// <param name="v">会话</param>
    /// <param name="p">完整消息</param>
    /// <param name="now">单调时钟秒数</param>
    void Accept(Visitor v,JArray p,double now)
    {
        string kind=(string)p[0];
        if (v.Id==null)
        {
            if (kind!=Protocol || p.Count!=4 || p[3].Type!=JTokenType.Boolean)
                throw new InvalidDataException();
            string error=latest==null ? "房主尚未进入对局" :
                (string)p[1]!=Level ? "关卡 ID 不匹配" :
                (string)p[2]!=catalog ? "双方模组、实体或状态效果列表不同" : null;
            if (error!=null)
            {
                v.Pipe.Send(new JArray("reject",error));
                throw new InvalidDataException();
            }
            v.Id="guest:"+(++nextId);
            v.Mobile=(bool)p[3];
            v.Deadline=now+90;
            v.Pipe.Send(new JArray("welcome",v.Id));
            return;
        }
        if (!v.Joined && kind=="ready" && p.Count==1)
        {
            v.Joined=true;
            relay(new JArray("visitor","join",v.Id,v.Mobile));
            broadcastAt=0;
        }
        else if (v.Joined && kind=="plant" && p.Count==4 && p.Skip(1).All(x=>x.Type==JTokenType.Integer))
        {
            int slot=(int)p[1], row=(int)p[2], col=(int)p[3];
            if (slot<0 || slot>=((JArray)latest["board"]["deck"]).Count || row<0 || row>=5 || col<0 || col>=9)
                throw new InvalidDataException();
            if (now<v.NextPlant) { v.Pipe.Send(new JArray("result",false)); return; }
            v.NextPlant=now+.08;
            relay(new JArray("visitor","plant",v.Id,slot,row,col));
        }
        else if (!v.Joined || kind!="ping" || p.Count!=1) throw new InvalidDataException();
        v.Deadline=now+35;
    }

    /// <summary>
    /// 断开单个访客并通知战斗进程
    /// </summary>
    /// <param name="v">待移除的连接</param>
    void Remove(Visitor v)
    {
        if (!visitors.Remove(v)) return;
        v.Pipe.Dispose();
        if (!v.Joined) return;
        try { relay(new JArray("visitor","leave",v.Id)); }
        catch (IOException) { }
        catch (SocketException) { }
    }

    /// <summary>
    /// 每帧限制接入和发现数量，不等待慢连接或缺失的消息
    /// </summary>
    internal void Pump()
    {
        double now=clock.Elapsed.TotalSeconds;
        try
        {
            for (int i=0;beacon!=null && i<8 && beacon.Available>0;i++)
            {
                IPEndPoint from=null;
                byte[] query=beacon.Receive(ref from);
                if (latest==null || query.Length!=Protocol.Length || Encoding.ASCII.GetString(query)!=Protocol) continue;
                beacon.Send(query,query.Length,from);
            }
        }
        catch (SocketException) { }
        for (int i=0;i<4 && listener.Pending();i++)
        {
            var socket=listener.AcceptSocket();
            if (visitors.Count>=12) { socket.Dispose(); continue; }
            visitors.Add(new Visitor { Pipe=new GardenTransport.Endpoint(socket,512), Deadline=now+6 });
        }
        if (visitors.Count==0) return;
        JArray snapshot=null;
        foreach (var v in visitors.ToArray())
        {
            try
            {
                if (now>v.Deadline) throw new TimeoutException();
                foreach (JArray packet in v.Pipe.Receive()) Accept(v,packet,now);
                if (!v.Joined || latest==null || now<broadcastAt || v.Pipe.Backlogged) continue;
                if (snapshot==null)
                {
                    var copy=(JObject)latest.DeepClone();
                    foreach (JObject unit in copy["units"])
                    {
                        unit.Remove("tags");
                        unit.Remove("overrides");
                    }
                    copy["board"]["choice"]="";
                    copy["board"]["page"]=0;
                    copy["board"]["reward"]=null;
                    snapshot=new JArray("state",copy);
                }
                v.Pipe.Send(snapshot);
            }
            catch (Exception) { Remove(v); }
        }
        if (snapshot!=null) broadcastAt=now+1;
    }

    /// <summary>
    /// 结束对局并保留游戏启动时取得的监听端口
    /// </summary>
    internal void End()
    {
        foreach (var v in visitors.ToArray()) Remove(v);
        latest=null;
        Level=null;
    }

    /// <summary>
    /// 退出游戏时释放所有监听和玩家连接
    /// </summary>
    public void Dispose()
    {
        End();
        beacon?.Close();
        listener.Stop();
    }

    /// <summary>
    /// 非阻塞加入流程，空地址时先在指定端口发现局域网房主
    /// </summary>
    internal sealed class Dial : IDisposable
    {
        readonly int port;
        readonly string level, identity;
        readonly bool mobile;
        readonly System.Diagnostics.Stopwatch timer=System.Diagnostics.Stopwatch.StartNew();
        UdpClient probe;
        Socket socket;
        GardenTransport.Endpoint pipe;
        double retry;
        internal string Player { get; private set; }

        /// <summary>
        /// 校验输入并准备连接，不在主线程等待网络
        /// </summary>
        /// <param name="ip">房主 IPv4，空字符串代表自动发现</param>
        /// <param name="number">房主监听端口</param>
        /// <param name="id">对局显示的关卡编号</param>
        /// <param name="catalogId">模组摘要</param>
        /// <param name="phone">访客是否为移动设备</param>
        internal Dial(string ip,int number,string id,string catalogId,bool phone)
        {
            port=number;
            level=id.Trim().ToUpperInvariant();
            identity=catalogId;
            mobile=phone;
            if (port<1 || port>65535 || level.Length<1 || level.Length>32) throw new ArgumentException("请填写有效的端口和关卡 ID");
            if (string.IsNullOrWhiteSpace(ip))
                probe=new UdpClient(0) { EnableBroadcast=true };
            else if (IPAddress.TryParse(ip.Trim(),out var address) && address.AddressFamily==AddressFamily.InterNetwork)
                Connect(address);
            else throw new ArgumentException("请输入 IPv4 地址，留空可在局域网查找");
        }

        /// <summary>
        /// 发起非阻塞 TCP 连接
        /// </summary>
        /// <param name="address">目标 IPv4 地址</param>
        void Connect(IPAddress address)
        {
            socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp) { Blocking=false };
            try { socket.Connect(address,port); }
            catch (SocketException e) when (e.SocketErrorCode==SocketError.WouldBlock ||
                e.SocketErrorCode==SocketError.InProgress || e.SocketErrorCode==SocketError.AlreadyInProgress) { }
            catch { socket.Dispose(); throw; }
        }

        /// <summary>
        /// 推进自动发现和握手，成功时交出已连接的套接字
        /// </summary>
        /// <returns>已确认关卡的连接，等待期间返回空</returns>
        internal GardenTransport.Endpoint Poll()
        {
            double now=timer.Elapsed.TotalSeconds;
            if (now>9) throw new TimeoutException("连接超时，请核对端口或直接输入房主 IP");
            if (probe!=null)
            {
                if (now>=retry)
                {
                    byte[] request=Encoding.ASCII.GetBytes(Protocol);
                    probe.Send(request,request.Length,new IPEndPoint(IPAddress.Broadcast,port));
                    probe.Send(request,request.Length,new IPEndPoint(IPAddress.Loopback,port));
                    retry=now+1;
                }
                if (probe.Available==0) return null;
                IPEndPoint sender=null;
                if (Encoding.ASCII.GetString(probe.Receive(ref sender))!=Protocol || sender.Port!=port) return null;
                probe.Close();
                probe=null;
                Connect(sender.Address);
            }
            if (pipe==null)
            {
                if (socket.Poll(0,SelectMode.SelectError)) throw new IOException("无法连接房主，请核对 IP 和端口");
                if (!socket.Poll(0,SelectMode.SelectWrite)) return null;
                pipe=new GardenTransport.Endpoint(socket);
                socket=null;
                pipe.Send(new JArray(Protocol,level,identity,mobile));
            }
            foreach (JArray msg in pipe.Receive())
            {
                if ((string)msg[0]=="reject") throw new InvalidDataException((string)msg[1]);
                string id=(string)msg[1];
                if (msg.Count!=2 || (string)msg[0]!="welcome" || id==null || !id.StartsWith("guest:",StringComparison.Ordinal)
                    || !int.TryParse(id.Substring(6),out int number) || number<=0 || id!="guest:"+number)
                    throw new InvalidDataException("对局协议不匹配");
                Player=id;
                var link=pipe;
                pipe=null;
                return link;
            }
            return null;
        }

        /// <summary>
        /// 取消连接或释放未完成的握手
        /// </summary>
        public void Dispose()
        {
            probe?.Close();
            socket?.Dispose();
            pipe?.Dispose();
        }
    }
}
