using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

/// <summary>
/// 菜单状态、模组安装和选卡操作，屏幕布局由资源包定义
/// </summary>
internal sealed class GardenMenu
{
    readonly GardenScreen.Painter draw;
    readonly string packs, extras, art;
    readonly JObject rig;
    readonly GardenLayout layout;
    readonly int unlocked;
    readonly List<string> selected = new List<string>();
    readonly Dictionary<string,List<JObject>> screens = new Dictionary<string,List<JObject>>();
    string[] plants, enemies, available, preview;
    /// <summary>
    /// 主菜单的加入对局入口
    /// </summary>
    internal Action JoinBattle { get; set; }
    string screen, bookReturn, zip, notice, hover, music, focus;
    int day, seedPage, bookPage, required;
    float px, py, clock, until, launch, originX, originY;
    bool click, enter;
    float scale = 1, anchorX, anchorY;
    const uint Gold = 0xffe27aff, Paper = 0xfff5ceff, Ink = 0x422512ff;

    const string ZenSave="Garden.Greenhouse";
    JObject pots;
    int seedIndex, picked=-1;
    string tool, gardenHint;
    float hintEnd, wateringUntil;
    int wateringIndex=-1;
    string[] nursery;

    /// <summary>
    /// 第一次打开花园时展示各已解锁植物，之后按花盆位置恢复存档
    /// </summary>
    void VisitGarden()
    {
        nursery=GardenEntities.Progress.Available.ToArray();
        string saved=GardenStore.Read(ZenSave,"");
        pots=saved.Length==0 ? new JObject() : JObject.Parse(saved);
        if (saved.Length==0)
            for (int i=0;i<Math.Min(32,nursery.Length);i++)
                pots[i.ToString()]=new JObject { ["plant"]=nursery[i] };
        seedIndex=0;
        picked=-1;
        tool="grow";
        hintEnd=0;
        wateringIndex=-1;
        Open("zen");
    }

    /// <summary>
    /// 获取花架工具、选中植物或操作结果的提示
    /// </summary>
    /// <returns>工具栏状态文本</returns>
    string GardenStatus()
    {
        if (clock<hintEnd) return gardenHint;
        if (tool=="move") return picked<0 ? "选择要移动的花盆" : "点击另一个位置移动或交换花盆";
        if (tool=="water") return "点击花盆浇水，水滴表示土壤湿润";
        if (tool=="remove") return "点击要收起的花盆";
        return nursery.Length==0 ? "请先在冒险模式解锁植物" : Name(nursery[seedIndex])+"    点击空花架摆放";
    }

    /// <summary>
    /// 执行一次花架操作，写入本地存档
    /// </summary>
    /// <param name="index">花架序号，从零开始</param>
    void Tend(int index)
    {
        string key=index.ToString();
        var pot=pots[key];
        string sound="plant";
        switch (tool)
        {
            case "move":
                if (picked<0)
                {
                    if (pot==null) { Sound("unable"); return; }
                    picked=index;
                    Sound("seedLift");
                    return;
                }
                string from=picked.ToString();
                var moving=pots[from];
                pots.Remove(from);
                if (pot!=null && from!=key) pots[from]=pot;
                pots[key]=moving;
                picked=-1;
                gardenHint="已放好花盆";
                break;
            case "water":
                if (pot==null) { Sound("unable"); return; }
                pot["watered"]=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                gardenHint="已浇水";
                sound="watering";
                wateringUntil=clock+.76f;
                wateringIndex=index;
                break;
            case "remove":
                if (!pots.Remove(key)) { Sound("unable"); return; }
                gardenHint="花盆已收起";
                sound="shovelPlant";
                break;
            default:
                if (nursery.Length==0 || pot!=null)
                {
                    gardenHint=pot==null ? "没有可用的植物" : "这里已有花盆，试试移动工具";
                    hintEnd=clock+2;
                    Sound("unable");
                    return;
                }
                pots[key]=new JObject { ["plant"]=nursery[seedIndex] };
                sound="plantgrow";
                gardenHint="已摆放 "+Name(nursery[seedIndex]);
                break;
        }
        GardenStore.Write(ZenSave,pots.ToString(Newtonsoft.Json.Formatting.None));
        Sound(sound);
        hintEnd=clock+1.4f;
    }

