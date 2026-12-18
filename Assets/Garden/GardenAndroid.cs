#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

internal static class GardenAndroid
{
    /// <summary>从应用包读取脚本、内置模组和 ARM64 标准库，解压到应用私有代码缓存</summary>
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

    /// <summary>只允许应用包条目写入当前版本的缓存目录</summary>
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
