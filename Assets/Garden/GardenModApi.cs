using System;
using System.IO;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// 通过 CPython 的 C API 给当前解释器注册 _unity.Call，不需要重新加载编辑器已占用的 DLL
internal static class GardenModApi
{
    /// <summary>定义仅接收一个 Python 对象的原生扩展方法</summary>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    delegate IntPtr Call(IntPtr module, IntPtr arg);
    [StructLayout(LayoutKind.Sequential)]
    struct Method { public IntPtr name, function; public int flags; public IntPtr doc; }
    /// <summary>查找或创建当前解释器中的模块并返回借用引用</summary>
    [DllImport(Python, CallingConvention=CallingConvention.Cdecl)] static extern IntPtr PyImport_AddModule(string name);
    /// <summary>把以空项结尾的 C 函数表注册到 Python 模块</summary>
    [DllImport(Python, CallingConvention=CallingConvention.Cdecl)] static extern int PyModule_AddFunctions(IntPtr module, IntPtr methods);
    /// <summary>获取 Python 字符串的 UTF-8 缓冲区，调用方不释放该指针</summary>
    [DllImport(Python, CallingConvention=CallingConvention.Cdecl)] static extern IntPtr PyUnicode_AsUTF8(IntPtr value);
    /// <summary>将 UTF-8 返回值复制为由解释器管理的新字符串</summary>
    [DllImport(Python, CallingConvention=CallingConvention.Cdecl)] static extern IntPtr PyUnicode_FromString([MarshalAs(UnmanagedType.LPUTF8Str)] string text);
    static readonly Call callback = Invoke;
    static IntPtr table, methodName;
    static int thread;
#if UNITY_ANDROID && !UNITY_EDITOR
    const string Python = "python3.14";
#else
    const string Python = "python313";
#endif

    /// <summary>仅服务端工作线程可在主线程之外访问战斗接口</summary>
    [DllImport("GardenNative", CallingConvention=CallingConvention.Cdecl)]
    static extern int garden_server_thread();
    internal static bool Server => thread != Environment.CurrentManagedThreadId && garden_server_thread() != 0;


    /// <summary>给当前解释器注册 C 函数，函数表需要在解释器存活期间保持固定地址</summary>
    internal static void Bind()
    {
        thread = Environment.CurrentManagedThreadId;
        if (table == IntPtr.Zero)
        {
            // CPython 保留方法表指针，直到解释器退出，表尾需要全零项
            int size = Marshal.SizeOf<Method>();
            table = Marshal.AllocHGlobal(size * 2);
            methodName = Marshal.StringToHGlobalAnsi("Call");
            Marshal.StructureToPtr(new Method { name=methodName, function=Marshal.GetFunctionPointerForDelegate(callback), flags=8 }, table, false);
            Marshal.StructureToPtr(default(Method), table + size, false);
            AppDomain.CurrentDomain.DomainUnload += (_, __) => {
                Marshal.FreeHGlobal(table);
                Marshal.FreeHGlobal(methodName);
            };
        }
        var module = PyImport_AddModule("_unity");
        if (module == IntPtr.Zero || PyModule_AddFunctions(module,table) != 0)
            throw new InvalidOperationException("无法注册模组组件接口");
    }

    /// <summary>解析唯一的 JSON 值，保留日期形式的字符串，拒绝尾随内容</summary>
    internal static JToken Parse(string text)
    {
        using (var input = new JsonTextReader(new StringReader(text)) { DateParseHandling=DateParseHandling.None })
        {
            var token = JToken.ReadFrom(input);
            if (input.Read()) throw new JsonException("JSON 尾部有额外内容");
            return token;
        }
    }

    /// <summary>通过 CPython C API 交换 UTF-8 JSON，校验调用线程，异常返回给脚本</summary>
    [AOT.MonoPInvokeCallback(typeof(Call))]
    static IntPtr Invoke(IntPtr module, IntPtr arg)
    {
        try
        {
            bool worker = thread != Environment.CurrentManagedThreadId;
            if (worker && !Server) return PyUnicode_FromString("!仅允许引擎线程调用");
            IntPtr text = PyUnicode_AsUTF8(arg);
            if (text == IntPtr.Zero) return IntPtr.Zero;
            var request = (JArray)Parse(Marshal.PtrToStringUTF8(text));
            string op = (string)request[0];
            if (worker && (op=="Audio" || op=="Draw" || op=="TextBoard" || op=="GetClipboardContent" ||
                op=="SetClipboardContent" || op=="GetFps" || op=="GetEngineVersion" ||
                op=="GetConfigData" || op=="SetConfigData" || op=="BoardFeedback"))
                return PyUnicode_FromString("!客户端接口只能在 Unity 主线程调用");
            var result = GardenEntities.ModCall(op, (JArray)request[1]);
            return PyUnicode_FromString(result?.ToString(Formatting.None) ?? "null");
        }
        catch (Exception e) { return PyUnicode_FromString("!" + e.Message); }
    }
}
