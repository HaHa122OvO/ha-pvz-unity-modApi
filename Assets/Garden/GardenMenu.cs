using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

internal sealed class GardenMenu
{
    enum Panel { Home, Levels, Seeds, Trust, Book }
    readonly GardenScreen.Painter draw;
    readonly string packs, extras, art;
    JArray days => GardenEntities.Progress.Days;
    readonly int unlocked;
    readonly List<string> selected = new List<string>();
    string[] book;
    string[] available;
    string zip, notice;
    float px, py;
    bool click;
    int day, page;
    Panel panel;
    const uint Gold = 0xffe27affu, Paper = 0xfff5ceffu, Green = 0xbfee78ffu;

    /// <summary>初始化主菜单资源、存档进度和返回选卡时的目标关卡</summary>
    internal GardenMenu(GardenScreen.Painter painter, string root, string modFolder)
    {
        draw = painter;
        extras = modFolder;
        packs = Path.Combine(root,"Packs");
        art = Path.Combine(packs,"core","resource_pack","textures");
        rig = JObject.Parse(File.ReadAllText(Path.Combine(packs,"core","resource_pack","rig.json")));
        Directory.CreateDirectory(extras);
        GardenEntities.Prepare(packs,extras);
        unlocked = Mathf.Clamp(GardenEntities.Progress.Wins + 1, 1, days.Count);
        if (GardenRun.ChooseDay > 0) Choose(Math.Min(unlocked,GardenRun.ChooseDay));
        GardenRun.ChooseDay = 0;
    }

    /// <summary>根据关卡与已解锁列表初始化选卡，优先保留本关上一次选择</summary>
    void Choose(int number)
    {
        day = number;
        page = 0;
        panel = Panel.Seeds;
        available = GardenEntities.Progress.Available.ToArray();
        selected.Clear();
        if (day == GardenRun.Day) selected.AddRange(GardenRun.Deck.Where(available.Contains).Distinct().Take(5));
        if (selected.Count == 0)
        {
            selected.AddRange(available.Take(4));
            if (day > 1)
            {
                var seed = GardenEntities.Progress.Rewards(day-1).FirstOrDefault(n => available.Contains(n) && !selected.Contains(n));
                if (seed != null) selected.Add(seed);
            }
            selected.AddRange(available.Except(selected).Take(5 - selected.Count).ToArray());
        }
    }

    /// <summary>在指定中心点绘制带颜色叠加的菜单图像</summary>
    void Pic(string path, float x,float y,float w,float h,uint color = 0xffffffffu)
        => draw(0,path,x,y,w,h,0,color);
    /// <summary>用纯色矩形绘制菜单底板或选中状态</summary>
    void Box(float x,float y,float w,float h,uint color)
        => Pic("",x,y,w,h,color);
    /// <summary>在菜单坐标处绘制指定字号和颜色的文字</summary>
    void Text(string value,float x,float y,float size,uint color = Paper)
        => draw(1,value,x,y,510,70,size,color);
    /// <summary>根据资源名查找主菜单贴图路径</summary>
    string Art(string name) => Path.Combine(art,name + ".png");
    /// <summary>判断当前指针是否位于以给定点为中心的矩形内</summary>
    bool Over(float x,float y,float w,float h) => Math.Abs(px-x) <= w/2 && Math.Abs(py-y) <= h/2;
    /// <summary>消费一次有效点击，防止同一帧重复触发其他按钮</summary>
    bool Hit(bool hover)
    {
        if (!click || !hover) return false;
        click = false;
        return true;
    }
    /// <summary>绘制按钮的可用和悬停状态，返回本帧是否点击</summary>
    bool Button(string label,float x,float y,float w,float h = 62,bool primary = false,bool enabled = true)
    {
        bool hover = enabled && Over(x,y,w,h);
        Pic(Art(hover || primary ? "button_highlighted" : "button_normal"),x,y,w,h,enabled ? 0xffffffffu : 0x989993ffu);
        Text(label,x-3,y-3,Math.Min(25,h*.36f),!enabled ? 0xb2b4adffu : primary || hover ? Gold : Paper);
        return Hit(hover);
    }
    /// <summary>读取植物的本地化名称并限制显示长度</summary>
    static string Name(string id) => Short(GardenEntities.DisplayName(id), 16);

