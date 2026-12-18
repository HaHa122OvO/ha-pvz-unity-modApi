using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    // 只解压到新建的临时目录，完整校验后整目录移入 Mods，不覆盖已有模组
    /// <summary>
    /// 校验归档路径与容量，在临时目录验证模组后再安装到目标目录
    /// </summary>
    /// <param name="file">待安装的模组压缩包路径</param>
    /// <param name="packs">内置模组所在目录</param>
    /// <param name="extras">用户模组安装目录</param>
    /// <returns>安装成功的模组命名空间</returns>
    internal static string InstallZip(string file, string packs, string extras)
    {
        string temp = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(extras)), ".garden-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            using (var zip = ZipFile.OpenRead(file))
            {
                if (zip.Entries.Count > 4096) throw new InvalidDataException("压缩包文件太多");
                long left = 128L * 1024 * 1024;
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var buffer = new byte[65536];
                foreach (var entry in zip.Entries)
                {
                    string name = entry.FullName.Replace('\\','/');
                    bool folder = name.EndsWith("/",StringComparison.Ordinal);
                    if (folder) name = name.Substring(0, name.Length - 1);
                    if (name.Length > 200 || name.Split('/').Any(BadPart) || !names.Add(name) ||
                        ((entry.ExternalAttributes >> 16) & 0xf000) == 0xa000 || (entry.ExternalAttributes & 1024) != 0)
                        throw new InvalidDataException("压缩包中存在不安全或重复的路径");
                    string path = Path.GetFullPath(Path.Combine(temp, name));
                    if (!path.StartsWith(temp + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("文件路径越界");
                    if (folder) { Directory.CreateDirectory(path); continue; }
                    if (entry.Length > left || entry.Length > 32L * 1024 * 1024)
                        throw new InvalidDataException("压缩包解压后过大");
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    using (var input = entry.Open())
                    using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                    {
                        int n;
                        while ((n = input.Read(buffer,0,buffer.Length)) > 0)
                        {
                            if ((left -= n) < 0 || output.Length + n > entry.Length)
                                throw new InvalidDataException("解压长度异常");
                            output.Write(buffer,0,n);
                        }
                        if (output.Length != entry.Length) throw new InvalidDataException("压缩包不完整");
                    }
                }
            }
            string root = temp;
            if (!File.Exists(Path.Combine(root, "manifest.json")))
            {
                var children = Directory.GetDirectories(root);
                if (children.Length != 1 || Directory.GetFiles(root).Length != 0)
                    throw new InvalidDataException("需要包含一个模组目录");
                root = children[0];
            }
            string manifest = Path.Combine(root, "manifest.json");
            if (!File.Exists(manifest)) throw new InvalidDataException("缺少 manifest.json");
            string ns = Field(JObject.Parse(File.ReadAllText(manifest)), "namespace");
            if (ns.Length > 64 || BadPart(ns) || ns.Equals("core",StringComparison.OrdinalIgnoreCase) ||
                ns.Any(c => c != '_' && !char.IsLetterOrDigit(c)))
                throw new InvalidDataException("模组命名空间无效或已预留");
            string destination = Path.Combine(extras, ns);
            if (Directory.Exists(destination) || File.Exists(destination)) throw new InvalidDataException("已安装同名模组");
            var all = Directory.GetDirectories(extras).Where(d => File.Exists(Path.Combine(d,"manifest.json")))
                .Concat(new[]{root}).OrderBy(d => d == root ? destination : d, StringComparer.Ordinal).ToList();
            all.Insert(0, Path.Combine(packs,"core"));
            LoadPacks(all);
            Directory.Move(root, destination);
            return ns;
        }
        finally
        {
            if (Directory.Exists(temp)) Directory.Delete(temp,true);
            Prepare(packs,extras);
        }
    }

    /// <summary>
    /// 检查归档路径片段，拒绝设备名、尾随空格和非法字符
    /// </summary>
    /// <param name="name">待检查的单个路径片段</param>
    /// <returns>该片段是否含有禁止使用的名称或字符</returns>
    static bool BadPart(string name)
    {
        if (name.Length == 0 || name.EndsWith(".") || name.EndsWith(" ") ||
            name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains(":")) return true;
        string stem = name.Split('.')[0].TrimEnd().ToUpperInvariant();
        return stem == "CON" || stem == "AUX" || stem == "NUL" || stem == "PRN" ||
               (stem.Length == 4 && (stem.StartsWith("COM") || stem.StartsWith("LPT")) && char.IsDigit(stem[3]));
    }
}
