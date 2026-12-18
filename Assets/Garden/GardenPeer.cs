using System;
using System.IO;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Newtonsoft.Json.Linq;

// Unity 只持有客户端和本次启动的子进程句柄
internal static class GardenPeer
{
#if !UNITY_ANDROID || UNITY_EDITOR
    static Process child;

    /// <summary>
    /// 在编辑器中增量编译独立服务端，发行版直接使用随包提供的宿主
    /// </summary>
    /// <param name="root">游戏运行时资源根目录</param>
    /// <param name="port">客户端监听端口</param>
    /// <param name="token">本次会话的一次性令牌</param>
    static void Launch(string root,int port,string token)
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        string host=Path.Combine(root,"Server","GardenServer.exe");
#else
        string dir=Path.GetFullPath(Path.Combine(root,"..","..","Server"));
        string host=Path.Combine(dir,"bin","Release","net8.0","GardenServer.exe");
#if UNITY_EDITOR_WIN
        string assembly=Path.ChangeExtension(host,"dll");
        DateTime built=File.GetLastWriteTimeUtc(assembly);
        if (!File.Exists(host) || File.GetLastWriteTimeUtc(Path.Combine(dir,"GardenServer.csproj"))>built ||
            Array.Exists(Directory.GetFiles(dir,"*.cs"),p=>File.GetLastWriteTimeUtc(p)>built) ||
            Array.Exists(Directory.GetFiles(Path.Combine(root,"..","Garden"),"*.cs"),p=>File.GetLastWriteTimeUtc(p)>built))
        using (var build=Process.Start(new ProcessStartInfo("dotnet","build GardenServer.csproj -c Release --nologo")
            { WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true }))
        {
            string output=build.StandardOutput.ReadToEnd();
            build.WaitForExit();
            if (build.ExitCode!=0) throw new InvalidOperationException(output);
        }
#endif
#endif
        var info=new ProcessStartInfo(host,port.ToString()) { UseShellExecute=false,CreateNoWindow=true,
            WorkingDirectory=Path.GetDirectoryName(host), RedirectStandardError=true };
        info.EnvironmentVariables["GARDEN_TOKEN"]=token;
        child=Process.Start(info);
        child.ErrorDataReceived+=(_,e)=> { if (!string.IsNullOrEmpty(e.Data)) Console.Error.WriteLine(e.Data); };
        child.BeginErrorReadLine();
    }
#endif

    /// <summary>
    /// 监听随机回环端口，验证一次性令牌后才传输目录、关卡和卡组
    /// </summary>
    /// <param name="root">运行时资源根目录</param>
    /// <param name="data">存档和用户模组根目录</param>
    /// <param name="version">传给服务端的游戏版本号</param>
    /// <param name="console">是否允许本次本机调试会话执行控制台命令</param>
    /// <returns>当前客户端解释器的脚本目录</returns>
    internal static string Start(string root,string data,string version,bool console=false)
    {
        string scripts=GardenEntities.StageScripts(root,false);
        if (GardenTransport.Guest) return scripts;
        if (GardenTransport.Room!=null)
        {
            GardenTransport.Room.Begin(GardenRun.Day,GardenLan.Catalog());
            GardenTransport.Level=GardenTransport.Room.Level;
        }
        var listener=new TcpListener(IPAddress.Loopback,0);
        try
        {
            listener.Start(1);
            int port=((IPEndPoint)listener.LocalEndpoint).Port;
            string token=Guid.NewGuid().ToString("N");
#if UNITY_ANDROID && !UNITY_EDITOR
            GardenAndroid.Launch(port,token);
            bool mobile=true;
#else
            Launch(root,port,token);
            bool mobile=false;
#endif
            var clock=Stopwatch.StartNew();
            while (!listener.Pending())
            {
#if !UNITY_ANDROID || UNITY_EDITOR
                if (child.HasExited) throw new IOException("战斗进程退出 "+child.ExitCode);
#endif
                if (clock.ElapsedMilliseconds>60000) throw new TimeoutException("战斗进程未连接");
                Thread.Sleep(10);
            }
            var socket=listener.AcceptSocket();
            try
            {
                if ((string)GardenTransport.Exchange(socket,new JObject { ["protocol"]=1 })["token"]!=token)
                    throw new InvalidDataException("无效战斗会话");
                var ack=GardenTransport.Exchange(socket,new JObject {
                    ["root"]=root, ["data"]=data, ["day"]=GardenRun.Day, ["deck"]=new JArray(GardenRun.Deck),
                    ["plugins"]=Path.GetFullPath(Path.Combine(root,"..","Plugins","x86_64")),
                    ["levelId"]=GardenTransport.Level, ["version"]=version, ["mobile"]=mobile, ["console"]=console });
                var local=GardenEntities.CatalogIdentity();
                if ((int)ack["protocol"]!=1 || !JToken.DeepEquals(local,GardenTransport.Exchange(socket,local)))
                    throw new InvalidDataException("双端模组或实体编号不一致");
                GardenTransport.Attach(socket,false,console);
            }
            catch { socket.Dispose(); throw; }
            return scripts;
        }
        catch { Stop(); throw; }
        finally { listener.Stop(); }
    }

    /// <summary>
    /// 请求有序退出，服务端异常阻塞时仅终止本次启动的进程
    /// </summary>
    internal static void Stop()
    {
        GardenTransport.Room?.End();
        try { if (GardenTransport.Connected) GardenTransport.Post(false,new JArray("quit")); }
        catch (IOException) {}
        catch (SocketException) {}
#if !UNITY_ANDROID || UNITY_EDITOR
        if (child!=null)
        {
            try
            {
                var clock=Stopwatch.StartNew();
                while (!child.WaitForExit(20) && clock.ElapsedMilliseconds<5000)
                {
                    if (!GardenTransport.Connected) break;
                    try { GardenTransport.Drain(false); }
                    catch (IOException) { break; }
                    catch (SocketException) { break; }
                }
                if (!child.WaitForExit(2000)) child.Kill();
            }
            catch (InvalidOperationException) {}
            finally { child.Dispose(); child=null; }
        }
#endif
        GardenTransport.Close();
        GardenEntities.ReleaseScripts();
    }
}