    /// <summary>
    /// 按每排花架的透视位置绘制盆栽、湿润标志与选中光圈
    /// </summary>
    /// <param name="points">界面逻辑坐标中的花架中心</param>
    void Shelves(JArray points)
    {
        long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        for (int i=0;i<points.Count;i++)
        {
            float x=(float)points[i][0], y=(float)points[i][1];
            float size=69+4*(i/8);
            bool over=Over(x,y-22,85,94);
            if (over || i==picked) Pic(Art("Shadow"),x,y+7,size*1.35f,34,0xffe176ff);
            if (Hit(over)) Tend(i);
            var pot=pots[i.ToString()];
            if (pot==null) continue;
            string id=(string)pot["plant"];
            bool wet=now-((long?)pot["watered"]??0)<300;
            Pic(Art("pot_bottom"),x,y+7,size*.81f,size*.25f);
            Pic(Art(wet ? "pot_top_dark" : "pot_top"),x,y-10,size,size*.77f);
            if (plants.Contains(id))
                Pic(Portrait(id),x,y-size*.68f+(float)Math.Sin(clock*2+i)*1.4f,size*.87f,size*.89f);
            else Text("?",x,y-40,28);
            if (wet)
                Pic(Art("ZenTools")+"#483,76,18,26",x+31,y-55,16,23);
        }
        if (clock<wateringUntil && wateringIndex>=0 && wateringIndex<points.Count)
        {
            var point=points[wateringIndex];
            float x=(float)point[0], y=(float)point[1];
            float phase=1-(wateringUntil-clock)/.76f;
            int frame=phase<.16f || phase>.84f ? 1 : phase<.26f || phase>.74f ? 2 : 3;
            draw(0,Art("ZenGarden_wateringcan"+frame),x+41,y-95,69,70,-26*(float)Math.Sin(phase*Math.PI),0xffffffff);
            if (frame>1) Pic(Art("ZenGarden_wateringcan_water"+(1+(int)(phase*16)%8)),x+2,y-64,23,34);
        }
    }

    /// <summary>
    /// 白天关卡列表
    /// </summary>
    JArray days => GardenEntities.Progress.Days;

    /// <summary>
    /// 读取图鉴、布局、关卡进度及上一次使用的卡组
    /// </summary>
    /// <param name="painter">界面绘制与音频回调</param>
    /// <param name="root">内置资源根目录</param>
    /// <param name="modFolder">用户模组目录</param>
    internal GardenMenu(GardenScreen.Painter painter, string root, string modFolder)
    {
        draw = painter;
        extras = modFolder;
        packs = Path.Combine(root,"Packs");
        string resource = Path.Combine(packs,"core","resource_pack");
        art = Path.Combine(resource,"textures");
        rig = JObject.Parse(File.ReadAllText(Path.Combine(resource,"rig.json")));
        layout = new GardenLayout(resource);
        Directory.CreateDirectory(extras);
        GardenEntities.Prepare(packs,extras);
        plants = AlmanacPlants();
        enemies = GardenEntities.AlmanacEnemies();
        unlocked = Math.Max(1,Math.Min(GardenEntities.Progress.Wins+1,days.Count));
        if (GardenRun.ChooseDay > 0) Choose(Math.Min(unlocked,GardenRun.ChooseDay));
        else Open("home");
        GardenRun.ChooseDay = 0;
    }

    /// <summary>
    /// 按图鉴配置排列现有卡片，未列出的模组植物追加到末尾
    /// </summary>
    /// <returns>图鉴卡片列表</returns>
    string[] AlmanacPlants()
    {
        var cards=GardenEntities.Progress.Cards;
        var grid=layout.Load("ha.plants").Single(item=>(string)item["collection_name"]=="plants");
        var order=grid["item_order"]?.Values<string>() ?? Enumerable.Empty<string>();
        return order.Intersect(cards).Concat(cards).Distinct().ToArray();
    }

    /// <summary>
    /// 切换界面并缓存展开后的控件，图鉴关闭时保留选卡结果
    /// </summary>
    /// <param name="name">资源包中的屏幕名称</param>
    void Open(string name)
    {
        if (!screens.ContainsKey(name)) screens[name]=layout.Load("ha."+name);
        screen=name;
        click=false;
        hover=null;
        notice=null;
        string track=layout.Music("ha."+name);
        if (InBook() && bookReturn=="seeds") track=layout.Music("ha.seeds");
        if (track!=null && music!=track)
        {
            music=track;
            draw(2,track,0,0,0,0,-1,0);
        }
    }

    /// <summary>
    /// 判断是否处于图鉴目录或分册
    /// </summary>
    /// <returns>当前界面是否属于图鉴</returns>
    bool InBook() => screen=="book" || screen=="plants" || screen=="zombies";

