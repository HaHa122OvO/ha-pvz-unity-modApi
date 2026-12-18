#if !GARDEN_SERVER
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class GardenHost
{
    /// <summary>
    /// 保存当前对局内单端的编辑内容、输出与运行状态
    /// </summary>
    sealed class ConsolePage
    {
        public string Code, Output="", Status="等待执行";
        public bool Error;
    }

    readonly ConsolePage[] pages = {
        new ConsolePage { Code="print(clientApi.GetLevelId())" },
        new ConsolePage { Code="print(serverApi.GetLevelId())" }
    };
    readonly Dictionary<string,Button> consoleButtons = new Dictionary<string,Button>();
    RectTransform consoleRoot, riskRoot;
    bool acceptedRisk;
    InputField editor;
    ScrollRect results;
    Text output, status;
    int pageIndex;
    bool busy;
    int closedAt=-1;

    static GardenTransport.Endpoint pendingGuest;
    static string joiningPlayer, joiningLevel, joinError;
    static int joiningPort;
    GardenLan.Dial dial;
    RectTransform joinRoot;
    Text joinStatus;
    readonly Dictionary<string,InputField> joinFields=new Dictionary<string,InputField>();

    /// <summary>
    /// 主界面和对局共用同一个监听端口，监听失败不影响单人游戏
    /// </summary>
    static void StartLobby()
    {
        if (GardenTransport.Room!=null) return;
        try { GardenTransport.Room=new GardenLan(p=>GardenTransport.Post(false,p)); }
        catch (System.Net.Sockets.SocketException e) { Debug.LogWarning("联机端口不可用 "+e.Message); }
    }

    /// <summary>
    /// 退出时释放跨场景监听和仍在切换场景的访客连接
    /// </summary>
    void OnApplicationQuit()
    {
        GardenTransport.Room?.Dispose();
        GardenTransport.Room=null;
        pendingGuest?.Dispose();
        pendingGuest=null;
    }

    /// <summary>
    /// 让输入框与按钮在运行时创建的画布上响应鼠标和触摸
    /// </summary>
    void EnsureEvents()
    {
        if (!GetComponent<GraphicRaycaster>()) gameObject.AddComponent<GraphicRaycaster>();
        if (!EventSystem.current)
        {
            var events=new GameObject("GardenEvents",typeof(EventSystem),typeof(StandaloneInputModule));
            events.transform.SetParent(transform,false);
        }
    }

    /// <summary>
    /// 读取 JSON 控件并应用现有的木板、石框和植物贴图
    /// </summary>
    /// <param name="node">已展开的界面节点</param>
    /// <param name="parent">父容器</param>
    /// <param name="action">按钮动作</param>
    /// <returns>控件所在的矩形变换</returns>
    RectTransform MakeControl(JObject node,RectTransform parent,Action<string> action)
    {
        string key=(string)node["name"], kind=(string)node["type"];
        var rect=ConsoleRect(key,parent,new Vector2((float)node["size"][0],(float)node["size"][1]));
        rect.anchoredPosition=new Vector2((float)node["offset"][0]-DesignWidth/2,DesignHeight/2-(float)node["offset"][1]);
        ColorUtility.TryParseHtmlString("#"+((string)node["color"]??"ffffffff"),out var color);
        int size=(int?)node["font_size"]??18;
        string caption=(string)node["text"];
        if (kind=="label")
        {
            var label=ConsoleText(rect,size,caption,color);
            if ((bool?)node["outline"]==true) label.gameObject.AddComponent<Outline>().effectColor=new Color32(41,23,12,213);
            return rect;
        }
        var surface=rect.gameObject.AddComponent<RawImage>();
        if (!string.IsNullOrEmpty((string)node["path"])) SetImage(surface,(string)node["path"]);
        surface.color=color;
        if (kind=="button")
        {
            var button=rect.gameObject.AddComponent<Button>();
            button.targetGraphic=surface;
            button.navigation=new Navigation { mode=Navigation.Mode.None };
            var title=ConsoleRect("Caption",rect,rect.sizeDelta);
            title.anchoredPosition=new Vector2(-2,2);
            ConsoleText(title,size,caption,new Color32(255,243,184,255));
            title.gameObject.AddComponent<Outline>().effectColor=new Color32(50,26,10,223);
            var colors=button.colors;
            colors.highlightedColor=new Color(1.25f,1.22f,1.1f,1);
            colors.pressedColor=new Color(.78f,.74f,.68f,1);
            button.colors=colors;
            button.onClick.AddListener(()=>{ PlaySound("buttonClick",.35f); action(key); });
        }
        return rect;
    }

    /// <summary>
    /// 在主界面打开仅包含地址、端口和关卡编号的加入窗口
    /// </summary>
    /// <param name="root">内置资源目录</param>
    void ShowJoin(string root)
    {
        if (!joinRoot)
        {
            EnsureEvents();
            joinRoot=ConsoleRect("JoinBattle",stage,stage.sizeDelta);
            var layout=new GardenLayout(Path.Combine(root,"Packs","core","resource_pack"));
            foreach (var node in layout.Load("ha.join"))
            {
                var box=MakeControl(node,joinRoot,JoinAction);
                if (box.name=="status") joinStatus=box.GetComponent<Text>();
                if ((string)node["type"]!="text_edit_box") continue;
                var area=ConsoleRect("Text",box,box.sizeDelta-new Vector2(24,6));
                var label=ConsoleText(area,21,"",Color.white);
                label.alignment=TextAnchor.MiddleLeft;
                var field=box.gameObject.AddComponent<InputField>();
                field.targetGraphic=box.GetComponent<RawImage>();
                field.textComponent=label;
                field.characterLimit=(int)node["max_length"];
                if (box.name=="port") field.contentType=InputField.ContentType.IntegerNumber;
                var hint=ConsoleText(ConsoleRect("Hint",box,area.sizeDelta),17,(string)node["hint"],new Color32(210,190,161,255));
                hint.alignment=TextAnchor.MiddleLeft;
                field.placeholder=hint;
                joinFields.Add(box.name,field);
            }
        }
        joinRoot.gameObject.SetActive(true);
        joinRoot.SetAsLastSibling();
        joinStatus.text=joinError??"与房主共享阳光、种子冷却和草坪";
        joinError=null;
    }

    /// <summary>
    /// 连接期间允许取消，成功后再进入战斗场景
    /// </summary>
    /// <param name="key">加入或返回按钮</param>
    void JoinAction(string key)
    {
        if (key=="back")
        {
            dial?.Dispose();
            dial=null;
            EventSystem.current.SetSelectedGameObject(null);
            joinRoot.gameObject.SetActive(false);
            closedAt=Time.frameCount;
            return;
        }
        if (dial!=null) return;
        try
        {
            string ip=joinFields["ip"].text.Trim();
            joiningLevel=joinFields["level"].text.Trim().ToUpperInvariant();
            int.TryParse(joinFields["port"].text,out joiningPort);
            dial=new GardenLan.Dial(ip,joiningPort,joiningLevel,GardenLan.Catalog(),Application.isMobilePlatform);
            joinStatus.text=ip.Length==0 ? "正在局域网寻找对局…" : "正在连接房主…";
        }
        catch (Exception e) { joinStatus.text=e.Message; }
    }

    /// <summary>
    /// 处理主界面的联机窗口和本局网络连接
    /// </summary>
    /// <returns>是否拦截本帧棋盘和菜单输入</returns>
    bool NetworkFrame()
    {
        GardenTransport.Room?.Pump();
        if (GardenTransport.Disconnected!=null)
        {
            joinError=GardenTransport.Disconnected;
            UnityEngine.SceneManagement.SceneManager.LoadScene("GardenMenu");
            return true;
        }
        if (!joinRoot || !joinRoot.gameObject.activeSelf) return false;
        if (Input.GetKeyDown(KeyCode.Escape)) JoinAction("back");
        else if (Input.GetKeyDown(KeyCode.Return)) JoinAction("connect");
        if (dial==null) return true;
        try
        {
            pendingGuest=dial.Poll();
            if (pendingGuest==null) return true;
            joiningPlayer=dial.Player;
            dial.Dispose();
            dial=null;
            UnityEngine.SceneManagement.SceneManager.LoadScene("MorningGarden");
        }
        catch (Exception e)
        {
            dial?.Dispose();
            dial=null;
            joinStatus.text=e.Message;
        }
        return true;
    }


    /// <summary>
    /// 按资源包节点创建控件，使用与棋盘相同的逻辑画布
    /// </summary>
    /// <param name="name">控件名称</param>
    /// <param name="parent">父节点</param>
    /// <param name="size">控件大小</param>
    /// <returns>控件的矩形变换</returns>
    static RectTransform ConsoleRect(string name,Transform parent,Vector2 size)
    {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.sizeDelta=size;
        return rect;
    }

    /// <summary>
    /// 创建纯文本控件，代码和输出均不解析富文本标记
    /// </summary>
    /// <param name="rect">控件所在节点</param>
    /// <param name="size">字号</param>
    /// <param name="text">初始文本</param>
    /// <param name="color">前景色</param>
    /// <returns>创建的文本控件</returns>
    Text ConsoleText(RectTransform rect,int size,string text,Color color)
    {
        var label=rect.gameObject.AddComponent<Text>();
        label.font=font;
        label.fontSize=size;
        label.color=color;
        label.supportRichText=false;
        label.raycastTarget=false;
        label.alignment=TextAnchor.MiddleCenter;
        label.text=text;
        return label;
    }

    /// <summary>
    /// 创建代码编辑区和可滚动输出区
    /// </summary>
    /// <param name="box">输入或输出面板</param>
    /// <param name="size">字号</param>
    /// <param name="input">是否允许编辑</param>
    void BuildConsoleText(RectTransform box,int size,bool input)
    {
        var view=ConsoleRect("Viewport",box,box.sizeDelta-new Vector2(30,26));
        view.gameObject.AddComponent<RectMask2D>();
        var content=ConsoleRect("Text",view,view.sizeDelta);
        var label=ConsoleText(content,size,"",new Color32(225,243,236,255));
        label.alignment=TextAnchor.UpperLeft;
        if (input)
        {
            editor=box.gameObject.AddComponent<InputField>();
            editor.targetGraphic=box.GetComponent<RawImage>();
            editor.textComponent=label;
            editor.lineType=InputField.LineType.MultiLineNewline;
            editor.characterLimit=8192;
            editor.selectionColor=new Color32(63,159,181,160);
            editor.customCaretColor=true;
            editor.caretColor=Color.white;
            editor.caretWidth=2;
            editor.navigation=new Navigation { mode=Navigation.Mode.None };
        }
        else
        {
            output=label;
            content.anchorMin=content.anchorMax=content.pivot=new Vector2(.5f,1);
            content.anchoredPosition=Vector2.zero;
            results=box.gameObject.AddComponent<ScrollRect>();
            results.content=content;
            results.viewport=view;
            results.horizontal=false;
            results.movementType=ScrollRect.MovementType.Clamped;
            results.scrollSensitivity=30;
        }
    }

    /// <summary>
    /// 读取控制台布局并绑定本机按钮，必要时为当前场景添加输入事件系统
    /// </summary>
    /// <param name="root">内置资源根目录</param>
    void BuildConsole(string root)
    {
        var layout=new GardenLayout(Path.Combine(root,"Packs","core","resource_pack"));
        EnsureEvents();
        consoleRoot=ConsoleRect("PythonConsole",stage,stage.sizeDelta);
        riskRoot=ConsoleRect("Risk",consoleRoot,consoleRoot.sizeDelta);
        foreach (JObject node in layout.Load("ha.console"))
        {
            string key=(string)node["name"], kind=(string)node["type"];
            var parent=key.StartsWith("risk",StringComparison.Ordinal) ? riskRoot : consoleRoot;
            var rect=MakeControl(node,parent,ConsoleAction);
            if (key=="status") status=rect.GetComponent<Text>();
            if (kind=="button") consoleButtons.Add(key,rect.GetComponent<Button>());
            if (kind=="text_edit_box" || kind=="scroll_view")
                BuildConsoleText(rect,(int)node["font_size"],kind=="text_edit_box");
        }
    }

    /// <summary>
    /// 从暂停页打开本局的控制台，双端共用界面但分别保存编辑状态
    /// </summary>
    /// <param name="root">内置资源根目录</param>
    void ShowConsole(string root)
    {
        if (!consoleRoot) BuildConsole(root);
        consoleRoot.gameObject.SetActive(true);
        consoleRoot.SetAsLastSibling();
        riskRoot.SetAsLastSibling();
        riskRoot.gameObject.SetActive(!acceptedRisk);
        editor.interactable=acceptedRisk;
        consoleButtons["server"].interactable=!GardenTransport.Guest;
        if (GardenTransport.Guest && pages[0].Output.Length==0) pages[0].Status="仅本机客户端";
        SwitchConsole(pageIndex);
    }

    /// <summary>
    /// 切换当前端并恢复草稿
    /// </summary>
    /// <param name="index">客户端为零，服务端为一</param>
    void SwitchConsole(int index)
    {
        pageIndex=index;
        editor.text=pages[index].Code;
        for (int i=0;i<2;i++)
            consoleButtons[i==0 ? "client" : "server"].targetGraphic.color=i==index ?
                new Color32(255,246,182,255) : new Color32(156,156,156,255);
        RefreshConsole();
    }

    /// <summary>
    /// 回显当前执行端的结果，长文本可以按行滚动
    /// </summary>
    void RefreshConsole()
    {
        var page=pages[pageIndex];
        status.text=page.Status;
        status.color=page.Error ? new Color32(255,130,110,255) : new Color32(255,222,115,255);
        output.color=page.Error ? new Color32(255,185,164,255) : new Color32(203,240,220,255);
        output.text=page.Output;
        results.content.sizeDelta=new Vector2(results.viewport.rect.width,
            Mathf.Max(results.viewport.rect.height,output.preferredHeight+6));
        results.StopMovement();
        results.content.anchoredPosition=Vector2.zero;
        consoleButtons["run"].interactable=!busy;
        consoleButtons["clear"].interactable=!busy;
    }

    /// <summary>
    /// 处理执行、切换、复制和返回，异步响应始终写回发起命令的端
    /// </summary>
    /// <param name="key">布局中的控件名称</param>
    void ConsoleAction(string key)
    {
        if (!acceptedRisk)
        {
            if (key=="riskAccept")
            {
                acceptedRisk=true;
                riskRoot.gameObject.SetActive(false);
                editor.interactable=true;
                return;
            }
            if (key!="riskCancel" && key!="back") return;
            key="back";
        }
        var page=pages[pageIndex];
        page.Code=editor.text;
        switch (key)
        {
            case "client": SwitchConsole(0); return;
            case "server": if (!GardenTransport.Guest) SwitchConsole(1); return;
            case "back":
                editor.DeactivateInputField();
                EventSystem.current.SetSelectedGameObject(null);
                consoleRoot.gameObject.SetActive(false);
                closedAt=Time.frameCount;
                return;
            case "copy":
                if (page.Output.Length>0) { GUIUtility.systemCopyBuffer=page.Output; status.text="输出已复制"; }
                return;
            case "sample":
                editor.text=page.Code="print(levelId)\nprint(CompFactory.CreateGame(levelId))";
                return;
            case "clear":
                if (busy) return;
                page.Output="";
                page.Status="等待执行";
                page.Error=false;
                break;
            case "run":
                if (busy) return;
                busy=true;
                page.Status="执行中…";
                page.Error=false;
                page.Output="";
                try
                {
                    GardenTransport.RunConsole(pageIndex==1,page.Code,(ok,value)=>{
                        busy=false;
                        page.Output=value;
                        page.Status=ok ? "执行成功" : "执行出错";
                        page.Error=!ok;
                        RefreshConsole();
                    });
                }
                catch (Exception error)
                {
                    busy=false;
                    page.Error=true;
                    page.Status="无法执行";
                    page.Output=error.Message;
                }
                break;
        }
        RefreshConsole();
    }

    /// <summary>
    /// 独占暂停期间的输入，仅处理双端消息，防止编辑时触发战斗快捷键
    /// </summary>
    /// <returns>是否已接管当前帧</returns>
    bool ConsoleFrame()
    {
        if (closedAt==Time.frameCount) return true;
        if (!consoleRoot || !consoleRoot.gameObject.activeSelf) return false;
        if (Input.GetKeyDown(KeyCode.Escape)) ConsoleAction("back");
        else if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) &&
                 (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) ConsoleAction("run");
        if (garden_frame(0,0,0,-2)==0) failed=true;
        return true;
    }
}
#endif