    /// <summary>根据可用宽度换行显示卡片简介或关卡提示</summary>
    void Explain(string text, float x, float y, int size)
    {
        const int columns = 27;
        int split = text.IndexOf('\n');
        if (split < 0 && text.Length > columns)
        {
            // 优先在逗号处断句，避免句号或末尾几个字独占一行
            int left = Math.Max(1, Math.Min(text.Length - columns, columns));
            int middle = Math.Min(columns, (text.Length + 1) / 2);
            split = middle;
            for (int i = left; i <= columns; i++)
                if ("，。；、".IndexOf(text[i - 1]) >= 0 && Math.Abs(i-middle) <= 6) split = i;
            if (split < columns && "，。；、！？".IndexOf(text[split]) >= 0) split++;
        }
        if (split >= 0)
        {
            string first = Short(text.Substring(0,split),columns);
            string last = text.Substring(split).TrimStart().Replace('\n',' ');
            text = first + "\n" + Short(last,columns);
        }
        Text(text, x, y, size, Gold);
    }

    /// <summary>超过显示长度时截断文字并追加省略号</summary>
    static string Short(string text,int max) => text.Length <= max ? text : text.Substring(0,max-1) + "…";

    /// <summary>绘制带倾斜角和悬停效果的菜单入口</summary>
    void Stone(string label, float x, float y, float w, float h, float angle, bool hover)
    {
        uint tint = hover ? 0xffdbffff : 0xc8cfceff;
        float shift = w/2 - 34;
        draw(0,Art("MenuCN")+"#1508,1,186,69",x+22,y+2,w-44,h,angle,tint);
        draw(0,Art("MenuCN")+"#1,409,71,62",x-shift,y-shift*.09f,70,h,angle,tint);
        Text(label,x,y+2,26,hover ? 0xffb5ffff : 0xf4e1baff);
    }

    /// <summary>绘制主界面，处理冒险、选关、图鉴与模组导入</summary>
    void Home(float t)
    {
        string cn = Art("MenuCN")+"#";
        Pic(cn+"1236,76,319,113",200,77,358,126);
        Text("植物大战僵尸",200,114,22);
        bool hover = Over(805,138,386,191);
        Pic(cn+(hover ? "664,0,321,224" : "352,0,312,227"),806,152,403,267);
        Text("1 - " + unlocked,791,61,20,Gold);
        if (Hit(hover)) Choose(unlocked);
        hover = Over(784,264,302,72);
        Stone("选择关卡",784,264,309,75,5,hover);
        if (Hit(hover)) panel = Panel.Levels;
        hover = Over(767,345,291,69);
        Stone("载入 Mod ZIP",767,345,297,71,5,hover);
        if (Hit(hover))
        {
            zip = GardenFilePicker.Pick();
            if (!string.IsNullOrEmpty(zip)) panel = Panel.Trust;
        }
        Text("已启用 " + GardenEntities.ModCount + " 个模组",763,417,17);
        int frame = (int)(t*15) % 25;
        Pic(Art("Shadow"),181,481,111,25);
        Pic(Art("flower" + frame),175,419,135,139);
        Pic(Art("Shadow"),328,507,135,27);
        Pic(Art("pea" + frame),319,435,155,155);
        hover = Over(506,471,150,163);
        Pic(cn+(hover ? "654,509,144,149" : "255,469,144,149"),506,471,153,158);
        if (Hit(hover))
        {
            book = GardenEntities.Progress.Cards;
            panel = Panel.Book;
            page = 0;
        }
        if (!string.IsNullOrEmpty(notice))
        {
            Box(533,562,1067,55,0x192235e8);
            Text(Short(notice,46),533,562,20);
        }
    }

