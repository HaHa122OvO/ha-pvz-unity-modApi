using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// 单机双端只在本机建立一对 TCP 连接，不对局域网开放
internal static class GardenTransport
{
    const int MaxPacket = 4 * 1024 * 1024;
    const int MaxPending = 16 * 1024 * 1024;
    static Endpoint client, server;

    sealed class Endpoint : IDisposable
    {
        internal readonly Socket socket;
        readonly Queue<byte[]> pending = new Queue<byte[]>();
        readonly byte[] buffer = new byte[32768];
        readonly MemoryStream input = new MemoryStream();
        int sent, queued;

        /// <summary>启用无延迟非阻塞收发，让发送端无需等待接收端回调</summary>
        internal Endpoint(Socket connection)
        {
            socket = connection;
            socket.NoDelay = true;
            socket.Blocking = false;
        }

        /// <summary>JSON 内换行会被转义，使用单独的换行字节标记消息边界</summary>
        internal void Send(JArray packet)
        {
            var data = Encoding.UTF8.GetBytes(packet.ToString(Formatting.None) + "\n");
            if (data.Length > MaxPacket || queued + data.Length > MaxPending)
                throw new IOException("本机 TCP 消息或发送队列超出容量");
            pending.Enqueue(data);
            queued += data.Length;
            Flush();
        }

        /// <summary>保留短写的剩余字节，下一次轮询时继续发送</summary>
        void Flush()
        {
            while (pending.Count > 0)
            {
                byte[] data = pending.Peek();
                int count = socket.Send(data,sent,data.Length-sent,SocketFlags.None,out SocketError error);
                if (error == SocketError.WouldBlock) return;
                if (error != SocketError.Success || count == 0) throw new IOException("本机 TCP 写入失败 " + error);
                queued -= count;
                sent += count;
                if (sent == data.Length) { pending.Dequeue(); sent = 0; }
            }
        }

        /// <summary>处理半包、粘包及跨缓冲区的中文，限制单次读取工作量</summary>
        internal JArray Receive()
        {
            Flush();
            var messages = new JArray();
            for (int pass=0; pass<32 && socket.Available>0; pass++)
            {
                int n = socket.Receive(buffer,0,buffer.Length,SocketFlags.None,out SocketError error);
                if (error == SocketError.WouldBlock) break;
                if (error != SocketError.Success || n==0) throw new IOException("本机 TCP 已断开");
                int start=0;
                for (int i=0; i<n; i++)
                {
                    if (buffer[i]!=10) continue;
                    input.Write(buffer,start,i-start);
                    var json = Encoding.UTF8.GetString(input.GetBuffer(),0,(int)input.Length);
                    messages.Add(GardenModApi.Parse(json));
                    input.SetLength(0);
                    start=i+1;
                }
                input.Write(buffer,start,n-start);
                if (input.Length>MaxPacket) throw new InvalidDataException("本机 TCP 消息过长");
            }
            return messages;
        }

        /// <summary>释放本端连接和缓存</summary>
        public void Dispose() { socket.Dispose(); input.Dispose(); }
    }

    /// <summary>绑定回环地址上的临时端口，校验连接来源并立即关闭监听</summary>
    internal static void Open()
    {
        Close();
        using (var listener = new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp))
        {
            listener.Bind(new IPEndPoint(IPAddress.Loopback,0));
            listener.Listen(1);
            var link = new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
            try
            {
                link.Connect(listener.LocalEndPoint);
                client = new Endpoint(link);
                server = new Endpoint(listener.Accept());
                if (!link.LocalEndPoint.Equals(server.socket.RemoteEndPoint)) throw new IOException("本机 TCP 来源不符");
            }
            catch { link.Dispose(); Close(); throw; }
        }
    }

    /// <summary>向对端投递消息，同一连接按发送顺序接收</summary>
    internal static void Post(bool fromServer, JArray packet) => (fromServer ? server : client).Send(packet);

    /// <summary>仅取出本端的完整消息</summary>
    internal static JArray Drain(bool onServer) => (onServer ? server : client).Receive();

    /// <summary>服务端停止后关闭两端套接字</summary>
    internal static void Close()
    {
        client?.Dispose();
        server?.Dispose();
        client = server = null;
    }
}
