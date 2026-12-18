using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using Newtonsoft.Json.Linq;

// 独立战斗进程只依赖原生解释器与 SQLite，禁止调用 Unity 显示接口
internal static class Host
{
    /// <summary>
    /// 接收原生桥接层的消息，服务端仅处理日志
    /// </summary>
    /// <param name="op">宿主操作编号</param>
    /// <param name="text">以零结尾的日志文本地址</param>
    /// <param name="x">保留的横坐标</param>
    /// <param name="y">保留的纵坐标</param>
    /// <param name="w">保留的宽度</param>
    /// <param name="h">保留的高度</param>
    /// <param name="parameter">保留的显示参数</param>
    /// <param name="rgba">保留的颜色值</param>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    delegate void Dispatch(int op,IntPtr text,float x,float y,float w,float h,float parameter,uint rgba);
    static readonly Dispatch log=Log;

    /// <summary>
    /// 启动服务端解释器并注册宿主回调
    /// </summary>
    /// <param name="callback">日志回调</param>
    /// <param name="library">标准库压缩包路径</param>
    /// <param name="scripts">服务端脚本根目录</param>
    /// <param name="entities">实体命令回调</param>
    /// <returns>启动成功返回一，失败返回零</returns>
    [DllImport("GardenNative",CallingConvention=CallingConvention.Cdecl)]
    static extern int garden_start_typed(Dispatch callback,[MarshalAs(UnmanagedType.LPUTF8Str)] string library,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string scripts,GardenEntities.EntityCall entities);

    /// <summary>
    /// 推进服务端帧或通知解释器退出
    /// </summary>
    /// <param name="dt">两帧间隔秒数</param>
    /// <param name="x">保留的指针横坐标</param>
    /// <param name="y">保留的指针纵坐标</param>
    /// <param name="key">负一表示退出，正常帧传零</param>
    /// <returns>处理成功返回一，失败返回零</returns>
    [DllImport("GardenNative",CallingConvention=CallingConvention.Cdecl)]
    static extern int garden_frame(float dt,float x,float y,int key);

    /// <summary>
    /// 释放服务端解释器和原生回调引用
    /// </summary>
    [DllImport("GardenNative",CallingConvention=CallingConvention.Cdecl)]
    static extern void garden_stop();

    /// <summary>
    /// 转发脚本日志，断开连接后仍允许清理钩子记录错误
    /// </summary>
    /// <param name="op">宿主操作编号</param>
    /// <param name="text">以零结尾的日志文本地址</param>
    /// <param name="x">保留的横坐标</param>
    /// <param name="y">保留的纵坐标</param>
    /// <param name="w">保留的宽度</param>
    /// <param name="h">保留的高度</param>
    /// <param name="parameter">保留的显示参数</param>
    /// <param name="rgba">保留的颜色值</param>
    static void Log(int op,IntPtr text,float x,float y,float w,float h,float parameter,uint rgba)
    {
        try
        {
            string message=Marshal.PtrToStringUTF8(text);
            if (op>=3 && op<=6)
            {
                if (op==4 || GardenTransport.Closing) Console.Error.WriteLine(message);
                GardenTransport.Post(true,new JArray("log",op,message));
            }
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); }
    }

#if UNITY_ANDROID
    /// <summary>
    /// 由安卓私有服务调用，仅在服务进程内初始化战斗运行时
    /// </summary>
    /// <param name="env">当前线程的JNI环境指针</param>
    /// <param name="service">安卓服务实例</param>
    /// <param name="port">本机监听端口</param>
    /// <param name="high">会话令牌高位</param>
    /// <param name="low">会话令牌低位</param>
    /// <returns>服务端退出码，零表示正常结束</returns>
    [UnmanagedCallersOnly(EntryPoint="Java_dev_ha_garden_network_GardenService_run")]
    public static int AndroidRun(IntPtr env,IntPtr service,int port,ulong high,ulong low)
        => Run(port,high.ToString("x16")+low.ToString("x16"));
#else
    /// <summary>
    /// 从父进程环境读取一次性凭据并建立本机连接
    /// </summary>
    /// <param name="args">启动参数，首项为本机监听端口</param>
    /// <returns>服务端退出码，零表示正常结束</returns>
    static int Main(string[] args) => Run(int.Parse(args[0]),Environment.GetEnvironmentVariable("GARDEN_TOKEN"));

#endif
    /// <summary>
    /// 确认模组清单后启动服务端解释器，连接终止时先派发离开事件再关闭存档
    /// </summary>
    /// <param name="port">客户端监听的本机端口</param>
    /// <param name="token">本次连接的一次性令牌</param>
    /// <returns>零表示正常结束，一表示运行异常，二表示初始化失败，三表示帧处理失败</returns>
    internal static int Run(int port,string token)
    {
        bool started=false;
        try
        {
            if (string.IsNullOrEmpty(token)) throw new InvalidOperationException("未指定会话");
            using var socket=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
            socket.Connect(IPAddress.Loopback,port);
            var hello=GardenTransport.Exchange(socket,new JObject { ["token"]=token });
            if ((int)hello["protocol"]!=1) throw new InvalidDataException("协议不匹配");
            var cfg=GardenTransport.Exchange(socket,new JObject { ["protocol"]=1 });
            string root=(string)cfg["root"], data=(string)cfg["data"];
#if UNITY_ANDROID
            string runtime=Path.Combine(root,"Runtime","android-arm64");
#else
            string runtime=Path.Combine(root,"Runtime","win-x64");
            NativeLibrary.Load(Path.Combine(runtime,"python313.dll"));
            NativeLibrary.Load(Path.Combine((string)cfg["plugins"],"sqlite3.dll"));
            NativeLibrary.Load(Path.Combine((string)cfg["plugins"],"GardenNative.dll"));
            NativeLibrary.Load(Path.Combine((string)cfg["plugins"],"GardenApi.dll"));
#endif
            GardenTransport.Level=(string)cfg["levelId"] ?? "level:morning";
            GardenRun.Day=(int)cfg["day"];
            GardenRun.Deck=cfg["deck"].ToObject<string[]>();
            GardenTransport.Mobile=(bool)cfg["mobile"];
            GardenTransport.Version=(string)cfg["version"];
            GardenStore.Open(data);
            GardenEntities.Prepare(Path.Combine(root,"Packs"),Path.Combine(data,"Mods"));
            string scripts=GardenEntities.StageScripts(root,true);
            var local=GardenEntities.CatalogIdentity();
            if (!JToken.DeepEquals(local,GardenTransport.Exchange(socket,local)))
                throw new InvalidDataException("双端模组或实体编号不一致");
            GardenTransport.Attach(socket,true,(bool?)cfg["console"]==true);
            started=true;
            if (garden_start_typed(log,Path.Combine(runtime,"stdlib.zip"),scripts,GardenEntities.Callback)==0)
                return 2;
            var clock=Stopwatch.StartNew();
            double previous=0;
            while (!GardenTransport.Closing)
            {
                double now=clock.Elapsed.TotalSeconds;
                if (garden_frame((float)Math.Min(.25,now-previous),0,0,0)==0) return 3;
                previous=now;
                Thread.Sleep(5);
            }
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
        finally
        {
            GardenTransport.Close();
            if (started) { garden_frame(0,0,0,-1); garden_stop(); }
            GardenEntities.Clear();
            GardenStore.Close();
            GardenEntities.ReleaseScripts();
        }
    }
}