    /// <summary>
    /// 根据关卡选择与存档准备种子和敌人预览
    /// </summary>
    /// <param name="number">从一开始的白天关卡序号</param>
    void Choose(int number)
    {
        day=number;
        seedPage=0;
        available=GardenEntities.Progress.Available.ToArray();
        required=Math.Min(5,available.Length);
        selected.Clear();
        if (available.Length<=required) selected.AddRange(available);
        else if (day==GardenRun.Day) selected.AddRange(GardenRun.Deck.Where(available.Contains).Distinct().Take(required));
        preview=days[day-1]["waves"].Children().SelectMany(w=>w.Children()).Select(z=>(string)z[2])
            .Select(id=>id.Contains(":") ? id : "core:"+id).Distinct().ToArray();
        Open("seeds");
    }

    /// <summary>
    /// 播放一次菜单操作音效
    /// </summary>
    /// <param name="name">资源目录中的音效名</param>
    void Sound(string name)
    {
        if (!string.IsNullOrEmpty(name)) draw(2,name,0,0,0,0,.62f,0);
    }

    /// <summary>
    /// 在指定锚点周围缩放图片，用于共用敌人预览与图鉴缩略图
    /// </summary>
    /// <param name="path">图片路径及可选图集区域</param>
    /// <param name="x">中心横坐标</param>
    /// <param name="y">中心纵坐标</param>
    /// <param name="w">画布宽度</param>
    /// <param name="h">画布高度</param>
    /// <param name="color">叠加颜色</param>
    void Pic(string path,float x,float y,float w,float h,uint color=0xffffffff)
        => draw(0,path,anchorX+(x-anchorX)*scale,anchorY+(y-anchorY)*scale,w*scale,h*scale,0,color);

    /// <summary>
    /// 绘制纯色底板
    /// </summary>
    /// <param name="x">中心横坐标</param>
    /// <param name="y">中心纵坐标</param>
    /// <param name="w">宽度</param>
    /// <param name="h">高度</param>
    /// <param name="color">填充颜色</param>
    void Box(float x,float y,float w,float h,uint color) => Pic("",x,y,w,h,color);

    /// <summary>
    /// 绘制标签，深色正文不使用亮色字体的外描边
    /// </summary>
    /// <param name="value">显示内容</param>
    /// <param name="x">中心横坐标</param>
    /// <param name="y">中心纵坐标</param>
    /// <param name="size">字号</param>
    /// <param name="color">文字颜色</param>
    /// <param name="angle">顺时针旋转角度</param>
    void Text(string value,float x,float y,float size,uint color=Paper,float angle=0)
    {
        if (!string.IsNullOrEmpty(value))
            draw(9,value,x,y,size,color==Ink || color==0x242832ff ? 0 : 1,angle,color);
    }

    /// <summary>
    /// 取得内置菜单图像路径
    /// </summary>
    /// <param name="name">不带扩展名的资源名</param>
    /// <returns>图片文件路径</returns>
    string Art(string name) => Path.Combine(art,name+".png");

    /// <summary>
    /// 按控件旋转方向将指针还原到局部坐标后检查点击范围
    /// </summary>
    /// <param name="x">命中区中心横坐标</param>
    /// <param name="y">命中区中心纵坐标</param>
    /// <param name="w">宽度</param>
    /// <param name="h">高度</param>
    /// <param name="angle">顺时针旋转角度</param>
    /// <returns>指针是否落在命中区内</returns>
    bool Over(float x,float y,float w,float h,float angle=0)
    {
        double a=angle*Math.PI/180, c=Math.Cos(a), s=Math.Sin(a);
        return Math.Abs((px-x)*c+(py-y)*s)<=w/2 && Math.Abs((py-y)*c-(px-x)*s)<=h/2;
    }

    /// <summary>
    /// 防止同一次点击触发多个操作
    /// </summary>
    /// <param name="inside">指针是否位于目标内</param>
    /// <returns>目标是否取得本次点击</returns>
    bool Hit(bool inside)
    {
        if (!inside || !click) return false;
        click=false;
        return true;
    }

    /// <summary>
    /// 省略占用空间过长的文字
    /// </summary>
    /// <param name="text">原始文字</param>
    /// <param name="length">最多显示的字符数</param>
    /// <returns>适合控件宽度的文字</returns>
    static string Short(string text,int length) => text.Length<=length ? text : text.Substring(0,length-1)+"…";