    /// <summary>绘制植物种子卡及其价格和选中状态</summary>
    void Seed(string name, float x, float y, bool dim = false)
    {
        uint tint = dim ? 0x83858aff : 0xffffffffu;
        Pic(Art("CardSlot")+"#1,13,98,126",x,y,68,87,tint);
        Pic(GardenEntities.Texture(name),x,y-11,59,57,tint);
        Text(GardenEntities.Price(name).ToString(),x-9,y+32,16,dim ? 0xb9b8b4ff : Paper);
    }

    readonly JObject rig = new JObject();
    /// <summary>按资源包定义在关前预览区域组合敌人图层</summary>
    void Enemy(string key, float x, float y,float t)
    {
        float bob = (float)Math.Sin(t*3+x)*2;
        Pic(Art("Shadow"),x,y,89,25);
        if (key == "pole")
        {
            Pic(GardenEntities.Texture("core:pole"),x+7,y-65+bob,131,140);
            return;
        }
        if (key == "flag")
        {
            Box(x-37,y-90,5,136,0x6d421dff);
            Box(x-62,y-139+bob,50,39,0xc02d2dff);
            Pic(Art("ZombieHead"),x-62,y-139+bob,32,32);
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

    /// <summary>绘制选卡面板和本关敌人预览，确认后保存卡组</summary>
    bool Seeds(float t)
    {
        var level = days[day-1];
        Pic(Path.Combine(art,"Background_Day.jpg"),367,300,1400,600);
        Text((string)level["name"],833,41,28,Gold);
        var zombies = level["waves"].Children().SelectMany(w=>w.Children()).Select(z=>(string)z[2]).Distinct().ToArray();
        int[] xx = {827,967,763,917,818,980}, yy = {237,282,389,455,548,567};
        for (int i=0;i<xx.Length;i++) Enemy(zombies[i%zombies.Length],xx[i],yy[i],t);
        Pic(Art("MainPanel"),277,52,554,104);
        Text(level["sun"].ToString(),48,82,21);
        string hovered = "";
        for (int i=0;i<5;i++)
        {
            float x = 143+i*88;
            Box(x,51,73,91,0x3e1d1599);
            if (i >= selected.Count) continue;
            Seed(selected[i],x,51);
            if (Over(x,51,73,91)) hovered = selected[i];
            if (Hit(Over(x,51,73,91))) selected.RemoveAt(i);
        }
        Pic(Art("MainPanel")+"#79,0,366,87",290,350,580,497);
        Pic(Art("MenuCN")+"#2,622,366,36",289,133,550,53);
        for (int i=0;i<21 && i+page*21 < available.Length;i++)
        {
            string n = available[i+page*21];
            int x=56+77*(i%7), y=208+94*(i/7);
            bool hover=Over(x,y,71,90), active=selected.Contains(n);
            if (hover) { hovered = n; Box(x,y,74,92,Gold); }
            Seed(n,x,y,active);
            if (Hit(hover))
            {
                if (active) selected.Remove(n);
                else if (selected.Count < 5) selected.Add(n);
                else selected[4] = n;
            }
        }
        Text(hovered.Length > 0 ? Name(hovered) + "    ·    " + GardenEntities.Price(hovered) + " 阳光" :
            selected.Count == 5 ? "点击上方种子移除，或替换最后一张" : "已选 " + selected.Count + " / " + Math.Min(5,available.Length),
            289,470,19);
        string tip = (string)level["tip"];
        string info = hovered.Length > 0 ? GardenEntities.Description(hovered) : "";
        Explain(info.Length > 0 ? info : GardenEntities.Translate(tip,tip),289,504,17);
        if (Button("返回",107,554,140,52)) panel=Panel.Levels;
        if (available.Length <= 21 && Button("重选",470,554,130,52)) selected.Clear();
        if (available.Length > 21 && Button("换页",470,554,130,52)) page=(page+1)%((available.Length+20)/21);
        if (!Button("开始战斗",290,554,201,61,true,selected.Count>0)) return false;
        GardenRun.Day=day;
        GardenRun.Deck=selected.ToArray();
        return true;
    }

    /// <summary>分页显示植物图鉴和当前植物的本地化简介</summary>
    void Book()
    {
        string seed = book[page];
        Pic(Art("MenuParts")+"#656,174,181,177",533,299,670,512);
        Pic(Art("MenuCN")+"#1374,407,398,62",533,112,440,69);
        Pic(GardenEntities.Texture(seed),533,236,161,157);
        Text(Name(seed)+"    ·    "+GardenEntities.Price(seed)+" 阳光",533,342,25,Gold);
        Explain(GardenEntities.Description(seed),533,391,20);
        if (Button("上一张",365,465,145,56)) page=(page+book.Length-1)%book.Length;
        if (Button("返回",533,465,145,56,true)) panel=Panel.Home;
        if (Button("下一张",701,465,145,56)) page=(page+1)%book.Length;
    }

    /// <summary>按当前菜单页面处理本帧输入，返回是否切换到战斗场景</summary>
    internal bool Frame(float x,float y,bool pressed,bool escape,float t)
    {
        px = x;
        py = y;
        click = pressed;
        if (escape) panel = panel == Panel.Seeds ? Panel.Levels : Panel.Home;
        Pic(Path.Combine(art,"selector_main_background.jpg"),533.5f,300,1067,600);
        if (panel == Panel.Home) { Home(t); return false; }
        if (panel == Panel.Seeds) return Seeds(t);
        if (panel == Panel.Book) { Book(); return false; }

        Box(533,300,1067,600,0x122137aau);
        if (panel == Panel.Trust)
        {
            Pic(Art("dialog"),544,302,649,548);
            Text("载入本地模组",533,194,31,Gold);
            Text(Short(Path.GetFileName(zip),32),533,243,21);
            Text("模组可以运行 Python 脚本并读写本机文件",533,294,21);
            Text("请只安装你信任的文件",533,334,21,Gold);
            if (Button("取消",414,437,201)) panel = Panel.Home;
            if (Button("信任并载入",649,437,218,62,true))
            {
                try { notice = "已安装 " + GardenEntities.InstallZip(zip,packs,extras) + "，进入关卡时加载脚本"; }
                catch (Exception error) { notice = "载入失败  " + error.Message; Debug.LogWarning(notice); }
                panel = Panel.Home;
            }
            return false;
        }

        Box(533,299,976,548,0x46392bffu);
        Box(533,299,966,538,0xad9160ffu);
        Box(533,299,958,530,0x222937fcu);
        if (panel == Panel.Levels)
        {
            Text("白天冒险",533,87,37,Gold);
            Text("完成上一关，解锁新的草坪和种子",533,138,19);
            for (int i=0;i<days.Count;i++)
            {
                int cx = 181 + (i%5)*176, cy = 236 + (i/5)*139;
                bool open = i < unlocked;
                bool hover = open && Over(cx,cy,162,121);
                Box(cx,cy,162,121,hover ? Gold : open ? 0xb0bd84ffu : 0x59576affu);
                Box(cx,cy,156,115,open ? 0x3f644affu : 0x343744ffu);
                var rewards = GardenEntities.Progress.Rewards(i+1);
                if (!open) Text("未解锁",cx,cy-15,18,0xabaec4ffu);
                else if (rewards.Count == 0) Text(i < GardenEntities.Progress.Wins ? "已通关" : "挑战",cx,cy-15,18,Gold);
                else
                {
                    Pic(GardenEntities.Texture(rewards[0]),cx,cy-19,68,65);
                    if (rewards.Count > 1) Text("+" + (rewards.Count-1),cx+53,cy-19,17,Gold);
                }
                Text((string)days[i]["name"],cx,cy+34,17,open ? Paper : 0xabaec4ffu);
                if (Hit(hover)) Choose(i+1);
            }
            if (Button("返回主界面",533,501,233)) panel = Panel.Home;
            return false;
        }

        return false;
    }
}
