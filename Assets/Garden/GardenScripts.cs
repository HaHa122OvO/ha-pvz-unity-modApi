using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    static string staged;

    /// <summary>
    /// 复制公共脚本和本端模块，跳过目录链接与对端代码
    /// </summary>
    /// <param name="source">待复制的脚本目录</param>
    /// <param name="dest">当前端的临时目标目录</param>
    /// <param name="other">需要排除的对端模块名</param>
    static void CopySide(string source,string dest,string other)
    {
        Directory.CreateDirectory(dest);
        foreach (var entry in new DirectoryInfo(source).EnumerateFileSystemInfos())
        {
            if ((entry.Attributes & FileAttributes.ReparsePoint)!=0 ||
                entry.Name.Equals(other,StringComparison.OrdinalIgnoreCase) ||
                entry.Name.Equals(other+".py",StringComparison.OrdinalIgnoreCase)) continue;
            string target=Path.Combine(dest,entry.Name);
            if (entry is DirectoryInfo sub) CopySide(sub.FullName,target,other);
            else if (entry.Extension==".py") File.Copy(entry.FullName,target);
        }
    }

    /// <summary>
    /// 为独立解释器创建临时模块目录，原始包路径只用来读取数据和资源
    /// </summary>
    /// <param name="root">运行时资源根目录</param>
    /// <param name="server">是否为服务端准备脚本</param>
    /// <returns>当前端解释器使用的临时脚本目录</returns>
    internal static string StageScripts(string root,bool server)
    {
        if (staged!=null) throw new InvalidOperationException("脚本目录尚未释放");
        staged=Path.Combine(Path.GetTempPath(),"Garden-"+Guid.NewGuid().ToString("N"));
        string scripts=Path.Combine(staged,"scripts"), other=server ? "client" : "server";
        CopySide(Path.Combine(root,"Scripts"),scripts,other);
        File.WriteAllText(Path.Combine(scripts,"_garden_side.py"),server ? "SIDE='Server'" : "SIDE='Client'");
        foreach (var mod in mods)
            if (Directory.Exists((string)mod["behaviorPack"])) CopySide((string)mod["behaviorPack"],Path.Combine(staged,"packs",(string)mod["namespace"]),other);
        return scripts;
    }

    /// <summary>
    /// 退出解释器后仅清理本次运行创建的临时目录
    /// </summary>
    internal static void ReleaseScripts()
    {
        string path=staged;
        staged=null;
        if (path==null || !Directory.Exists(path)) return;
        try { Directory.Delete(path,true); }
        catch (IOException ex) { UnityEngine.Debug.LogWarning(ex.Message); }
        catch (UnauthorizedAccessException ex) { UnityEngine.Debug.LogWarning(ex.Message); }
    }

    /// <summary>
    /// 按实际加载顺序比较模组和编号映射，任一端回退时拒绝错配
    /// </summary>
    /// <returns>包含模组顺序、实体编号映射和效果名称的握手数据</returns>
    internal static JObject CatalogIdentity() => new JObject {
        ["effects"]=new JArray(effects.Keys.OrderBy(name=>name,StringComparer.Ordinal)),
        ["packs"]=new JArray(mods.Select(m=>(string)m["namespace"])),
        ["entities"]=new JArray(identifiers.OrderBy(p=>p.Key).Select(p=>p.Value)) };
}
