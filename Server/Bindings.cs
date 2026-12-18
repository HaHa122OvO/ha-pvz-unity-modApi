using System;

// 共享宿主中的 Unity 编辑器标记和日志适配
namespace AOT
{
    sealed class MonoPInvokeCallbackAttribute : Attribute
    {
        /// <summary>保留共享回调签名，服务进程由 .NET 负责导出委托</summary>
        public MonoPInvokeCallbackAttribute(Type callback) {}
    }
}
namespace UnityEngine
{
    static class Debug
    {
        /// <summary>记录未处理的宿主异常</summary>
        public static void LogException(Exception error) => Console.Error.WriteLine(error);
        /// <summary>将配置警告写入服务进程日志</summary>
        public static void LogWarning(string message) => Console.Error.WriteLine(message);
    }
}
static class GardenScreen
{
    internal delegate void Painter(int op,string text,float x,float y,float w,float h,float parameter,uint color);
    /// <summary>禁止从战斗服务直接调用画布</summary>
    internal static void Feedback(string action,string name) => throw new InvalidOperationException("服务端不可操作界面");
}
