#requires -Version 7.2
param([string]$RadishPack,[switch]$Tcp,[switch]$Lan)
# 从工程根目录运行。只在内存编译测试宿主，沿用项目的原生桥接和嵌入式 CPython。
# 用替身接收绘图、日志和音频指令。触摸输入与分辨率由测试注入。
$ErrorActionPreference = "Stop"
if ((Get-Location).Path -ne (Resolve-Path "$PSScriptRoot/../..").Path) {throw "请从 Unity 工程根目录运行测试"}
$nativeCheck = @'
using System;
using System.Runtime.InteropServices;
using System.IO;
public static class GardenProbe {
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode)]
    static extern IntPtr LoadLibraryExW(string path, IntPtr file, uint flags);

    delegate void Dispatch(int op, IntPtr ptr,float x, float y,float w,float h,float n,uint color);
    [DllImport("__ROOT__/Assets/Plugins/x86_64/GardenNative.dll")]
    static extern int garden_start_typed(Dispatch cb,string lib,string scripts, GardenEntities.EntityCall entities);
    [DllImport("__ROOT__/Assets/Plugins/x86_64/GardenNative.dll")]
    static extern int garden_frame(float dt, float x,float y,int key);
    [DllImport("__ROOT__/Assets/Plugins/x86_64/GardenNative.dll")]
    static extern void garden_stop();
    static readonly Dispatch callback=Receive;
    static int rewards;
    static void Receive(int op,IntPtr ptr,float x,float y,float w,float h,float n,uint color) {
        if(op>=3){
            string msg=Marshal.PtrToStringUTF8(ptr);
            if(!msg.StartsWith("SunBonus"))Console.WriteLine("op"+op+" "+msg);
            if(msg=="SunBonus: +25")rewards++;
        }
    }
    static readonly List<string> frames = new List<string>();
    static readonly HashSet<string> menuImages = new HashSet<string>();
    static readonly List<string> menuSounds = new List<string>();
    static readonly List<string> menuLabels = new List<string>();
    static void ReceiveUi(int op,string path,float x,float y,float w,float h,float n,uint color) {
        if(op==0 && !string.IsNullOrEmpty(path))menuImages.Add(Path.GetFileName(path.Split('#')[0]));
        if(op==2)menuSounds.Add(path);
        if(op==9 || op==12)menuLabels.Add(path);
        if(op==0 && !string.IsNullOrEmpty(path) && path.StartsWith(Environment.GetEnvironmentVariable("GARDEN_TEST_RADISH") ?? ":",StringComparison.OrdinalIgnoreCase)){
            string frame=Path.GetFileNameWithoutExtension(path);
            if(frame.StartsWith("jab") || frame.StartsWith("idle"))frames.Add(frame);
        }
        if(op==0 && path!="" && !File.Exists(path.Split('#')[0])) throw new Exception("UI file missing: "+path);
    }
    static void TestMenu(string assets) {
        var root = Path.Combine(Path.GetTempPath(),"garden-test-" + Guid.NewGuid().ToString("N"));
        string extras = Path.Combine(root,"Mods"), archive = Path.Combine(root,"test.zip");
        try {
            Directory.CreateDirectory(extras);
            string packs=assets+"Packs";
            foreach (string path in new[]{"../outside","/abs","C:/abs","a/../../x","/bad","bad:stream","con","z/m.txt","ok","ok"}) {
                using(var z = ZipFile.Open(archive,ZipArchiveMode.Create)){
                    using(var w = new StreamWriter(z.CreateEntry("manifest.json").Open()))
                        w.Write("{\"namespace\":\"test_zip\",\"format_version\":1}");
                    using(var lang=new StreamWriter(z.CreateEntry("resource_pack/texts/zh_CN.lang").Open())){
                        lang.WriteLine("\uFEFF## 语言文件");
                        lang.WriteLine("entity.core:pea.name=测试=豌豆\t#");
                        lang.WriteLine("entity.core:pea.description=命中 #1  ## 注释");
                    }
                    z.CreateEntry(path);
                    if(path=="z/m.txt") z.CreateEntry("Z/M.txt");
                }
                bool expectSuccess = path=="ok" && !Directory.Exists(Path.Combine(extras,"test_zip"));
                bool success = false;
                try { GardenEntities.InstallZip(archive,packs,extras); success = true; } catch(InvalidDataException){}
                if (success != expectSuccess || File.Exists(Path.Combine(root,"outside"))) throw new Exception("zip: "+path);
                File.Delete(archive);
            }
            var m = new GardenMenu(ReceiveUi,assets,extras);
            if(GardenEntities.DisplayName("core:pea")!="测试=豌豆" ||
               GardenEntities.Description("core:pea")!="命中 #1  " ||
               GardenEntities.DisplayName("missing:plant")!="missing:plant" ||
               GardenEntities.Description("missing:plant")!="")throw new Exception("language lookup");
            m.Frame(308,529,true,false,0);
            m.Frame(309,150,true,false,0);
            m.Frame(509,36,true,false,0);
            m.Frame(309,150,true,false,0);
            m.Frame(0,0,false,false,.35f);
            if(!menuImages.Contains("pot_top_dark.png") || !menuImages.Contains("ZenGarden_wateringcan3.png") ||
               !menuImages.Any(name=>name.StartsWith("ZenGarden_wateringcan_water")) || !menuSounds.Contains("watering"))
                throw new Exception("watering animation");
            m.Frame(398,36,true,false,0);
            m.Frame(309,150,true,false,0);
            m.Frame(398,149,true,false,0);
            var pots=JObject.Parse(GardenStore.Read("Garden.Greenhouse","{}"));
            if(pots["1"]!=null || (string)pots["2"]["plant"]!="core:pea" || pots["2"]["watered"]==null)
                throw new Exception("greenhouse");
            m.Frame(986,36,true,false,0);
            m.Frame(772,209,true,false,0);
            if(!menuLabels.Contains("迷你游戏暂未开放") || menuSounds.Last()!="unable")throw new Exception("locked mode");
            m.Frame(805,118,true,false,0);
            if(!menuSounds.Contains("crazydave") || !menuSounds.Contains("graveButtonClick") ||
               menuSounds.Last()!="chooseyourseeds")throw new Exception("menu music or adventure");
            m.Frame(233,160,true,false,0);
            if(m.Frame(408,539,true,false,0))throw new Exception("empty deck");
            m.Frame(233,160,true,false,0);
            if(menuSounds.Last()!="seedLift")throw new Exception("seed sound");
            m.Frame(989,32,true,false,0);
            m.Frame(533,502,true,false,0);
            m.Frame(132,508,true,false,0);
            m.Frame(357,236,true,false,0);
            if(m.Frame(408,539,true,false,0))throw new Exception("locked");
            m.Frame(181,236,true,false,0);
            m.Frame(252,539,true,false,0);
            m.Frame(298,413,true,false,0);
            if(!menuLabels.Contains("测试=豌豆"))throw new Exception("plant guide");
            m.Frame(425,581,true,false,0);
            if(!menuLabels.Contains("普通僵尸"))throw new Exception("enemy guide");
            foreach(var file in new[]{"Almanac_IndexBack.jpg","Almanac_PlantCard.png","Almanac_ZombieCard.png",
                "SeedChooser_Background.png","SeedChooser_Button_Disabled.png","SeedPacket_Larger.png",
                "seed_cached_0.png","zombie_cached_0.png"})
                if(!menuImages.Contains(file))throw new Exception("Missing menu image: "+file);
            m.Frame(851,566,true,false,0);
            if(!m.Frame(408,539,true,false,0) || GardenRun.Day!=1 || GardenRun.Deck.Single()!="core:pea")
                throw new Exception("day 1");
            GardenEntities.Progress.Win(GardenRun.Day);
            GardenRun.ChooseDay=2;
            m=new GardenMenu(ReceiveUi,assets,extras);
            if(!m.Frame(408,539,true,false,0) || GardenRun.Deck.Length!=2 || GardenRun.Day!=2)throw new Exception("unlock");
            if(GardenEntities.Progress.Unlock("core:flower") || GardenEntities.Progress.Unlock("core:walker"))
                throw new Exception("invalid / duplicate unlock");
            GardenEntities.Progress.Win(1);
            if(GardenEntities.Progress.UnlockMessage!=null)throw new Exception("repeated reward");
            PlayerPrefs.Reset();
            PlayerPrefs.SetInt("Garden.Day.Wins",3);
            PlayerPrefs.SetString("Garden.ExtraData","{\"old\":1}");
            PlayerPrefs.SetString("Garden.Config.save.legacy","{\"migrated\":true}");
            NewSave();
            if(GardenStore.Read("Garden.ExtraData","")!="{\"old\":1}" ||
               GardenStore.Read("Garden.Config.save.legacy","")!="{\"migrated\":true}")throw new Exception("old save migration");
            PlayerPrefs.Reset();
            GardenStore.Open(saves);
            if(GardenStore.Read("Garden.Config.save.legacy","")!="{\"migrated\":true}")throw new Exception("config overwrite");
            string rewardsFile=Path.Combine(extras,"test_zip/behavior_pack/level_rewards.json");
            Directory.CreateDirectory(Path.GetDirectoryName(rewardsFile));
            File.WriteAllText(rewardsFile,@"{""identifier"":""core:day_3"",""rewards"":{""unlock_plants"":[""core:torch"",""core:torch""]}}");
            GardenEntities.Prepare(packs,extras);
            if(!GardenEntities.Progress.Available.SequenceEqual(new[]{"core:pea","core:flower","core:cherry","core:nut","core:torch"}))
                throw new Exception("old save and late mod grant");
            File.Delete(rewardsFile);
            GardenEntities.Prepare(packs,extras);
            if(!GardenEntities.Progress.IsUnlocked("core:torch"))throw new Exception("independent plant save");
            PlayerPrefs.Reset(); NewSave();
            GardenRun.Day=1;
            GardenRun.Deck=new[]{"core:torch","core:pea"};
            GardenEntities.Prepare(packs,extras);
            if(GardenEntities.CardCount!=1)throw new Exception("locked card admitted");
            File.WriteAllText(rewardsFile,@"{""identifier"":""core:day_3"",""rewards"":{""unlock_plants"":[""missing:seed""]}}");
            GardenEntities.Prepare(packs,extras);
            if(GardenEntities.ModCount!=0 || GardenEntities.Progress.Available.Single()!="core:pea")
                throw new Exception("invalid reward fallback");
            PlayerPrefs.Reset(); NewSave();
            GardenRun.Day=0;
            GardenRun.Deck=Array.Empty<string>();
            GardenEntities.Clear();
            if(GardenEntities.DisplayName("core:pea")!="core:pea")throw new Exception("stale translations");
            Console.WriteLine("PASS: menu, localization, unlocks, deck, archive paths and duplicates");
        } finally { if(Directory.Exists(root)) Directory.Delete(root,true); }
    }
    static string saves;
    static void NewSave(){
        saves=Path.Combine(Path.GetTempPath(),"GardenProbe-"+Guid.NewGuid().ToString("N"));
        GardenStore.Open(saves);
    }
    // 通过真实解释器验证暂停时仍可处理控制台命令
    static string ExecuteConsole(bool server,string source,bool success=true){
        string result=null;
        bool ok=false;
        GardenTransport.RunConsole(server,source,(passed,text)=>{ok=passed; result=text;});
        for(int i=0;i<500 && result==null;i++){
            if(garden_frame(0,0,0,-2)==0)throw new Exception("console frame");
            Thread.Sleep(10);
        }
        if(result==null || ok!=success)throw new Exception("console "+source+" -> "+result);
        return result;
    }
    static void TestConsole(){
        string client=ExecuteConsole(false,"import os\nvalue = 37\nprint('客户端', os.getpid(), levelId, clientApi.GetLevelId())");
        string server=ExecuteConsole(true,"import os\nprint('服务端', os.getpid(), levelId, serverApi.GetLevelId())");
        if(!client.StartsWith("客户端 "+Process.GetCurrentProcess().Id+" ") ||
           !server.StartsWith("服务端 ") || server.Split(' ')[1]==client.Split(' ')[1])throw new Exception(client+server);
        if(ExecuteConsole(false,"import time, unicodedata\ntime.sleep(0.01)\nprint(unicodedata.east_asian_width('中'))").Trim()!="W" ||
           !ExecuteConsole(false,"print('中文'); 1/0",false).Contains("ZeroDivisionError") ||
           !ExecuteConsole(true,"import time\ntime.sleep(3.1)",false).Contains("TimeoutError") ||
           !ExecuteConsole(true,"value",false).Contains("NameError") ||
           !ExecuteConsole(false,"import mod.server.extraServerApi",false).Contains("ModuleNotFoundError") ||
           !ExecuteConsole(true,"print('先输出')\n1/0",false).Contains("先输出\nTraceback") ||
           !ExecuteConsole(false,"if :",false).Contains("SyntaxError") ||
           !ExecuteConsole(true,"raise SystemExit(3)",false).Contains("SystemExit") ||
           !ExecuteConsole(true,"import logging, sys\nlogging.info('日志')\nprint('错误流', file=sys.stderr)").Contains("日志\n错误流") ||
           !ExecuteConsole(false,"print('x'*20000)").Contains("输出已截断") ||
           ExecuteConsole(false,"value+5").Trim()!="42" || ExecuteConsole(true,"6*7").Trim()!="42")
            throw new Exception("console checks");
        Console.WriteLine("PASS console process isolation, output, errors and recovery");
    }
    /// <summary>
    /// 推进测试房主的网络和真实客户端一帧
    /// </summary>
    static void PumpLobby()
    {
        GardenTransport.Room.Pump();
        if(garden_frame(.016f,0,0,0)==0)throw new Exception("联机测试帧失败");
        Thread.Sleep(12);
    }

    /// <summary>
    /// 通过指定地址或自动发现连接当前测试房间
    /// </summary>
    /// <param name="ip">房主地址，留空使用自动发现</param>
    /// <param name="level">房主的关卡编号</param>
    /// <returns>已完成握手的访客连接</returns>
    static GardenTransport.Endpoint JoinTest(string ip,string level)
    {
        using var request=new GardenLan.Dial(ip,GardenTransport.Room.Port,level,GardenLan.Catalog(),false);
        for(int i=0;i<700;i++){
            PumpLobby();
            var link=request.Poll();
            if(link!=null)return link;
        }
        throw new Exception("未连接房主");
    }

    /// <summary>
    /// 验证玩家事件、共享扣费、重复种植拒绝、退出及会话隔离
    /// </summary>
    public static void Lan()
    {
        string assets="__ROOT__/Assets/StreamingAssets/";
        string runtime=assets+"Runtime/win-x64/";
        if(LoadLibraryExW(runtime+"python313.dll",IntPtr.Zero,8)==IntPtr.Zero)throw new Exception("load");
        if(LoadLibraryExW("__ROOT__/Assets/Plugins/x86_64/sqlite3.dll",IntPtr.Zero,8)==IntPtr.Zero)throw new Exception("sqlite");
        NewSave();
        try {
            string mods=Directory.CreateDirectory(Path.Combine(saves,"Mods")).FullName;
            GardenScreen.Init(ReceiveUi,assets);
            GardenRun.Day=0;
            GardenEntities.Prepare(assets+"Packs",mods);
            var room=GardenTransport.Room=new GardenLan(packet=>GardenTransport.Post(false,packet));
            string scripts=GardenPeer.Start(assets,saves,"test",true);
            if(garden_start_typed(callback,runtime+"stdlib.zip",scripts,GardenEntities.Callback)==0)throw new Exception("启动失败");
            for(int i=0;i<45;i++)PumpLobby();
            ExecuteConsole(true,"events=[]\ngame=serverApi.GetSystem('core','game')\nfor name in ('AddServerPlayerEvent','ClientLoadAddonsFinishServerEvent','PlayerIntendLeaveServerEvent','DelServerPlayerEvent','PlantAfterEvent'):\n    game.ListenForEvent('pvz','engine',name,game,lambda d,n=name: events.append((n,d.get('playerId',d.get('id')))))");
            bool refused=false;
            try { using var wrong=JoinTest("127.0.0.1","wrong"); }
            catch(InvalidDataException){refused=true;}
            if(!refused)throw new Exception("错误关卡未被拒绝");
            using(var guest=JoinTest("",room.Level)){
                guest.Send(new JArray("ready"));
                bool placed=false, rejected=false;
                int slot=-1, startSun=0, sent=0;
                for(int i=0;i<280;i++){
                    PumpLobby();
                    foreach(JArray packet in guest.Receive()){
                        if((string)packet[0]=="result"){
                            if((bool)packet[1])placed=true; else rejected=true;
                            continue;
                        }
                        var state=(JObject)packet[1];
                        GardenEntities.ValidateGuestState(state);
                        if(!state["players"].Values<string>().Contains("guest:1"))continue;
                        if(slot<0){
                            slot=state["board"]["deck"].Values<string>().ToList().IndexOf("core:pea");
                            startSun=(int)state["sun"];
                            guest.Send(new JArray("plant",slot,1,3));
                            sent=i;
                        }
                        if(placed && i>sent+10 && !rejected){
                            if((int)state["sun"]!=startSun-100 ||
                                !state["units"].Any(u=>(string)u["name"]=="core:pea" && (int)u["row"]==1 && (int?)u["col"]==3))
                                throw new Exception("种植快照与扣费错误");
                            guest.Send(new JArray("plant",slot,1,3));
                            sent=i;
                        }
                    }
                    if(rejected)break;
                }
                if(!placed || !rejected || room.Players!=2)throw new Exception("种植流程失败 "+placed+" "+rejected);
                guest.Send(new JArray("console",1,"pass"));
                for(int i=0;i<15;i++)PumpLobby();
                if(room.Players!=1)throw new Exception("访客协议越界");
            }
            string events=ExecuteConsole(true,"print(events,serverApi.GetPlayerList())");
            Console.WriteLine(events);
            foreach(string name in new[]{"AddServerPlayerEvent","ClientLoadAddonsFinishServerEvent","PlayerIntendLeaveServerEvent","DelServerPlayerEvent","PlantAfterEvent"})
                if(!events.Contains("('"+name+"', 'guest:1')"))throw new Exception("事件缺失 "+name);
            if(!events.Trim().EndsWith("['local:1']"))throw new Exception("退出名单错误");
            using(var guest=JoinTest("127.0.0.1",room.Level)){
                guest.Send(new JArray("ready"));
                for(int i=0;i<10;i++)PumpLobby();
                if(room.Players!=2)throw new Exception("直接加入失败");
            }
            for(int i=0;i<10;i++)PumpLobby();
            if(room.Players!=1)throw new Exception("断开未清理");
            Console.WriteLine("PASS LAN");
            garden_frame(0,0,0,-1);
        } finally {
            GardenTransport.Room?.Dispose();
            GardenTransport.Room=null;
            garden_stop(); GardenPeer.Stop(); GardenEntities.Clear(); GardenStore.Close();
        }
    }
    public static void Tcp(){
        string assets="__ROOT__/Assets/StreamingAssets/";
        string runtime=assets+"Runtime/win-x64/";
        if(LoadLibraryExW(runtime+"python313.dll",IntPtr.Zero,8)==IntPtr.Zero)throw new Exception("load");
        if(LoadLibraryExW("__ROOT__/Assets/Plugins/x86_64/sqlite3.dll",IntPtr.Zero,8)==IntPtr.Zero)throw new Exception("sqlite");
        NewSave();
        try {
            string mods=Directory.CreateDirectory(Path.Combine(saves,"Mods")).FullName;
            string source="__ROOT__/Tests/NativeEvents/TcpPack";
            foreach(string file in Directory.GetFiles(source,"*",SearchOption.AllDirectories)){
                string dest=Path.Combine(mods,"probe",Path.GetRelativePath(source,file));
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                File.Copy(file,dest);
            }
            foreach(string name in new[]{"PvZ-Interfaces.md","PvZ-Interfaces.en.md"})
                File.Copy(Path.Combine("__ROOT__/Docs",name),Path.Combine(mods,"probe",name));
            GardenScreen.Init(ReceiveUi,assets);
            GardenRun.Day=0;
            GardenEntities.Prepare(assets+"Packs",mods);
            string scripts=GardenPeer.Start(assets,saves,"test",true);
            if(garden_start_typed(callback,runtime+"stdlib.zip",scripts,GardenEntities.Callback)==0)throw new Exception("client startup");
            TestConsole();
            for(int i=0;i<135;i++){
                if(garden_frame(1f/60f,214,128,i==35 || i==65 ? 5 : 0)==0)throw new Exception("frame "+i);
                Thread.Sleep(15);
            }
            if(garden_frame(0,0,0,-1)==0)throw new Exception("shutdown");
        } finally { garden_stop(); GardenPeer.Stop(); GardenEntities.Clear(); GardenStore.Close(); }
        string[] server=File.ReadAllLines(Path.Combine(saves,"Mods/probe/server.txt"));
        string[] client=File.ReadAllLines(Path.Combine(saves,"Mods/probe/client.txt"));
        Console.WriteLine("server "+string.Join(",",server)+" client "+string.Join(",",client));
        if(server[0]==client[0] || !new[]{"AddServerPlayerEvent","ClientLoadAddonsFinishServerEvent",
            "OnMobHitMobServerEvent","roundtrip","LevelFinishedEvent","instant","expired","projectile","PlayerIntendLeaveServerEvent","DelServerPlayerEvent"}.All(server.Contains)
            || !new[]{"joined","hit","mirror","removed","won"}.All(client.Contains))throw new Exception("TCP probe failed");
        Console.WriteLine("PASS TCP");
    }
    public static void Run(){
        string assets="__ROOT__/Assets/StreamingAssets/";
        string runtime=assets+"Runtime/win-x64/";
        if(LoadLibraryExW(runtime+"python313.dll",IntPtr.Zero,8)==IntPtr.Zero)throw new Exception("load");
        if(LoadLibraryExW("__ROOT__/Assets/Plugins/x86_64/sqlite3.dll",IntPtr.Zero,8)==IntPtr.Zero)throw new Exception("sqlite");
        NewSave();
        string radish = Environment.GetEnvironmentVariable("GARDEN_TEST_RADISH");
        if(!string.IsNullOrEmpty(radish)){
            GardenScreen.Init(ReceiveUi, assets);
            GardenRun.Day=0;
            try {
                GardenEntities.LoadRadish(assets+"Packs/core",radish);
                if(garden_start_typed(callback,runtime+"stdlib.zip","__ROOT__/Tests/NativeEvents",GardenEntities.Callback)==0)throw new Exception("radish startup");
                if(garden_frame(0,0,0,-1)==0)throw new Exception("radish shutdown");
                var punches=frames.Where(f=>f.StartsWith("jab")).ToList();
                var clip=Enumerable.Range(0,18).Select(i=>"jab"+i).ToList();
                if(!punches.SequenceEqual(clip.Concat(clip)) || !frames.Last().StartsWith("idle"))
                    throw new Exception("Incorrect frames "+string.Join(",",frames));
                Console.WriteLine("PASS: two complete punches and idle: "+string.Join(",",frames));
            } finally { garden_stop(); GardenEntities.Clear(); GardenStore.Close(); }
            return;
        }
        TestMenu(assets);
        GardenScreen.Init(ReceiveUi, assets);
        for(int cycle=0;cycle<2;cycle++){
            rewards=0;
            try {
                GardenEntities.Prepare(assets+"Packs","__ROOT__/ExampleMods");
                if(garden_start_typed(callback,runtime+"stdlib.zip","__ROOT__/Tests/NativeEvents",GardenEntities.Callback)==0)throw new Exception("startup");
                if(GardenEvents.AllowAudio("Music_Day",-1) || GardenEvents.AllowAudio("fire",.4f))throw new Exception("audio cancel");
                GardenEvents.MusicStopped("Music_Day");
                GardenEvents.InputFrame(800,600,50,50,0,true,true,false,false);
                if(GardenEvents.InputFrame(900,600,50,50,.1f,false,false,true,false))throw new Exception("tap cancel");
                GardenEvents.InputFrame(900,600,50,50,0,true,true,false,false);
                if(!GardenEvents.InputFrame(900,600,50,50,.45f,false,true,false,false))throw new Exception("hold");
                if(GardenEvents.InputFrame(900,600,50,50,.45f,false,true,false,false))throw new Exception("repeat hold");
                GardenEvents.InputFrame(900,600,50,50,0,false,false,true,false);
                for(int i=0;i<60;i++)if(garden_frame(1f/60f,0,0,i==0?5:0)==0)throw new Exception("tick");
                if(rewards==0 || garden_frame(0,0,0,-1)==0)throw new Exception("shutdown");
            } finally{garden_stop();}
        }
        GardenStore.Close();
        GardenStore.Open(saves);
        if(GardenStore.Read("Garden.Config.global.test_1","")!="{\"a\":1}")throw new Exception("config persistence");
        Console.WriteLine("2 native lifecycles passed");
        PlayerPrefs.Reset(); NewSave();
        var days=JArray.Parse(File.ReadAllText(assets+"Packs/core/behavior_pack/day.json"));
        for(int day=1;day<=days.Count;day++){
            GardenRun.Day=day;
            try {
                GardenEntities.Prepare(assets+"Packs","__ROOT__/Tests");
                GardenRun.Deck=GardenEntities.Progress.Available.Take(5).ToArray();
                if(garden_start_typed(callback,runtime+"stdlib.zip","__ROOT__/Tests/NativeEvents",GardenEntities.Callback)==0)throw new Exception("day "+day);
                if(garden_frame(0,0,0,-1)==0)throw new Exception("day shutdown");
            } finally { garden_stop(); GardenEntities.Clear(); }
        }
    }
}
'@
$stub = @'
internal static partial class GardenEntities {
    /// <summary>只载入指定的测试模组，避免执行同目录的其他模组</summary>
    internal static void LoadRadish(string core,string pack) {
        coreFolder=core;
        LoadPacks(new [] {core,pack});
    }
}
internal static class GardenFilePicker { public static string Pick()=>null; }
namespace UnityEngine {
    static class PlayerPrefs {
        static int v;
        static Dictionary<string,string> data=new Dictionary<string,string>();
        public static string GetString(string key,string fallback) => data.TryGetValue(key,out var s)?s:fallback;
        public static void SetString(string key,string value){data[key]=value;}
        public static void Reset(){v=0; data.Clear();}
         public static int GetInt(string key,int d)=>v; public static void SetInt(string key,int value){v=value;} public static void Save(){} }
    static class Mathf { public static int Clamp(int v,int min,int max)=>Math.Clamp(v,min,max); }
}
namespace AOT { public class MonoPInvokeCallbackAttribute : System.Attribute {public MonoPInvokeCallbackAttribute(System.Type t) {}}}
namespace UnityEngine {
    public class Debug {public static void LogWarning(string msg){System.Console.WriteLine(msg);}public static void LogException(System.Exception e){System.Console.WriteLine(e.ToString());}}
    public class JsonUtility {static System.Text.Json.JsonSerializerOptions options=new System.Text.Json.JsonSerializerOptions{IncludeFields=true}; public static T FromJson<T>(string data){return System.Text.Json.JsonSerializer.Deserialize<T>(data,options);}}
}
'@
$events = (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenEvents.cs).Replace('"GardenNative"', '"__ROOT__/Assets/Plugins/x86_64/GardenNative.dll"')
$sqlite = (Resolve-Path Assets/Plugins/SQLiteNet.dll).Path
[void][Reflection.Assembly]::LoadFrom($sqlite)
$types = $events + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenSqlite.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenStore.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenOutcome.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenLan.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenTransport.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenTextBoards.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenActors.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenServices.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenDrawing.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenValues.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenModApi.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenProgress.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenSprites.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenLayout.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenMenu.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenZip.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenBoard.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenEntityEvents.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenPacks.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenCatalog.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenEntities.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenScreen.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenScripts.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenPeer.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenSession.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenEffects.cs) + $nativeCheck
$merged = "using System.Threading;using Process=System.Diagnostics.Process;using ProcessStartInfo=System.Diagnostics.ProcessStartInfo;using Stopwatch=System.Diagnostics.Stopwatch;using SQLite;using System.Net;using System.Net.Sockets;using System.IO.Compression;using System.Globalization;using Newtonsoft.Json;using Newtonsoft.Json.Linq;using System.Text;using System.Linq;using System;using System.IO;using System.Collections.Generic;using System.Runtime.InteropServices;using UnityEngine;`n" + ($types -replace '(?m)^using [\w.]+;\r?\n','') + $stub
$merged = $merged.Replace('"GardenNative"', '"__ROOT__/Assets/Plugins/x86_64/GardenNative.dll"')
$merged = $merged.Replace('"GardenApi"', '"__ROOT__/Assets/Plugins/x86_64/GardenApi.dll"')
$merged = $merged.Replace('__ROOT__', (Get-Location).Path.Replace('\','/'))
Add-Type -CompilerOptions "/nowarn:1701,1702","/define:GARDEN_FIXTURE" -TypeDefinition $merged -ReferencedAssemblies $sqlite,Microsoft.Win32.Primitives,System.Security.Cryptography,System.Diagnostics.Process,System.Collections.Specialized,System.Threading.Thread,System.Threading,System.ComponentModel.Primitives,System.Net.NetworkInformation,System.Net.Sockets,System.Net.Primitives,System.Net.NameResolution,netstandard,System.IO.Compression,System.IO.Compression.ZipFile,System.Text.Json,System.Collections,System.Console,System.Runtime.InteropServices,System.Memory,System.Text.Encoding.Extensions,System.Text.Encodings.Web,System.Linq,System.Linq.Expressions,System.ComponentModel.TypeConverter,System.ObjectModel,System.Data.Common,([Newtonsoft.Json.Linq.JObject].Assembly.Location) -ErrorAction Stop
$previousPack = $env:GARDEN_TEST_RADISH
try {
    $env:GARDEN_TEST_RADISH = if ($RadishPack) { (Resolve-Path -LiteralPath $RadishPack).Path } else { $null }
    if ($Lan) { [GardenProbe]::Lan() } elseif ($Tcp) { [GardenProbe]::Tcp() } else { [GardenProbe]::Run() }
} finally { $env:GARDEN_TEST_RADISH = $previousPack }
