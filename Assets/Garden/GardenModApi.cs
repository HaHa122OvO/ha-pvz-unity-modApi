using System;
using System.IO;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// 注册当前进程可用的原生模块，处理 C 与 C# 之间的参数转换
/// </summary>
internal static class GardenModApi
{
    /// <summary>
    /// 在当前解释器中安装本端的原生函数表
    /// </summary>
    /// <param name="callback">由宿主保持存活的对象转换与方法调用回调</param>
    /// <param name="side">零为客户端，一为服务端，二为离线双端测试</param>
    /// <returns>成功返回零，注册失败返回负一</returns>
    [DllImport("GardenApi", CallingConvention = CallingConvention.Cdecl)]
    static extern int pvz_bind(GardenValues.HostCall callback, int side);

    /// <summary>
    /// 当前进程是否为独立服务端
    /// </summary>
    internal static bool Server => GardenTransport.Server;

    /// <summary>
    /// 在导入模组和脚本接口之前注册本端原生模块
    /// </summary>
    internal static void Bind()
    {
        int side = Server ? 1 : 0;
#if GARDEN_FIXTURE
        if (!GardenTransport.Connected) side = 2;
#endif
        if (pvz_bind(GardenValues.Callback, side) != 0)
            throw new InvalidOperationException("无法注册原生模组接口");
    }

    /// <summary>
    /// 解析一个完整的 JSON 值并保留日期形式的字符串
    /// </summary>
    /// <param name="text">原始 JSON 文本</param>
    /// <returns>解析后的值</returns>
    internal static JToken Parse(string text)
    {
        using (var input = new JsonTextReader(new StringReader(text)) { DateParseHandling = DateParseHandling.None })
        {
            var token = JToken.ReadFrom(input);
            if (input.Read()) throw new JsonException("JSON 尾部有额外内容");
            return token;
        }
    }

    /// <summary>
    /// 读取当前模组对应端的配置，禁止绝对路径、目录回退和符号链接
    /// </summary>
    /// <param name="folder">当前模组的根目录</param>
    /// <param name="path">相对配置目录的文件名，可省略扩展名</param>
    /// <param name="client">客户端使用资源包，服务端使用行为包</param>
    /// <returns>配置对象，无效路径或读取失败时返回空对象</returns>
    static JObject GetModConfigJson(string folder, string path, bool client)
    {
        if (string.IsNullOrWhiteSpace(path) || path.Contains(":") || path.Contains("\0"))
            return new JObject();
        try
        {
            string relative = path.Replace('\\', '/');
            if (relative.EndsWith("/") || relative.EndsWith(".")) return new JObject();
            if (!Path.HasExtension(relative)) relative += ".json";
            if (!relative.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) return new JObject();
            string current = folder;
            string prefix = client ? "resource_pack/modconfigs/" : "behavior_pack/modconfigs/";
            foreach (var part in (prefix + relative).Split('/'))
            {
                if (part == "" || part == "." || part == ".." || part.EndsWith(" ") || part.EndsWith("."))
                    return new JObject();
                current = Path.Combine(current, part);
                if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return new JObject();
            }
            return Parse(File.ReadAllText(current, new System.Text.UTF8Encoding(false, true))) as JObject ?? new JObject();
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
            error is JsonException || error is ArgumentException || error is NotSupportedException)
        {
            return new JObject();
        }
    }

    /// <summary>
    /// 根据原生方法表指定的操作和位置参数调用宿主组件
    /// </summary>
    /// <param name="op">原生方法表中登记的操作名</param>
    /// <param name="args">由解释器对象直接转换得到的位置参数</param>
    /// <returns>组件执行结果，无返回值时为空引用</returns>
    internal static JToken Invoke(string op, JArray args)
    {
        if (Server && (op=="Audio" || op=="Draw" || op=="TextBoard" || op=="GetClipboardContent" ||
            op=="SetClipboardContent" || op=="GetFps" || op=="GetEngineVersion" ||
            op=="GetConfigData" || op=="SetConfigData" || op=="BoardFeedback"))
            throw new InvalidOperationException("客户端接口只能在 Unity 主线程调用");
        if (op == "GetModConfigJson")
            return GetModConfigJson((string)args[0], (string)args[1], (bool)args[2]);
        return GardenEntities.ModCall(op, args);
    }
}
