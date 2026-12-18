#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

internal static class GardenAndroid
{
    /// <summary>
    /// 通过显式 Intent 启动私有服务，只传入握手所需的端口和令牌
    /// </summary>
    /// <param name="port">本机监听端口</param>
    /// <param name="token">本次连接使用的一次性令牌</param>
    internal static void Launch(int port,string token)
    {
        using (var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity=player.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var intent=new AndroidJavaObject("android.content.Intent"))
        {
            intent.Call<AndroidJavaObject>("setClassName",activity.Call<string>("getPackageName"),
                "dev.ha.garden.network.GardenService").Dispose();
            intent.Call<AndroidJavaObject>("putExtra","port",port).Dispose();
            intent.Call<AndroidJavaObject>("putExtra","token",token).Dispose();
            using (var service=activity.Call<AndroidJavaObject>("startService",intent))
                if (service==null) throw new InvalidOperationException("无法启动独立战斗服务");
        }
    }

    /// <summary>
    /// 从应用包读取脚本、内置模组和 ARM64 标准库，解压到应用私有代码缓存
    /// </summary>
    /// <returns>解压后的运行时资源根目录</returns>
    internal static string Prepare()
    {
        string cache;
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var code = activity.Call<AndroidJavaObject>("getCodeCacheDir"))
            cache = code.Call<string>("getAbsolutePath");
        string path = Path.Combine(cache, "Garden-" + Application.buildGUID);
        string ready = Path.Combine(path, ".ready");
        if (File.Exists(ready) && File.Exists(Path.Combine(path,"Scripts","boot.py"))) return path;
        Directory.CreateDirectory(path);
        using (var apk = ZipFile.OpenRead(Application.dataPath))
        {
            foreach (var entry in apk.Entries)
            {
                string name = entry.FullName;
                if (entry.Name.Length == 0 ||
                    !(name.StartsWith("assets/Scripts/",StringComparison.Ordinal) ||
                      name.StartsWith("assets/Packs/",StringComparison.Ordinal) ||
                      name.StartsWith("assets/Runtime/android-arm64/",StringComparison.Ordinal))) continue;
                Extract(entry, path, name.Substring(7));
            }
        }
        string runtime = Path.Combine(path,"Runtime","android-arm64");
        using (var modules = ZipFile.OpenRead(Path.Combine(runtime,"modules.zip")))
            foreach (var entry in modules.Entries)
                if (entry.Name.EndsWith(".so",StringComparison.Ordinal)) Extract(entry,runtime,entry.Name);
        if (!File.Exists(Path.Combine(path,"Scripts","boot.py")) || !File.Exists(Path.Combine(runtime,"stdlib.zip")))
            throw new InvalidDataException("应用包缺少 Python 运行时");
        File.WriteAllText(ready,Application.buildGUID);
        return path;
    }

    /// <summary>
    /// 只允许应用包条目写入当前版本的缓存目录
    /// </summary>
    /// <param name="entry">要解压的归档条目</param>
    /// <param name="root">当前版本的缓存根目录</param>
    /// <param name="relative">相对缓存根目录的目标路径</param>
    static void Extract(ZipArchiveEntry entry, string root, string relative)
    {
        string file = Path.GetFullPath(Path.Combine(root, relative));
        if (!file.StartsWith(root + Path.DirectorySeparatorChar,StringComparison.Ordinal))
            throw new InvalidDataException(relative);
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        using (var input = entry.Open())
        using (var output = File.Create(file)) input.CopyTo(output);
    }
}
#endif