    /// <summary>
    /// 取得本地化的图鉴标题
    /// </summary>
    /// <param name="id">实体标识符</param>
    /// <returns>适合标题栏的实体名</returns>
    static string Name(string id) => Short(GardenEntities.DisplayName(id),14);

    /// <summary>
    /// 把界面变量换成当前存档、音量和选卡信息
    /// </summary>
    /// <param name="key">静态文字或绑定名称</param>
    /// <returns>本帧应显示的标签</returns>
    string Caption(string key)
    {
        switch (key)
        {
            case "#import": return "载入 Mod ZIP"+(GardenEntities.ModCount>0 ? "   ·   已启用 "+GardenEntities.ModCount : "");
            case "#garden": return GardenStatus();
            case "#tip":
                string keyName=(string)days[day-1]["tip"] ?? "";
                return Short(GardenEntities.Translate(keyName,keyName),32);
            case "#level": return (string)days[day-1]["name"];
            case "#sun": return days[day-1]["sun"].ToString();
            case "#zip": return Short(Path.GetFileName(zip),25);
            case "#clear": return available.Length>48 ? "换页" : "重选";
            case "#prompt": return selected.Count==required ? "已选好植物，点击上方卡片可移除" :
                "请选择 "+(required-selected.Count)+" 株植物";
            case "#music": return "音乐  "+(GardenRun.MenuMusic ? "开" : "关");
            case "#effects": return "音效  "+(GardenRun.MenuEffects ? "开" : "关");
            default: return key;
        }
    }

    /// <summary>
    /// 打开图鉴分册并默认选中首个条目
    /// </summary>
    /// <param name="name">植物或僵尸分册名称</param>
    void Category(string name)
    {
        bookPage=0;
        focus=(name=="plants" ? plants : enemies).FirstOrDefault();
        Open(name);
    }

    /// <summary>
    /// 处理命名按钮动作，关卡选择和模组安装仍校验本地进度与文件
    /// </summary>
    /// <param name="action">控件按钮映射指定的动作</param>
    void Action(string action)
    {
        switch (action)
        {
            case "join": JoinBattle?.Invoke(); break;
            case "zen": VisitGarden(); break;
            case "previous": case "following":
                if (nursery.Length!=0) seedIndex=(seedIndex+nursery.Length+(action=="previous" ? -1 : 1))%nursery.Length;
                tool="grow"; picked=-1; hintEnd=0;
                break;
            case "move": case "water": case "remove": case "grow":
                tool=action; picked=-1; hintEnd=0;
                break;
            case "adventure": Choose(unlocked); break;
            case "quit":
                draw(11,"",0,0,0,0,0,0);
                break;
            case "back": Open(InBook() ? bookReturn : screen=="seeds" ? "levels" : "home"); break;
            case "book": bookReturn=screen; Open("book"); break;
            case "directory": Open("book"); break;
            case "plants": case "zombies": Category(action); break;
            case "switch": Category(screen=="plants" ? "zombies" : "plants"); break;
            case "next":
                int cap=screen=="plants" ? 48 : 30;
                var list=screen=="plants" ? plants : enemies;
                bookPage=(bookPage+1)%((list.Length+cap-1)/cap);
                focus=list[bookPage*cap];
                break;
            case "levels": case "options": case "help": Open(action); break;
            case "clear":
                if (available.Length>48) seedPage=(seedPage+1)%((available.Length+47)/48);
                else selected.Clear();
                break;
            case "go":
                if (selected.Count==required && required>0)
                {
                    GardenRun.Day=day;
                    GardenRun.Deck=selected.ToArray();
                    enter=true;
                }
                break;
            case "import":
                zip=GardenFilePicker.Pick();
                if (!string.IsNullOrEmpty(zip)) Open("trust");
                break;
            case "confirm":
                Open("home");
                try
                {
                    notice="已安装 "+GardenEntities.InstallZip(zip,packs,extras)+"，进入关卡时加载脚本";
                    plants=AlmanacPlants();
                    enemies=GardenEntities.AlmanacEnemies();
                }
                catch (Exception error) { notice="载入失败  "+error.Message; Debug.LogWarning(notice); }
                until=clock+6;
                break;
            case "music":
                GardenRun.MenuMusic=!GardenRun.MenuMusic;
                draw(10,music,0,0,0,0,GardenRun.MenuMusic ? 1 : 0,0);
                break;
            case "effects":
                GardenRun.MenuEffects=!GardenRun.MenuEffects;
                if (GardenRun.MenuEffects) Sound("buttonClick");
                break;
        }
    }

