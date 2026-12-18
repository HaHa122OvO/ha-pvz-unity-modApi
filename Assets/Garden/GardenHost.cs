using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
public sealed partial class GardenHost : MonoBehaviour
{
    const float DesignWidth = 1067f;
    const float DesignHeight = 600f;

    /// <summary>
    /// 定义脚本提交图片、文本、音频或日志的原生回调
    /// </summary>
    /// <param name="operation">操作编号</param>
    /// <param name="utf8">以零结尾的 UTF-8 文本地址</param>
    /// <param name="x">画布横坐标</param>
    /// <param name="y">画布纵坐标</param>
    /// <param name="w">画布宽度</param>
    /// <param name="h">画布高度</param>
    /// <param name="parameter">图形旋转角度、字号或音量</param>
    /// <param name="rgba">控件颜色和透明度</param>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    delegate void Dispatch(int operation, IntPtr utf8, float x, float y, float w,
        float h, float parameter, uint rgba);

    /// <summary>
    /// 从指定路径加载解释器或原生桥接库，返回模块句柄
    /// </summary>
    /// <param name="path">动态库完整路径</param>
    /// <param name="file">保留参数，传入空指针</param>
    /// <param name="flags">动态库搜索与加载选项</param>
    /// <returns>动态库句柄，加载失败返回空指针</returns>
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr LoadLibraryExW(string path, IntPtr file, uint flags);

    /// <summary>
    /// 初始化嵌入式解释器并绑定绘制与实体命令回调
    /// </summary>
    /// <param name="callback">绘制、音频和日志回调</param>
    /// <param name="library">解释器标准库路径</param>
    /// <param name="scripts">脚本根目录</param>
    /// <param name="entityCall">数值实体命令回调</param>
    /// <returns>启动成功返回一，失败返回零</returns>
    [DllImport("GardenNative", CallingConvention = CallingConvention.Cdecl)]
    static extern int garden_start_typed(Dispatch callback,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string library,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string scripts,
        GardenEntities.EntityCall entityCall);

    /// <summary>
    /// 向解释器传递帧时间和输入，按键为负一时执行退出清理
    /// </summary>
    /// <param name="dt">本步经过的秒数</param>
    /// <param name="x">画布横坐标</param>
    /// <param name="y">画布纵坐标</param>
    /// <param name="key">输入按键编号，负一表示退出</param>
    /// <returns>当前帧是否处理成功</returns>
    [DllImport("GardenNative", CallingConvention = CallingConvention.Cdecl)]
    static extern int garden_frame(float dt, float x, float y, int key);

    /// <summary>
    /// 结束脚本运行并释放原生桥接层保存的引用
    /// </summary>
    [DllImport("GardenNative", CallingConvention = CallingConvention.Cdecl)]
    static extern void garden_stop();

    static GardenHost instance;
    static readonly Dispatch Callback = Receive;
    readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    readonly Dictionary<string, AudioClip> sounds = new Dictionary<string, AudioClip>();
    readonly List<Graphic> images = new List<Graphic>();
    readonly List<Graphic> labels = new List<Graphic>();
    RectTransform stage;
    AudioSource effects;
    AudioSource music;
    string musicName;
    Font font;
    GardenMenu menu;
    bool leaving;
    bool started;
    readonly Dictionary<string, Rect> regions = new Dictionary<string, Rect>();
    bool failed;
    int imageIndex;
    int labelIndex;
    int order;

    /// <summary>
    /// 创建画布和音源，按场景启动菜单或加载游戏模组
    /// </summary>
    void Start()
    {
        Application.targetFrameRate = 60;
        Application.runInBackground=true;
        StartLobby();
        GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        stage = new GameObject("Stage", typeof(RectTransform), typeof(RectMask2D))
            .GetComponent<RectTransform>();
        stage.SetParent(transform, false);
        stage.sizeDelta = new Vector2(DesignWidth, DesignHeight);
        font = Resources.Load<Font>("Garden/Display");
        effects = gameObject.AddComponent<AudioSource>();
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.volume = .18f;
        instance = this;
#if UNITY_ANDROID && !UNITY_EDITOR
        string root = GardenAndroid.Prepare();
#else
        string root = Application.streamingAssetsPath;
#endif
#if UNITY_EDITOR_WIN
        string sqlite = Path.Combine(Application.dataPath, "Plugins", "x86_64", "sqlite3.dll");
        if (LoadLibraryExW(sqlite, IntPtr.Zero, 8) == IntPtr.Zero)
        {
            Fail("无法加载 SQLite，错误码 " + Marshal.GetLastWin32Error());
            return;
        }
#endif
        string dataRoot = Application.persistentDataPath;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        // 游戏显示名和公司名变更后，已有 Windows 玩家仍使用原来的存档和模组目录
        string previous = Path.GetFullPath(Path.Combine(dataRoot, "..", "..", "DefaultCompany", "pvz"));
        if (File.Exists(Path.Combine(previous, "Garden.db3")) || Directory.Exists(Path.Combine(previous, "Mods")))
            dataRoot = previous;
#endif
        GardenStore.Open(dataRoot);
        GardenScreen.Init(Paint, root);
        string mods = Path.Combine(dataRoot, "Mods");
        if (gameObject.scene.name == "GardenMenu")
        {
            menu = new GardenMenu(Paint, root, mods);
            menu.JoinBattle=()=>ShowJoin(root);
            if (joinError!=null)
            {
                menu.Frame(0,0,false,false,Time.unscaledTime);
                ShowJoin(root);
            }
            return;
        }
        GardenScreen.OpenConsole = () => ShowConsole(root);
        GardenScreen.Navigate = day => { GardenRun.ChooseDay = day; leaving = true; };
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN || (UNITY_ANDROID && !UNITY_EDITOR)
#if UNITY_ANDROID && !UNITY_EDITOR
        string runtime = Path.Combine(root, "Runtime", "android-arm64");
#else
        string runtime = Path.Combine(root, "Runtime", "win-x64");
        // Load bundled CPython before the bridge resolves its import table
        if (LoadLibraryExW(Path.Combine(runtime, "python313.dll"), IntPtr.Zero, 8) == IntPtr.Zero)
        {
            Fail("CPython load failed, Win32 error " + Marshal.GetLastWin32Error());
            return;
        }
#if UNITY_EDITOR_WIN
        string plugin = Path.Combine(Application.dataPath, "Plugins", "x86_64", "GardenNative.dll");
        if (LoadLibraryExW(plugin, IntPtr.Zero, 8) == IntPtr.Zero ||
            LoadLibraryExW(Path.Combine(Path.GetDirectoryName(plugin), "GardenApi.dll"), IntPtr.Zero, 8) == IntPtr.Zero)
        {
            Fail("Garden native libraries failed to load, Win32 error " + Marshal.GetLastWin32Error());
            return;
        }
#endif
#endif
        Directory.CreateDirectory(mods);
        Debug.Log("Local Python mods: " + mods);
        try
        {
            GardenEntities.Prepare(Path.Combine(root, "Packs"), mods);
        }
        catch (Exception error)
        {
            GardenEntities.Clear();
            Fail(error.ToString());
            return;
        }
        try
        {
            GardenEntities.AudioCall = AudioCommand;
            GardenEntities.AudioUpdate = UpdateAudio;
            IndexSounds();
            if (pendingGuest!=null)
            {
                GardenTransport.GuestPort=joiningPort;
                GardenTransport.AttachGuest(pendingGuest,joiningPlayer,joiningLevel);
                pendingGuest=null;
            }
            string scripts=GardenPeer.Start(root,dataRoot,Application.version,GardenScreen.OpenConsole!=null);
            int ok = garden_start_typed(Callback, Path.Combine(runtime, "stdlib.zip"), scripts,
                GardenEntities.Callback);
            started = true;
            if (ok==0)
            {
                garden_stop();
                started=false;
                GardenPeer.Stop();
                if (!failed) Fail("CPython startup failed");
            }
        }
        catch (Exception error) { GardenPeer.Stop(); Fail(error.ToString()); }
#else
        Fail("需要 Windows x64 或 Android ARM64 运行时");
#endif
    }

    /// <summary>
    /// 记录启动或运行错误，并停止向失效的运行时提交新帧
    /// </summary>
    /// <param name="message">要显示的启动错误信息</param>
    void Fail(string message)
    {
        failed = true;
        Debug.LogError(message);
    }

    /// <summary>
    /// 将窗口输入映射到设计画布，更新菜单或战斗画面并处理场景切换
    /// </summary>
    void Update()
    {
        if (failed && GardenTransport.Guest)
        {
            joinError="访客未能载入对局，请检查游戏版本与模组";
            SceneManager.LoadScene("GardenMenu");
            return;
        }
        if ((menu == null && !started) || failed) return;
        float scale = Mathf.Min(Screen.width / DesignWidth, Screen.height / DesignHeight);
        if (scale <= 0) return;
        stage.localScale = Vector3.one * scale;
        if (NetworkFrame() || ConsoleFrame()) return;
        imageIndex = labelIndex = order = 0;
        bool touch = Input.touchCount > 0;
        var finger = touch ? Input.GetTouch(0) : default;
        Vector2 pointer = touch ? finger.position : (Vector2)Input.mousePosition;
        float x = (pointer.x - Screen.width * .5f) / scale + DesignWidth * .5f;
        float y = (Screen.height * .5f - pointer.y) / scale + DesignHeight * .5f;
        if (menu != null)
        {
            bool enter = menu.Frame(x,y,touch ? finger.phase == TouchPhase.Began : Input.GetMouseButtonDown(0),
                Input.GetKeyDown(KeyCode.Escape),Time.unscaledTime);
            HideUnused(images,imageIndex);
            HideUnused(labels,labelIndex);
            if (enter) SceneManager.LoadScene("MorningGarden");
            return;
        }
        int key = 0;
        if (GardenEvents.InputFrame(Screen.width, Screen.height, x, y, Time.unscaledDeltaTime,
            touch ? finger.phase == TouchPhase.Began : Input.GetMouseButtonDown(0),
            touch || Input.GetMouseButton(0),
            touch ? finger.phase == TouchPhase.Ended : Input.GetMouseButtonUp(0),
            !Application.isFocused || (touch && finger.phase == TouchPhase.Canceled))) key = 1;
        if (Input.GetMouseButtonDown(1)) key = 2;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space)) key = 3;
        for (int i = 0; i < 5; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) key = 10 + i;
        if (Input.GetKeyDown(KeyCode.S)) key = 4;
        if (Input.GetKeyDown(KeyCode.Return)) key = 5;
        DrawFrame(Time.deltaTime, x, y, key);
        if (leaving) SceneManager.LoadScene("GardenMenu");
    }

    /// <summary>
    /// 向脚本提交本帧并隐藏未复用的图像和文字控件
    /// </summary>
    /// <param name="dt">本步经过的秒数</param>
    /// <param name="x">画布横坐标</param>
    /// <param name="y">画布纵坐标</param>
    /// <param name="key">当前帧的按键编号</param>
    void DrawFrame(float dt, float x, float y, int key)
    {
        if (garden_frame(dt, x, y, key) == 0) failed = true;
        HideUnused(images, imageIndex);
        HideUnused(labels, labelIndex);
    }

    /// <summary>
    /// 关闭对象池中超出本帧使用数量的控件
    /// </summary>
    /// <param name="pool">可复用的界面控件列表</param>
    /// <param name="used">本帧已使用的控件数量</param>
    static void HideUnused(List<Graphic> pool, int used)
    {
        for (int i = used; i < pool.Count && pool[i].enabled; i++) pool[i].enabled = false;
    }

    /// <summary>
    /// 按绘制顺序复用或创建控件，保证同一画布上的遮挡关系
    /// </summary>
    /// <typeparam name="T">界面控件类型</typeparam>
    /// <param name="pool">可复用的界面控件列表</param>
    /// <param name="index">控件在对象池中的位置</param>
    /// <returns>指定位置的可用控件</returns>
    T Next<T>(List<Graphic> pool, int index) where T : Graphic
    {
        if (index == pool.Count)
        {
            var node = new GameObject(typeof(T).Name, typeof(RectTransform));
            node.transform.SetParent(stage, false);
            var item = node.AddComponent<T>();
            item.raycastTarget = false;
            if (item is Text label)
            {
                label.font = font;
                label.alignment = TextAnchor.MiddleCenter;
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                label.verticalOverflow = VerticalWrapMode.Overflow;
                label.supportRichText = false;
                var outline = node.AddComponent<Outline>();
                outline.effectColor = new Color32(42, 23, 14, 235);
                outline.effectDistance = new Vector2(1.4f, -1.4f);
            }
            pool.Add(item);
        }
        var graphic = (T)pool[index];
        graphic.enabled = true;
        if (graphic is Text text) text.alignment = TextAnchor.MiddleCenter;
        if (graphic.transform.GetSiblingIndex() != order) graphic.transform.SetSiblingIndex(order);
        order++;
        return graphic;
    }

    /// <summary>
    /// 读取并缓存贴图，空路径使用纯色矩形所需的白色纹理
    /// </summary>
    /// <param name="path">资源文件路径</param>
    /// <returns>加载或复用的纹理</returns>
    Texture2D TextureFor(string path)
    {
        if (string.IsNullOrEmpty(path)) return Texture2D.whiteTexture;
        if (textures.TryGetValue(path, out var cached)) return cached;
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        if (!texture.LoadImage(File.ReadAllBytes(path), true))
            throw new InvalidDataException("Invalid texture " + path);
        textures.Add(path, texture);
        return texture;
    }

    /// <summary>
    /// 解析图集裁剪参数，更新图像控件的贴图与采样区域
    /// </summary>
    /// <param name="image">需要更新的图像控件</param>
    /// <param name="path">资源文件路径</param>
    void SetImage(RawImage image, string path)
    {
        int index = path?.LastIndexOf('#') ?? -1;
        if (index < 0 || index < Math.Max(path.LastIndexOf('/'),path.LastIndexOf(Path.DirectorySeparatorChar)))
        {
            image.texture = TextureFor(path);
            image.uvRect = new Rect(0,0,1,1);
            return;
        }
        var atlas = TextureFor(path.Substring(0,index));
        if (!regions.TryGetValue(path, out Rect rect))
        {
            var parts = Array.ConvertAll(path.Substring(index + 1).Split(','), int.Parse);
            float w = atlas.width, h = atlas.height;
            if (parts.Length != 4 || parts[0] < 0 || parts[1] < 0 || parts[2] <= 0 || parts[3] <= 0 ||
                parts[0]+parts[2] > w || parts[1]+parts[3] > h) throw new InvalidDataException(path);
            rect = new Rect(parts[0]/w, 1-(parts[1]+parts[3])/h, parts[2]/w, parts[3]/h);
            regions.Add(path,rect);
        }
        image.texture = atlas;
        image.uvRect = rect;
    }

    /// <summary>
    /// 从内置资源加载声音并按音量标记选择背景音乐或一次性音效
    /// </summary>
    /// <param name="name">声音资源名称</param>
    /// <param name="volume">播放音量</param>
    void PlaySound(string name, float volume)
    {
        // 主菜单尚未加载本局模组，只有战斗场景向 Python 派发音频事件
        if (gameObject.scene.name=="GardenMenu")
        {
            if (volume<0 ? !GardenRun.MenuMusic : !GardenRun.MenuEffects) return;
        }
        else if (!GardenEvents.AllowAudio(name, volume)) return;
        if (!sounds.TryGetValue(name, out var clip))
        {
            clip = Resources.Load<AudioClip>("Garden/" + name);
            sounds.Add(name, clip);
        }
        if (volume < 0)
        {
            if (mutedOrigin || voices.Values.Any(v=>v.Background)) return;
            originLeft=0;
            music.volume=.18f;
            music.loop=true;
            musicName = name;
            music.clip = clip;
            music.Play();
        }
        else if (clip) effects.PlayOneShot(clip, volume);
    }

    /// <summary>
    /// 将来自原生层的 UTF-8 数据转换为 Unity 绘制命令
    /// </summary>
    /// <param name="operation">操作编号</param>
    /// <param name="utf8">以零结尾的 UTF-8 文本地址</param>
    /// <param name="x">画布横坐标</param>
    /// <param name="y">画布纵坐标</param>
    /// <param name="w">画布宽度</param>
    /// <param name="h">画布高度</param>
    /// <param name="parameter">图形旋转角度、字号或音量</param>
    /// <param name="rgba">控件颜色和透明度</param>
    [AOT.MonoPInvokeCallback(typeof(Dispatch))]
    static void Receive(int operation, IntPtr utf8, float x, float y, float w,
        float h, float parameter, uint rgba)
    {
        Paint(operation, Marshal.PtrToStringUTF8(utf8), x, y, w, h, parameter, rgba);
    }

    // 原生 UI 和 Python 扩展共用同一个 UGUI 对象池
    /// <summary>
    /// 按操作码更新画布控件、音频、日志或错误状态
    /// </summary>
    /// <param name="operation">操作编号</param>
    /// <param name="value">图片路径、文本或声音名称</param>
    /// <param name="x">画布横坐标</param>
    /// <param name="y">画布纵坐标</param>
    /// <param name="w">画布宽度</param>
    /// <param name="h">画布高度</param>
    /// <param name="parameter">图形旋转角度、字号或音量</param>
    /// <param name="rgba">控件颜色和透明度</param>
    static void Paint(int operation, string value, float x, float y, float w,
        float h, float parameter, uint rgba)
    {
        try
        {
            switch (operation)
            {
                case 0:
                    var image = instance.Next<RawImage>(instance.images, instance.imageIndex++);
                    instance.SetImage(image,value);
                    Place(image, x, y, w, h, parameter, rgba);
                    break;
                case 11:
#if !UNITY_EDITOR
                    Application.Quit();
#endif
                    break;
                case 12:
                    var paragraph = instance.Next<Text>(instance.labels, instance.labelIndex++);
                    paragraph.alignment = TextAnchor.MiddleLeft;
                    paragraph.rectTransform.localScale = Vector3.one;
                    paragraph.fontSize = (int)parameter;
                    paragraph.text = value;
                    paragraph.GetComponent<Outline>().enabled = false;
                    Place(paragraph, x, y, w, h, 0, rgba);
                    break;
                case 9:
                    var heading = instance.Next<Text>(instance.labels, instance.labelIndex++);
                    heading.rectTransform.localScale = Vector3.one;
                    heading.fontSize = (int)w;
                    heading.text = value;
                    heading.GetComponent<Outline>().enabled = h>0;
                    Place(heading, x, y, 520, 90, parameter, rgba);
                    break;
                case 10:
                    if (parameter>0) instance.PlaySound(value,-1);
                    else { instance.music.Stop(); instance.musicName=null; }
                    break;
                case 8:
                    var board = instance.Next<Text>(instance.labels, instance.labelIndex++);
                    board.GetComponent<Outline>().enabled = true;
                    board.fontSize = 18;
                    board.text = value;
                    Place(board, x, y, 480, 40, parameter, rgba);
                    board.rectTransform.localScale = new Vector3(w,h,1);
                    break;
                case 1:
                    var label = instance.Next<Text>(instance.labels, instance.labelIndex++);
                    label.rectTransform.localScale = Vector3.one;
                    label.GetComponent<Outline>().enabled = true;
                    label.fontSize = (int)parameter;
                    label.text = value;
                    Place(label, x, y, w, h, 0, rgba);
                    break;
                case 2: instance.PlaySound(value, parameter); break;
                case 3: Debug.Log(value); break;
                case 4: instance.Fail(value); break;
                case 5: Debug.LogWarning(value); break;
                case 6: Debug.LogError(value); break;
                case 7:
                    if (instance.musicName != null)
                    {
                        string stopped = instance.musicName;
                        instance.musicName = null;
                        instance.music.Stop();
                        GardenEvents.MusicStopped(stopped);
                    }
                    break;
            }
        }
        catch (Exception error)
        {
            instance.Fail(error.ToString());
        }
    }

    /// <summary>
    /// 设置控件在设计画布中的中心位置、大小、顺时针转角和颜色
    /// </summary>
    /// <param name="graphic">需要定位的界面控件</param>
    /// <param name="x">画布横坐标</param>
    /// <param name="y">画布纵坐标</param>
    /// <param name="w">画布宽度</param>
    /// <param name="h">画布高度</param>
    /// <param name="angle">旋转角度，单位为度</param>
    /// <param name="rgba">控件颜色和透明度</param>
    static void Place(Graphic graphic, float x, float y, float w, float h, float angle, uint rgba)
    {
        var rect = graphic.rectTransform;
        rect.anchoredPosition = new Vector2(x - DesignWidth / 2, DesignHeight / 2 - y);
        rect.sizeDelta = new Vector2(w, h);
        rect.localRotation = Quaternion.Euler(0, 0, -angle);
        graphic.color = new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
    }

    /// <summary>
    /// 按依赖顺序关闭解释器、解绑回调并释放动态资源
    /// </summary>
    void OnDestroy()
    {
        dial?.Dispose();
        if (started)
        {
            // 在解释器释放前派发访客离开事件并释放模组监听
            GardenTransport.Room?.End();
            garden_frame(0, 0, 0, -1);
            garden_stop();
        }
        GardenPeer.Stop();
        GardenEntities.AudioCall = null;
        GardenEntities.AudioUpdate = null;
        foreach (var voice in voices.Values)
            if (voice.Download) Destroy(voice.Download);
        voices.Clear();
        GardenScreen.Navigate = null;
        GardenScreen.OpenConsole = null;
        GardenEntities.Clear();
        GardenStore.Close();
        instance = null;
        foreach (var texture in textures.Values) Destroy(texture);
    }
}
