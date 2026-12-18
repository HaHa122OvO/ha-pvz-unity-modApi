using System;
using System.Runtime.InteropServices;
using System.Text;

internal static class GardenFilePicker
{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    sealed class OpenFile
    {
        public int size = Marshal.SizeOf(typeof(OpenFile));
        public IntPtr owner, instance;
        public string filter = "Mod ZIP\0*.zip\0\0";
        public IntPtr custom;
        public int maxCustom, index = 1;
        public StringBuilder path = new StringBuilder(32768);
        public int maxPath = 32768;
        public IntPtr fileTitle;
        public int maxTitle;
        public string directory, title = "载入 Mod ZIP";
        public int flags = 0x1808;
        public short offset, extension;
        public string defaultExtension = "zip";
        public IntPtr data, hook, template, reserved;
        public int reservedSize, flagsEx;
    }

    /// <summary>
    /// 打开 Windows 文件选择对话框，将用户选中的路径写回请求缓冲区
    /// </summary>
    /// <param name="request">包含筛选条件和路径缓冲区的对话框请求</param>
    /// <returns>用户是否选定了文件</returns>
    [DllImport("comdlg32.dll", CharSet = CharSet.Unicode)]
    static extern bool GetOpenFileName([In, Out] OpenFile request);
#endif

    /// <summary>
    /// 选择本地模组 ZIP，取消或当前平台不支持时不返回路径
    /// </summary>
    /// <returns>选中的模组文件路径，取消或平台不支持时返回空路径</returns>
    internal static string Pick()
    {
#if UNITY_EDITOR
        return UnityEditor.EditorUtility.OpenFilePanel("载入 Mod ZIP", "", "zip");
#elif UNITY_STANDALONE_WIN
        var request = new OpenFile();
        return GetOpenFileName(request) ? request.path.ToString() : null;
#else
        return null;
#endif
    }
}