    /// <summary>
    /// 按资源包定义在关前预览区域组合敌人图层
    /// </summary>
    /// <param name="key">敌人类型键</param>
    /// <param name="x">预览位置横坐标</param>
    /// <param name="y">预览位置纵坐标</param>
    /// <param name="t">预览动画时间，单位为秒</param>
    void Enemy(string key, float x, float y,float t)
    {
        float bob = (float)Math.Sin(t*3+x)*2;
        Pic(Art("Shadow"),x,y,89,25);
        if (key == "pole")
        {
            Pic(GardenEntities.Texture("core:pole"),x+7,y-65+bob,106,137);
            Pic(Art("zombie_polevaulter_pole"),x-8,y-60+bob,204,7);
            Pic(Art("zombie_polevaulter_pole2"),x-8,y-60+bob,204,7);
            return;
        }
        if (key == "flag")
        {
            draw(0,Art("zombie_flagpole")+"#0,34,35,76",x-40*scale,y+(-90+bob)*scale,42*scale,130*scale,-42,0xffffffff);
            Pic(Art((int)(t*6)%2==0 ? "zombie_flag1" : "zombie_flag3"),x-54,y-141+bob,56,58);
        }
        foreach (var part in rig.Properties())
        {
            var rect = part.Value;
            float l = (int)rect[0], top = (int)rect[1], r = (int)rect[2], b = (int)rect[3];
            Pic(Art(part.Name),x+(l+r)/2-43,y+(top+b)/2-149+(part.Name.Contains("leg") ? 0 : bob),r-l,b-top);
        }
        if (key == "bucket" || key == "cone")
        {
            var box = GardenEntities.Hat("core:"+key);
            Pic(GardenEntities.Texture("core:"+key,"hat"),x-12+box[0],y-123+bob+box[1],box[2],box[3]);
        }
    }


    /// <summary>
    /// 按脚底位置和比例绘制图鉴或关卡预览中的僵尸
    /// </summary>
    /// <param name="id">实体标识符</param>
    /// <param name="x">脚底横坐标</param>
    /// <param name="y">脚底纵坐标</param>
    /// <param name="zoom">缩放比例</param>
    void DrawEnemy(string id,float x,float y,float zoom)
    {
        scale=zoom;
        anchorX=x;
        anchorY=y;
        switch (id)
        {
            case "core:walker": case "core:cone": case "core:bucket": case "core:pole": case "core:flag":
                Enemy(id.Substring(5),x,y,clock);
                break;
            default: Pic(GardenEntities.Texture(id),x,y-65,120,133); break;
        }
        scale=1;
    }

    /// <summary>
    /// 按顺序检测墓碑石板的边界，支持倾斜边缘与凹角
    /// </summary>
    /// <param name="points">相对按钮中心的多边形顶点</param>
    /// <param name="x">按钮中心横坐标</param>
    /// <param name="y">按钮中心纵坐标</param>
    /// <returns>指针是否在石板内部</returns>
    bool OverStone(JArray points,float x,float y)
    {
        bool inside=false;
        for (int i=0,j=points.Count-1;i<points.Count;j=i++)
        {
            float x1=x+(float)points[j][0], y1=y+(float)points[j][1];
            float x2=x+(float)points[i][0], y2=y+(float)points[i][1];
            if ((y1>py)!=(y2>py) && px<x1+(py-y1)*(x2-x1)/(y2-y1)) inside=!inside;
        }
        if (inside)
        {
            for (int i=0,j=points.Count-1;i<points.Count;j=i++)
            {
                float x1=x+(float)points[j][0], y1=y+(float)points[j][1];
                float dx=x+(float)points[i][0]-x1, dy=y+(float)points[i][1]-y1;
                draw(0,"",x1+dx/2,y1+dy/2,(float)Math.Sqrt(dx*dx+dy*dy)+1,2,
                    (float)(Math.Atan2(dy,dx)*180/Math.PI),0xffb4efcc);
            }
        }
        return inside;
    }

