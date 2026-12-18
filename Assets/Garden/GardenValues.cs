using System;
using System.Runtime.InteropServices;
using System.Text;
using Newtonsoft.Json.Linq;

/// <summary>
/// 在持有解释器锁的同步调用中转换 Python 对象和宿主数据，不跨帧保存对象指针
/// </summary>
internal static class GardenValues
{
    enum Kind { Null, Boolean, Integer, UnsignedInteger, Real, Text, Array, Map }
    const int MaxDepth = 64;

    /// <summary>
    /// 读取原生方法参数，或在事件回调期间将托管句柄指向的数据交给解释器
    /// </summary>
    /// <param name="method">方法名的 UTF-8 地址，为空时表示正在转换事件参数</param>
    /// <param name="data">参数元组的借用引用或当前事件的托管句柄</param>
    /// <returns>交给解释器的新引用，异常时返回空指针</returns>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate IntPtr HostCall(IntPtr method, IntPtr data);
    internal static readonly HostCall Callback = Invoke;

    /// <summary>
    /// 获取借用对象的类型及对应数值或文本内容
    /// </summary>
    /// <param name="obj">对象的借用引用</param>
    /// <param name="number">整数位模式、容器长度或文本字节数</param>
    /// <param name="real">浮点数值</param>
    /// <param name="text">解释器持有的 UTF-8 文本地址</param>
    /// <returns>对象类型，转换失败时返回负一</returns>
    [DllImport("GardenApi", CallingConvention = CallingConvention.Cdecl)]
    static extern int pvz_read(IntPtr obj, out long number, out double real, out IntPtr text);

