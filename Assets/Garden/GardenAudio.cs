using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public sealed partial class GardenHost
{
    sealed class Voice
    {
        public string Id, Name;
        public AudioSource Source;
        public JToken Owner;
        public double X,Y;
        public bool Background, Spatial, Loading;
        public float Volume, Fade, Remaining, MaxDistance;
        public AudioClip Download;
    }
    readonly Dictionary<string,Voice> voices=new Dictionary<string,Voice>();
    readonly Dictionary<string,JObject> definitions=new Dictionary<string,JObject>();
    int voiceId;
    bool mutedOrigin;

    /// <summary>
    /// 从已加载资源包解析音频索引，只接受位于本包内的本地音频文件
    /// </summary>
    void IndexSounds()
    {
        definitions.Clear();
        foreach (string root in GardenEntities.ResourceFolders)
        {
            string path=Path.Combine(root,"sounds","sound_definitions.json");
            if (!File.Exists(path)) path=Path.Combine(root,"sound_definitions.json");
            if (!File.Exists(path)) continue;
            try
            {
                var json=JObject.Parse(File.ReadAllText(path));
                foreach (var pair in ((json["sound_definitions"] as JObject) ?? json).Properties())
                {
                    if (!(pair.Value is JObject def) || !(def["sounds"] is JArray list) || list.Count==0) continue;
                    var item=list[0] as JObject ?? new JObject { ["name"]=list[0] };
                    string file=Path.GetFullPath(Path.Combine(root,(string)item["name"]));
                    if (!file.StartsWith(Path.GetFullPath(root)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)) continue;
                    string found=new[]{file,file+".ogg",file+".wav",file+".mp3"}.FirstOrDefault(File.Exists);
                    if (found==null) continue;
                    item["file"]=found;
                    item["category"]=def["category"];
                    item["max_distance"]=def["max_distance"] ?? 16;
                    definitions[pair.Name]=item;
                }
            }
            catch (Exception e) { Debug.LogWarning("音频配置读取失败 "+path+" "+e.Message); }
        }
    }

    /// <summary>
    /// 处理客户端音频组件，场景音效和 UI 音效返回实例编号，背景音乐和控制命令返回布尔值
    /// </summary>
    /// <param name="op">播放、停止、切换循环或控制原生音乐的方法名</param>
    /// <param name="a">按接口顺序传入的参数，位置和实体偏移均为二维</param>
    /// <returns>音效播放返回实例编号或失败代码，音乐播放及控制操作返回执行结果</returns>
    JToken AudioCommand(string op,JArray a)
    {
        if (op=="DisableOriginMusic")
        {
            mutedOrigin=(bool)a[0];
            if (mutedOrigin) music.Pause();
            else if (!voices.Values.Any(v=>v.Background)) music.UnPause();
            return true;
        }
        if (op.StartsWith("Play",StringComparison.Ordinal))
            return PlayVoice(a,op=="PlayGlobalCustomMusic",op=="PlayCustomMusic");
        string key=(string)a[0];
        bool byId=op.EndsWith("ById",StringComparison.Ordinal);
        bool stop=op.StartsWith("Stop",StringComparison.Ordinal);
        float delay=stop ? (float)a[1] : 0;
        if (delay<0) return false;
        bool changed=false;
        foreach (var v in voices.Values.Where(v=>(byId?v.Id:v.Name)==key).ToArray())
        {
            changed=true;
            if (!stop) v.Source.loop=(bool)a[1];
            else if (delay==0 || v.Loading) Finish(v);
            else
            {
                float left=v.Source.loop ? delay : (v.Source.clip.length-v.Source.time)/Mathf.Max(.001f,v.Source.pitch);
                v.Fade=v.Remaining=Mathf.Min(delay,left);
                if (v.Fade<=0) Finish(v);
            }
        }
        if (!byId && musicName!=null && (key==null || key==musicName))
        {
            changed=true;
            if (!stop) music.loop=(bool)a[1];
            else if (delay<=0) StopOrigin();
            else originFade=originLeft=delay;
        }
        return changed;
    }

    float originFade,originLeft;

    /// <summary>
    /// 清除原生音轨并在清理后派发停止事件，防止回调重入时重复停止
    /// </summary>
    void StopOrigin()
    {
        if (musicName==null) return;
        string previous=musicName;
        musicName=null;
        music.Stop();
        music.volume=.18f;
        originLeft=0;
        GardenEvents.MusicStopped(previous);
    }

    /// <summary>
    /// 检查绑定目标、范围和事件取消状态，再分配独立的 Unity 音源
    /// </summary>
    /// <param name="a">包含资源名和播放选项的参数数组</param>
    /// <param name="background">是否作为背景音乐播放</param>
    /// <param name="spatial">是否根据位置计算衰减和声像</param>
    /// <returns>背景音乐返回是否播放成功，音效返回实例编号或失败代码</returns>
    JToken PlayVoice(JArray a,bool background,bool spatial)
    {
        string name=(string)a[0];
        JToken failure=background ? new JValue(false) : new JValue(spatial?"-4":"-2");
        if (string.IsNullOrEmpty(name)) return failure;
        if (!background && (musicName==name || voices.Values.Any(v=>v.Background && v.Name==name))) return "-3";
        var voice=new Voice { Name=name, Background=background, Spatial=spatial, MaxDistance=1280 };
        if (spatial)
        {
            if (!GardenEntities.Point(a[1],out voice.X,out voice.Y)) return "-2";
            if (a[5].Type!=JTokenType.Null && !JToken.DeepEquals(a[5],new JValue(false)))
            {
                if (!GardenEntities.Anchor(a[5],out _,out _)) return "-5";
                voice.Owner=a[5];
            }
        }
        float volume=(float)a[spatial?2:1], pitch=background ? 1 : (float)a[spatial?3:2];
        bool loop=(bool)a[background?2:spatial?4:3];
        if (volume<0 || volume>1 || pitch<0 || pitch>256) return failure;
        definitions.TryGetValue(name,out var def);
        AudioClip clip=null;
        if (def!=null)
        {
            if (background && (string)def["category"]!="music") return false;
            volume*=(float?)def["volume"] ?? 1;
            pitch*=(float?)def["pitch"] ?? 1;
            voice.MaxDistance=Mathf.Max(1,80*((float?)def["max_distance"] ?? 16));
        }
        else
        {
            clip=Resources.Load<AudioClip>("Garden/"+name);
            if (!clip) return failure;
        }
        double x=voice.X,y=voice.Y;
        if (voice.Owner!=null && GardenEntities.Anchor(voice.Owner,out double ox,out double oy)) { x+=ox; y+=oy; }
        if (spatial && voice.Owner==null && Distance(x,y)>voice.MaxDistance) return "-6";
        var args=new JObject { ["name"]=name,["cancel"]=false,["volume"]=volume,["pitch"]=pitch,["pos"]=new JArray(x,y) };
        if (GardenEvents.Client(background?"PlayMusicClientEvent":"PlaySoundClientEvent",args)) return failure;
        if (background)
        {
            music.Pause();
            foreach (var old in voices.Values.Where(v=>v.Background).ToArray()) Finish(old,false);
        }
        voice.Id="audio:"+(++voiceId);
        voice.Source=gameObject.AddComponent<AudioSource>();
        voice.Source.playOnAwake=false;
        voice.Source.loop=loop;
        voice.Source.pitch=Mathf.Min(3,pitch);
        voice.Source.volume=voice.Volume=Mathf.Clamp01(volume);
        voices.Add(voice.Id,voice);
        if (def==null) { voice.Source.clip=clip; voice.Source.Play(); }
        else StartCoroutine(LoadVoice(voice,(string)def["file"]));
        return background ? new JValue(true) : new JValue(voice.Id);
    }

    /// <summary>
    /// 异步读取本地资源包音频，加载期间已取消的实例不会再次开始播放
    /// </summary>
    /// <param name="v">等待加载的音源实例</param>
    /// <param name="file">本地音频文件路径</param>
    /// <returns>等待音频请求完成的协程迭代器</returns>
    IEnumerator LoadVoice(Voice v,string file)
    {
        v.Loading=true;
        string ext=Path.GetExtension(file).ToLowerInvariant();
        var type=ext==".wav"?AudioType.WAV:ext==".mp3"?AudioType.MPEG:AudioType.OGGVORBIS;
        using (var req=UnityWebRequestMultimedia.GetAudioClip(new Uri(file).AbsoluteUri,type))
        {
            yield return req.SendWebRequest();
            if (!voices.ContainsKey(v.Id)) yield break;
            v.Loading=false;
            if (req.result!=UnityWebRequest.Result.Success) { Debug.LogWarning(req.error); Finish(v); yield break; }
            v.Download=DownloadHandlerAudioClip.GetContent(req);
            if (!v.Download) { Finish(v); yield break; }
            v.Source.clip=v.Download;
            v.Source.Play();
        }
    }

    /// <summary>
    /// 以画布中心为听音位置，距离单位与棋盘坐标一致
    /// </summary>
    /// <param name="x">声源的画布横坐标</param>
    /// <param name="y">声源的画布纵坐标</param>
    /// <returns>声源与画布中心的距离</returns>
    static double Distance(double x,double y) => Math.Sqrt((x-533.5)*(x-533.5)+(y-300)*(y-300));

    /// <summary>
    /// 更新位置衰减、左右声像和淡出，绑定实体消失后终止对应音源
    /// </summary>
    /// <param name="dt">距上一帧经过的秒数</param>
    void UpdateAudio(float dt)
    {
        if (originLeft>0)
        {
            originLeft-=dt;
            if (originLeft<=0) StopOrigin();
            else music.volume=.18f*originLeft/originFade;
        }
        if (voices.Count==0) return;
        foreach (var v in voices.Values.ToArray())
        {
            if (v.Loading || !voices.ContainsKey(v.Id)) continue;
            if (!v.Source.isPlaying || v.Fade>0 && (v.Remaining-=dt)<=0) { Finish(v); continue; }
            float volume=v.Volume*(v.Fade>0 ? v.Remaining/v.Fade : 1);
            if (v.Spatial)
            {
                double x=0,y=0;
                if (v.Owner!=null && !GardenEntities.Anchor(v.Owner,out x,out y)) { Finish(v); continue; }
                x+=v.X; y+=v.Y;
                v.Source.panStereo=Mathf.Clamp((float)(x-533.5)/533.5f,-1,1);
                volume*=Mathf.Clamp01(1-(float)Distance(x,y)/v.MaxDistance);
            }
            v.Source.volume=volume;
        }
    }

    /// <summary>
    /// 单次回收音源与运行时解码的音频，不释放共享的 Resources 资源
    /// </summary>
    /// <param name="v">待释放的音源实例</param>
    /// <param name="resume">释放后是否允许恢复原生音乐</param>
    void Finish(Voice v,bool resume=true)
    {
        if (!voices.Remove(v.Id)) return;
        v.Source.Stop();
        Destroy(v.Source);
        if (v.Download) Destroy(v.Download);
        if (resume && v.Background && !mutedOrigin) music.UnPause();
        GardenEvents.MusicStopped(v.Name);
    }
}