    /// <summary>
    /// 绘制按钮并响应映射的动作
    /// </summary>
    /// <param name="n">按钮定义</param>
    /// <param name="x">中心横坐标</param>
    /// <param name="y">中心纵坐标</param>
    /// <param name="w">宽度</param>
    /// <param name="h">高度</param>
    /// <param name="angle">旋转角度</param>
    /// <param name="color">文字颜色</param>
    void Button(JObject n,float x,float y,float w,float h,float angle,uint color)
    {
        string name=(string)n["name"];
        if (name=="next" && (screen=="plants" ? plants.Length<=48 : enemies.Length<=30)) return;
        bool over=n["hit_polygon"] is JArray polygon ? OverStone(polygon,x,y) : Over(x,y,w,h,angle);
        bool locked=(bool?)n["locked"]==true;
        bool ready=name!="go" || selected.Count==required && required>0;
        string path=(string)n["path"];
        if ((over || screen=="zen" && name==tool) && ready && (string)n["hover_path"]!="") path=(string)n["hover_path"];
        bool disabledArt=!ready && !string.IsNullOrEmpty((string)n["disabled_path"]);
        if (disabledArt) path=(string)n["disabled_path"];
        if (path!="") draw(0,path,x,y,w,h,angle,ready || disabledArt ? 0xffffffff : 0x828282ff);
        else if (over && n["hit_polygon"]==null) Box(x,y,w,h,0xffce6636);
        if ((over || screen=="zen" && name==tool) && ready && !locked) color=Convert.ToUInt32((string)n["hover_color"],16);
        Text(Caption((string)n["text"]),x,y,(float)n["font_size"],ready ? color : 0xa5a6a5ff,angle);
        if (!Hit(over)) return;
        Sound(ready ? (string)n["sound_name"] : "unable");
        if (locked)
        {
            notice=(name=="mini" ? "迷你游戏" : name=="puzzle" ? "益智模式" : name=="shop" ? "商店" : "生存模式")+"暂未开放";
            until=clock+2;
        }
        else if (ready) Action(((string)n["button_mappings"][0]["to_button_id"]).Substring(3));
    }

    /// <summary>
    /// 读取植物图鉴头像，模组未指定头像时沿用实体默认贴图
    /// </summary>
    /// <param name="id">植物标识符</param>
    /// <returns>头像贴图路径及可选的图集区域</returns>
    static string Portrait(string id) => GardenEntities.Texture(id,"portrait") ?? GardenEntities.Texture(id);

    /// <summary>
    /// 绘制种子袋、植物和阳光价格
    /// </summary>
    /// <param name="id">植物标识符</param>
    /// <param name="x">中心横坐标</param>
    /// <param name="y">中心纵坐标</param>
    /// <param name="zoom">缩放比例</param>
    /// <param name="dim">是否处于已选状态</param>
    void Packet(string id,float x,float y,float zoom,bool dim)
    {
        uint tint=dim ? 0x777777ff : 0xffffffff;
        Pic(Art("SeedPacket_Larger"),x,y,54*zoom,69*zoom,tint);
        Pic(Portrait(id),x,y-9*zoom,46*zoom,45*zoom,tint);
        Text(GardenEntities.Price(id).ToString(),x-6*zoom,y+25*zoom,14*zoom,Ink);
    }

