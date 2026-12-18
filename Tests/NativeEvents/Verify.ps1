#requires -Version 7.2
param([string]$RadishPack)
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
    static extern int garden_start(Dispatch cb,string lib,string scripts, GardenEntities.EntityCall entities, GardenScreen.ScreenCall screen, GardenEntities.CatalogCall catalog);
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
    static void ReceiveUi(int op,string path,float x,float y,float w,float h,float n,uint color) {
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
            m.Frame(780,264,true,false,0);
            m.Frame(357,236,true,false,0);
            if(m.Frame(290,554,true,false,0))throw new Exception("locked");
            m.Frame(181,236,true,false,0);
            if(!m.Frame(290,554,true,false,0) || GardenRun.Day!=1 || GardenRun.Deck.Single()!="core:pea")
                throw new Exception("day 1");
            GardenEntities.Progress.Win(GardenRun.Day);
            GardenRun.ChooseDay=2;
            m=new GardenMenu(ReceiveUi,assets,extras);
            if(!m.Frame(290,554,true,false,0) || GardenRun.Deck.Length!=2 || GardenRun.Day!=2)throw new Exception("unlock");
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
                if(garden_start(callback,runtime+"stdlib.zip","__ROOT__/Tests/NativeEvents",GardenEntities.Callback,GardenScreen.Callback,GardenEntities.CatalogCallback)==0)throw new Exception("radish startup");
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
                if(garden_start(callback,runtime+"stdlib.zip","__ROOT__/Tests/NativeEvents",GardenEntities.Callback,GardenScreen.Callback,GardenEntities.CatalogCallback)==0)throw new Exception("startup");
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
                if(garden_start(callback,runtime+"stdlib.zip","__ROOT__/Tests/NativeEvents",GardenEntities.Callback,GardenScreen.Callback,GardenEntities.CatalogCallback)==0)throw new Exception("day "+day);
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
$types = $events + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenSqlite.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenStore.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenOutcome.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenTransport.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenTextBoards.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenActors.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenServices.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenDrawing.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenModApi.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenProgress.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenSprites.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenMenu.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenZip.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenBoard.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenEntityEvents.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenPacks.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenCatalog.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenEntities.cs) + (Get-Content -Raw -Encoding utf8 Assets/Garden/GardenScreen.cs) + $nativeCheck
$merged = "using SQLite;using System.Net;using System.Net.Sockets;using System.IO.Compression;using System.Globalization;using Newtonsoft.Json;using Newtonsoft.Json.Linq;using System.Text;using System.Linq;using System;using System.IO;using System.Collections.Generic;using System.Runtime.InteropServices;using UnityEngine;`n" + ($types -replace '(?m)^using [\w.]+;\r?\n','') + $stub
$merged = $merged.Replace('"GardenNative"', '"__ROOT__/Assets/Plugins/x86_64/GardenNative.dll"')
$merged = $merged.Replace('__ROOT__', (Get-Location).Path.Replace('\','/'))
Add-Type -CompilerOptions "/nowarn:1701,1702" -TypeDefinition $merged -ReferencedAssemblies $sqlite,System.Threading,System.ComponentModel.Primitives,System.Net.NetworkInformation,System.Net.Sockets,System.Net.Primitives,System.Net.NameResolution,netstandard,System.IO.Compression,System.IO.Compression.ZipFile,System.Text.Json,System.Collections,System.Console,System.Runtime.InteropServices,System.Memory,System.Text.Encodings.Web,System.Linq,System.Linq.Expressions,System.ComponentModel.TypeConverter,System.ObjectModel,System.Data.Common,([Newtonsoft.Json.Linq.JObject].Assembly.Location) -ErrorAction Stop
$previousPack = $env:GARDEN_TEST_RADISH
try {
    $env:GARDEN_TEST_RADISH = if ($RadishPack) { (Resolve-Path -LiteralPath $RadishPack).Path } else { $null }
    [GardenProbe]::Run()
} finally { $env:GARDEN_TEST_RADISH = $previousPack }