    /// <summary>
    /// 读取列表、元组或字典中的下一项
    /// </summary>
    /// <param name="obj">源容器</param>
    /// <param name="cursor">从零开始并由解释器更新的游标</param>
    /// <param name="key">字典键的借用引用，序列返回空指针</param>
    /// <returns>当前值的借用引用，读取失败时返回空指针</returns>
    [DllImport("GardenApi", CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr pvz_next(IntPtr obj, ref long cursor, out IntPtr key);

    /// <summary>
    /// 由解释器创建一个标量或空容器
    /// </summary>
    /// <param name="kind">目标类型</param>
    /// <param name="number">整数位模式或文本字节数</param>
    /// <param name="real">浮点数值</param>
    /// <param name="text">按指定长度复制的 UTF-8 文本</param>
    /// <returns>解释器对象的新引用，分配失败时返回空指针</returns>
    [DllImport("GardenApi", CallingConvention = CallingConvention.Cdecl)]
    static extern IntPtr pvz_new(Kind kind, long number = 0, double real = 0, byte[] text = null);

    /// <summary>
    /// 将子项写入解释器容器并移交子项引用的所有权
    /// </summary>
    /// <param name="obj">目标列表或字典</param>
    /// <param name="key">字典键的 UTF-8 字节，列表传空引用</param>
    /// <param name="size">键名的字节数</param>
    /// <param name="value">交给原生层释放的子项新引用</param>
    /// <returns>成功返回零，失败返回负一</returns>
    [DllImport("GardenApi", CallingConvention = CallingConvention.Cdecl)]
    static extern int pvz_put(IntPtr obj, byte[] key, int size, IntPtr value);

    /// <summary>
    /// 释放构造失败的解释器对象
    /// </summary>
    /// <param name="obj">尚未交付给调用方的新引用</param>
    [DllImport("GardenApi", CallingConvention = CallingConvention.Cdecl)]
    static extern void pvz_release(IntPtr obj);

    /// <summary>
    /// 在原生回调边界将托管异常转换为 Python 异常
    /// </summary>
    /// <param name="message">提供给模组的错误消息</param>
    [DllImport("GardenApi", CallingConvention = CallingConvention.Cdecl)]
    static extern void pvz_error([MarshalAs(UnmanagedType.LPUTF8Str)] string message);

    /// <summary>
    /// 读取 Python 值并构造独立的宿主参数，递归深度限制同时阻止循环引用
    /// </summary>
    /// <param name="obj">当前参数的借用引用</param>
    /// <param name="depth">当前嵌套层数</param>
    /// <returns>宿主标量、数组或对象</returns>
    static JToken Read(IntPtr obj, int depth = 0)
    {
        if (depth > MaxDepth) throw new ArgumentException("参数嵌套过深或存在循环引用");
        var kind = (Kind)pvz_read(obj, out long number, out double real, out IntPtr text);
        switch (kind)
        {
            case Kind.Null: return JValue.CreateNull();
            case Kind.Boolean: return new JValue(number != 0);
            case Kind.Integer: return new JValue(number);
            case Kind.UnsignedInteger: return new JValue(unchecked((ulong)number));
            case Kind.Real: return new JValue(real);
            case Kind.Text: return new JValue(Marshal.PtrToStringUTF8(text, checked((int)number)));
            case Kind.Array:
            case Kind.Map:
                JContainer container = kind == Kind.Map ? (JContainer)new JObject() : new JArray();
                long cursor = 0;
                for (long i = 0; i < number; i++)
                {
                    var item = pvz_next(obj, ref cursor, out IntPtr key);
                    if (item == IntPtr.Zero) throw new ArgumentException("无法读取容器成员");
                    if (container is JObject map) map.Add((string)Read(key, depth + 1), Read(item, depth + 1));
                    else container.Add(Read(item, depth + 1));
                }
                return container;
            default: throw new ArgumentException("不支持的脚本参数类型");
        }
    }

    /// <summary>
    /// 按宿主值的实际类型创建解释器对象，失败时释放已创建的子项
    /// </summary>
    /// <param name="value">宿主结果或事件参数</param>
    /// <param name="depth">当前嵌套层数</param>
    /// <returns>交给调用方的 Python 新引用</returns>
    static IntPtr Write(JToken value, int depth = 0)
    {
        if (depth > MaxDepth) throw new ArgumentException("返回值嵌套过深");
        if (value == null || value.Type == JTokenType.Null || (value is JValue scalar && scalar.Value == null)) return pvz_new(Kind.Null);
        switch (value.Type)
        {
            case JTokenType.Boolean: return pvz_new(Kind.Boolean, (bool)value ? 1 : 0);
            case JTokenType.Integer:
                if (((JValue)value).Value is ulong unsigned)
                    return pvz_new(Kind.UnsignedInteger, unchecked((long)unsigned));
                return pvz_new(Kind.Integer, (long)value);
            case JTokenType.Float: return pvz_new(Kind.Real, real: (double)value);
            case JTokenType.String:
                var bytes = Encoding.UTF8.GetBytes((string)value);
                return pvz_new(Kind.Text, bytes.Length, text: bytes);
            case JTokenType.Array:
            case JTokenType.Object:
                IntPtr result = pvz_new(value is JObject ? Kind.Map : Kind.Array);
                if (result == IntPtr.Zero) throw new OutOfMemoryException();
                try
                {
                    foreach (var child in value.Children())
                    {
                        var property = child as JProperty;
                        byte[] key = property == null ? null : Encoding.UTF8.GetBytes(property.Name);
                        var item = Write(property?.Value ?? child, depth + 1);
                        if (item == IntPtr.Zero || pvz_put(result, key, key?.Length ?? 0, item) != 0)
                            throw new InvalidOperationException("无法写入脚本容器");
                    }
                    return result;
                }
                catch { pvz_release(result); throw; }
            default: throw new ArgumentException("不支持的宿主返回类型 " + value.Type);
        }
    }

    /// <summary>
    /// 执行同步调用并拦截托管异常，避免异常越过原生边界
    /// </summary>
    /// <param name="method">原生方法名地址，转换事件参数时传空指针</param>
    /// <param name="data">当前调用的参数元组或事件句柄</param>
    /// <returns>解释器结果的新引用，失败时返回空指针并设置异常</returns>
    [AOT.MonoPInvokeCallback(typeof(HostCall))]
    static IntPtr Invoke(IntPtr method, IntPtr data)
    {
        try
        {
            if (method == IntPtr.Zero)
                return Write(data == IntPtr.Zero ? null : (JToken)GCHandle.FromIntPtr(data).Target);
            var args = (JArray)Read(data);
            return Write(GardenModApi.Invoke(Marshal.PtrToStringUTF8(method), args));
        }
        catch (Exception error)
        {
            pvz_error(error.Message);
            return IntPtr.Zero;
        }
    }
}