    /// <summary>
    /// 绘制关卡、选卡或图鉴网格并处理格子点击
    /// </summary>
    /// <param name="n">网格定义</param>
    /// <param name="x">中心横坐标</param>
    /// <param name="y">中心纵坐标</param>
    /// <param name="w">宽度</param>
    /// <param name="h">高度</param>
    void Grid(JObject n,float x,float y,float w,float h)
    {
        string group=(string)n["collection_name"];
        int cols=(int)n["grid_dimensions"][0], rows=(int)n["grid_dimensions"][1];
        float dx=w/cols, dy=h/rows;
        bool book=group=="plants" || group=="zombies";
        int page=book ? bookPage : group=="seeds" ? seedPage : 0;
        for (int i=0;i<cols*rows;i++)
        {
            int index=page*rows*cols+i;
            float cx=x-w/2+(i%cols+.5f)*dx, cy=y-h/2+(i/cols+.5f)*dy;
            bool over=Over(cx,cy,dx-2,dy-2);
            if (group=="levels")
            {
                if (index>=days.Count) continue;
                bool open=index<unlocked;
                Pic(Art(open && over ? "button_highlighted" : "button_normal"),cx,cy,dx-5,91,open ? 0xffffffff : 0x868686ff);
                Text("1 - "+(index+1),cx,cy,26,open ? Gold : 0xaaaaaaff);
                if (!open) Pic(Art("SeedAtlas")+"#947,106,28,30",cx+50,cy,24,26);
                if (Hit(over))
                {
                    Sound(open ? "buttonClick" : "unable");
                    if (open) { Choose(index+1); return; }
                }
                continue;
            }
            string id=group=="bank" ? selected.ElementAtOrDefault(index) :
                (group=="seeds" ? available : group=="plants" ? plants : enemies).ElementAtOrDefault(index);
            if (id==null)
            {
                if (group=="zombies") Pic(Art("Almanac_ZombieBlank"),cx,cy,70,70,0xffffff88);
                else if (group=="bank") Box(cx,cy,dx-3,dy-5,0x42211288);
                else Pic(Art("Almanac_PlantBlank"),cx,cy,dx-4,dy-5,book ? 0xffffff33 : 0xffffff66);
                if (group=="bank" && index>=required)
                    Pic(Art("SeedAtlas")+"#947,106,28,30",cx,cy,15,16,0xffffff77);
                continue;
            }
            if (over || book && focus==id) Box(cx,cy,dx-1,dy,0xffdf63ff);
            if (group=="zombies")
            {
                Pic(Art("Almanac_ZombieWindow"),cx,cy,73,73);
                string portrait=GardenEntities.Texture(id,"portrait");
                if (!string.IsNullOrEmpty(portrait)) Pic(portrait,cx,cy,62,62);
                else DrawEnemy(id,cx,cy+27,.31f);
                Pic(Art("Almanac_ZombieWindow2"),cx,cy,73,73);
            }
            else if (group=="bank")
            {
                float f=index==selected.Count-1 && launch>clock ? (launch-clock)/.18f : 0;
                Packet(id,cx+(originX-cx)*f,cy+(originY-cy)*f,.80f+.09f*f,false);
            }
            else Packet(id,cx,cy,book ? .96f : .89f,!book && selected.Contains(id));
            if (over) hover=id;
            if (!Hit(over)) continue;
            if (book) { focus=id; Sound("buttonClick"); }
            else if (selected.Remove(id)) { launch=0; Sound("seedLift"); }
            else if (selected.Count>=required) Sound("unable");
            else
            {
                selected.Add(id);
                originX=cx; originY=cy; launch=clock+.18f;
                Sound("seedLift");
            }
        }
    }

    /// <summary>
    /// 按指定字数换行并避免把中文句末标点留到下一行
    /// </summary>
    /// <param name="value">语言文件中的文字</param>
    /// <param name="columns">每行最多显示的字符数</param>
    /// <param name="rows">最大行数</param>
    /// <returns>分行后的文字</returns>
    static IEnumerable<string> Lines(string value,int columns,int rows)
    {
        for (int i=0;i<value.Length && rows>0;rows--)
        {
            int length=Math.Min(columns,value.Length-i);
            if (rows==1 && value.Length-i>columns)
            {
                yield return value.Substring(i,columns-1)+"…";
                yield break;
            }
            int newline=value.IndexOf('\n',i,length);
            if (newline>=0) length=newline-i;
            else if (i+length<value.Length && value[i+length]=='\n') newline=i+length;
            else if (length>1 && i+length<value.Length && "。！？，、；：”）".Contains(value[i+length].ToString())) length--;
            yield return value.Substring(i,length);
            i+=length+(newline>=0 ? 1 : 0);
        }
    }

