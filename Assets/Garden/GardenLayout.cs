using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

/// <summary>
/// 读取资源包的命名控件和模板，把父级锚点换算为逻辑画布上的中心坐标
/// </summary>
internal sealed class GardenLayout
{
    readonly Dictionary<string,JObject> definitions = new Dictionary<string,JObject>();
    readonly string resource;

    /// <summary>
    /// 按界面索引读取本包的所有定义，拒绝重复的完整控件名
    /// </summary>
    /// <param name="root">资源包目录</param>
    internal GardenLayout(string root)
    {
        resource = root;
        var files = (JArray)JObject.Parse(File.ReadAllText(Path.Combine(root,"ui","_ui_defs.json")))["ui_defs"];
        foreach (string file in files)
        {
            var doc = JObject.Parse(File.ReadAllText(Path.Combine(root,file)));
            string ns = (string)doc["namespace"];
            if (string.IsNullOrWhiteSpace(ns)) throw new InvalidDataException("界面缺少命名空间 " + file);
            foreach (var property in doc.Properties())
                if (property.Value is JObject definition) definitions.Add(ns + "." + property.Name, definition);
        }
    }

    /// <summary>
    /// 解析屏幕及其命名子控件，按声明顺序返回绘制列表
    /// </summary>
    /// <param name="name">包含命名空间的界面名称</param>
    /// <returns>按层级展开的控件列表</returns>
    internal List<JObject> Load(string name)
    {
        var doc = definitions[name];
        if ((string)doc["type"] != "screen") throw new InvalidDataException("需要屏幕定义 " + name);
        var result = new List<JObject>();
        Expand((JArray)doc["controls"],result,0,0,1067,600,0);
        return result;
    }

    /// <summary>
    /// 读取屏幕切换时使用的背景音乐名
    /// </summary>
    /// <param name="name">完整界面名</param>
    /// <returns>音乐资源名，未指定时沿用当前音乐</returns>
    internal string Music(string name) => (string)definitions[name]["$music"];

    /// <summary>
    /// 沿一个坐标轴换算锚点
    /// </summary>
    /// <param name="anchor">锚点名称</param>
    /// <param name="horizontal">是否计算横轴</param>
    /// <returns>锚点占父控件尺寸的比例</returns>
    static float Anchor(string anchor, bool horizontal)
    {
        if (anchor.Contains(horizontal ? "left" : "top")) return 0;
        if (anchor.Contains(horizontal ? "right" : "bottom")) return 1;
        return .5f;
    }

    /// <summary>
    /// 解析图片路径和图集裁剪区域
    /// </summary>
    /// <param name="node">图片或按钮定义</param>
    /// <param name="key">保存贴图名称的属性</param>
    /// <returns>绘制器接受的本地路径及可选裁剪区域</returns>
    string Texture(JObject node, string key)
    {
        string file = (string)node[key];
        if (string.IsNullOrEmpty(file)) return "";
        var path = Path.Combine(resource,file);
        string prefix = key.Substring(0,key.Length-"texture".Length);
        if (node[prefix+"uv"] is JArray uv && node[prefix+"uv_size"] is JArray size)
            path += $"#{uv[0]},{uv[1]},{size[0]},{size[1]}";
        return path;
    }

    /// <summary>
    /// 解析模板变量、面板嵌套与坐标，绘制和点击共用同一份结果
    /// </summary>
    /// <param name="items">父级声明的命名子控件</param>
    /// <param name="result">按绘制顺序收集的控件</param>
    /// <param name="left">父级左边界</param>
    /// <param name="top">父级上边界</param>
    /// <param name="width">父级宽度</param>
    /// <param name="height">父级高度</param>
    /// <param name="depth">当前嵌套深度</param>
    void Expand(JArray items, List<JObject> result, float left, float top, float width, float height, int depth)
    {
        if (depth > 24) throw new InvalidDataException("界面模板嵌套过深");
        foreach (JObject entry in items)
        {
            var property = entry.Properties().Single();
            var pair = property.Name.Split('@');
            var node = pair.Length == 2 ? (JObject)definitions[pair[1]].DeepClone() : new JObject();
            foreach (var field in ((JObject)property.Value).Properties()) node[field.Name] = field.Value.DeepClone();
            foreach (var field in node.Properties().ToArray())
            {
                if (field.Value.Type != JTokenType.String) continue;
                string value = (string)field.Value;
                if (value.StartsWith("$",StringComparison.Ordinal) && node[value] != null)
                    node[field.Name] = node[value].DeepClone();
            }
            node["name"] = pair[0];
            var size = node["size"] ?? new JArray(width,height);
            var offset = node["offset"] ?? new JArray(0,0);
            float w = (float)size[0], h = (float)size[1];
            string from = (string)node["anchor_from"] ?? "center";
            string to = (string)node["anchor_to"] ?? "center";
            float x = left + width*Anchor(from,true) + (float)offset[0] - w*Anchor(to,true);
            float y = top + height*Anchor(from,false) + (float)offset[1] - h*Anchor(to,false);
            node["offset"] = new JArray(x+w/2,y+h/2);
            if ((string)node["type"] != "panel")
            {
                node["path"] = Texture(node,"texture");
                node["hover_path"] = Texture(node,"hover_texture");
                node["disabled_path"] = Texture(node,"disabled_texture");
                if ((string)node["type"]=="custom") node["type"]=node["renderer"];
                int border=(int?)node["nineslice_size"]??0;
                if (border>0 && (string)node["type"]=="image") Slice(node,result,border);
                else result.Add(node);
            }
            if (node["controls"] is JArray children)
                Expand(children,result,x,y,w,h,depth+1);
        }
    }

    /// <summary>
    /// 把图集区域按九宫格切分，保持四角原始大小
    /// </summary>
    /// <param name="node">图片定义</param>
    /// <param name="result">追加切片的控件列表</param>
    /// <param name="border">边框像素宽度</param>
    void Slice(JObject node,List<JObject> result,int border)
    {
        var uv=node["uv"];
        var area=node["uv_size"];
        float w=(float)node["size"][0], h=(float)node["size"][1];
        if (uv==null || area==null || Math.Min(w,h)<=border*2 || Math.Min((int)area[0],(int)area[1])<=border*2)
            throw new InvalidDataException("九宫格边框超出图片或控件范围 "+node["name"]);
        int[] sx={0,border,(int)area[0]-border,(int)area[0]};
        int[] sy={0,border,(int)area[1]-border,(int)area[1]};
        float[] dx={0,border,w-border,w}, dy={0,border,h-border,h};
        float left=(float)node["offset"][0]-w/2, top=(float)node["offset"][1]-h/2;
        for (int row=0;row<3;row++)
        for (int col=0;col<3;col++)
        {
            var part=(JObject)node.DeepClone();
            part["name"]=(string)node["name"]+"_"+row+col;
            part["uv"]=new JArray((int)uv[0]+sx[col],(int)uv[1]+sy[row]);
            part["uv_size"]=new JArray(sx[col+1]-sx[col],sy[row+1]-sy[row]);
            part["offset"]=new JArray(left+(dx[col]+dx[col+1])/2,top+(dy[row]+dy[row+1])/2);
            part["size"]=new JArray(dx[col+1]-dx[col],dy[row+1]-dy[row]);
            part["path"]=Texture(part,"texture");
            result.Add(part);
        }
    }
}