    /// <summary>
    /// 根据展开后的控件类型绘制当前帧
    /// </summary>
    /// <param name="n">已经计算位置与模板参数的控件</param>
    void Render(JObject n)
    {
        float x=(float)n["offset"][0], y=(float)n["offset"][1], w=(float)n["size"][0], h=(float)n["size"][1];
        float angle=(float?)n["rotation"]??0;
        uint color=Convert.ToUInt32((string)n["color"]??"ffffffff",16);
        switch ((string)n["type"])
        {
            case "shelves": Shelves((JArray)n["points"]); break;
            case "snail": Pic(Art("ZenTools")+"#508,62,66,45",x+(float)Math.Sin(clock*.22)*74,y,w,h); break;
            case "sample":
                if (nursery.Length>0) Pic(Portrait(nursery[seedIndex]),x,y,w,h);
                break;
            case "image": Pic((string)n["path"],x,y,w,h,color); break;
            case "label": Text(Caption((string)n["text"]),x,y,(float)n["font_size"],color,angle); break;
            case "button": Button(n,x,y,w,h,angle,color); break;
            case "grid": Grid(n,x,y,w,h); break;
            case "mascot":
                Pic(Art("Shadow"),x,y+h*.38f,w*.85f,h*.17f);
                Pic(Art((string)n["entity"]+((int)(clock*15)%25)),x,y,w,h);
                break;
            case "walker": DrawEnemy("core:walker",x,y+65,1.1f); break;
            case "parade":
                int i=0;
                foreach (var point in n["points"])
                    if (preview.Length>0) DrawEnemy(preview[i++%preview.Length],(float)point[0],(float)point[1],(float?)n["scale"]??1);
                break;
            case "specimen":
                if (focus==null) break;
                if (screen=="plants")
                {
                    Pic(Art("Shadow"),x,y+h*.4f,w*.88f,h*.2f);
                    Pic(Portrait(focus),x,y,w,h);
                }
                else DrawEnemy(focus,x,y+58,focus=="core:pole" ? .78f : focus=="core:walker" ? .72f : .66f);
                break;
            case "article":
                if (focus==null) break;
                if (screen=="zombies")
                {
                    Text(Name(focus),x,y-104,18,0x90ee69ff);
                    draw(12,"生命值  "+GardenEntities.AlmanacHealth(focus),x,y-63,w-10,20,16,Ink);
                    int z=0;
                    foreach (string line in Lines(GardenEntities.Description(focus),14,5))
                        draw(12,line,x,y-29+z++*20,w-10,20,16,Ink);
                    break;
                }
                Text(Name(focus),x,y-110,19,Gold);
                string body=GardenEntities.Description(focus);
                string note=GardenEntities.Translate("entity."+focus+".guide","");
                if (note.Length>0) body+="\n"+note;
                int row=0;
                foreach (string line in Lines(body,15,5))
                    draw(12,line,x,y-h/2+10+row++*20,w-12,20,16,Ink);
                draw(12,"生命值  "+GardenEntities.AlmanacHealth(focus),x,y+36,w-12,22,16,Ink);
                if (screen=="plants")
                {
                    draw(12,"花费  "+GardenEntities.Price(focus),x,y+h/2-16,w-12,24,16,Ink);
                    Text("恢复时间  "+GardenEntities.Cooldown(focus)+" 秒",x+64,y+h/2-16,16,Ink);
                }
                break;
            case "tooltip":
                if (hover==null) break;
                Pic(Art("AlmanacUI")+"#310,162,137,134",x,y,w,h);
                Text(Name(hover)+"    "+GardenEntities.Price(hover)+" 阳光",x,y-23,21,Ink);
                int lineIndex=0;
                foreach (string line in Lines(GardenEntities.Description(hover),21,2))
                    Text(line,x,y+7+lineIndex++*24,18,Ink);
                break;
            case "notice":
                if (notice==null || clock>until) break;
                Box(x,y,w,h,0x251815eb);
                Text(Short(notice,37),x,y,19);
                break;
        }
    }

    /// <summary>
    /// 处理本帧输入并绘制界面
    /// </summary>
    /// <param name="x">指针横坐标</param>
    /// <param name="y">指针纵坐标</param>
    /// <param name="pressed">是否刚刚按下</param>
    /// <param name="escape">是否返回上级界面</param>
    /// <param name="time">运行时间，单位为秒</param>
    /// <returns>是否已经确认卡组</returns>
    internal bool Frame(float x,float y,bool pressed,bool escape,float time)
    {
        px=x; py=y; clock=time; click=pressed; enter=false; hover=null;
        if (escape && screen!="home") Action(screen=="plants" || screen=="zombies" ? "directory" : "back");
        string view=screen;
        foreach (var node in screens[view])
        {
            Render(node);
            if (view!=screen)
            {
                foreach (var next in screens[screen]) Render(next);
                break;
            }
        }
        return enter;
    }
}

internal static partial class GardenEntities
{
    /// <summary>
    /// 获取图鉴中的敌人，优先展示普通僵尸和早期关卡的种类
    /// </summary>
    /// <returns>敌人标识符列表</returns>
    internal static string[] AlmanacEnemies() => identifiers.OrderBy(p=>p.Key)
        .Where(p=>byName[p.Value].Kind==Kind.Enemy).Select(p=>p.Value)
        .OrderBy(id=>id=="core:walker" ? 0 : id=="core:flag" ? 1 : id=="core:cone" ? 2 : id=="core:pole" ? 3 : 4)
        .ToArray();

    /// <summary>
    /// 获取图鉴实体的基础生命值
    /// </summary>
    /// <param name="name">实体标识符</param>
    /// <returns>配置中的生命值</returns>
    internal static int AlmanacHealth(string name) => (int)byName[name].Health;
}
