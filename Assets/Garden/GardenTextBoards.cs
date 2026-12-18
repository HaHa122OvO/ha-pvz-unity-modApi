using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

/// <summary>
/// 维护本局文字面板，二维画布采用前后两层表达深度，位置单位为画布像素
/// </summary>
internal static class GardenTextBoards
{
    sealed class Board
    {
        public string Text;
        public uint Color, Background=255;
        public bool Face=true, Depth=true;
        public JToken Owner;
        public double X,Y, Angle, ScaleX=1, ScaleY=1;
    }
    static int serial;
    static readonly Dictionary<int,Board> boards=new Dictionary<int,Board>();

    /// <summary>
    /// 清场时释放所有面板，旧编号不会指向重开后的新面板
    /// </summary>
    internal static void Clear() => boards.Clear();

    /// <summary>
    /// 将四个归一化颜色分量打包为画布使用的无符号整数
    /// </summary>
    /// <param name="token">包含红、绿、蓝和透明度的归一化数组</param>
    /// <param name="color">转换后的画布颜色值</param>
    /// <returns>所有分量是否均合法</returns>
    static bool Rgba(JToken token, out uint color)
    {
        color=0;
        if (!(token is JArray a) || a.Count!=4) return false;
        foreach (var part in a)
        {
            if (!GardenEntities.Scalar(part,out double v) || v<0 || v>1) return false;
            color=(color<<8)|(uint)Math.Round(v*255);
        }
        return true;
    }

    /// <summary>
    /// 处理创建、绑定、属性修改和删除，先验证所有分量，失败时不改变原面板
    /// </summary>
    /// <param name="op">文字面板组件中的方法名</param>
    /// <param name="a">位置与偏移均为二维，角度单位为度，颜色为归一化 RGBA</param>
    /// <returns>创建返回面板编号或空值，其他操作返回是否成功</returns>
    internal static JToken Call(string op,JArray a)
    {
        if (op=="CreateTextBoardInWorld")
        {
            var item=new Board();
            if (a[0].Type!=JTokenType.String || !Rgba(a[1],out item.Color) ||
                a[2].Type!=JTokenType.Null && !Rgba(a[2],out item.Background) || a[3].Type!=JTokenType.Boolean) return null;
            item.Text=(string)a[0];
            item.Face=(bool)a[3];
            boards.Add(++serial,item);
            return serial;
        }
        if (!int.TryParse((string)a[0],out int id) || !boards.TryGetValue(id,out var board)) return false;
        switch(op)
        {
            case "RemoveTextBoard": return boards.Remove(id);
            case "SetBoardBindEntity":
                if (a[1].Type!=JTokenType.Null && !GardenEntities.Anchor(a[1],out _,out _)) return false;
                if (!GardenEntities.Point(a[2],out double x,out double y) || !GardenEntities.Scalar(a[3],out double angle)) return false;
                board.Owner=a[1].Type==JTokenType.Null ? null : a[1];
                board.X=x; board.Y=y; board.Angle=angle;
                break;
            case "SetBoardPos":
                if (!GardenEntities.Point(a[1],out double px,out double py)) return false;
                board.X=px; board.Y=py; break;
            case "SetBoardScale":
                if (!GardenEntities.Point(a[1],out double sx,out double sy) || sx<=0 || sy<=0) return false;
                board.ScaleX=sx; board.ScaleY=sy; break;
            case "SetBoardRot":
                if (!GardenEntities.Scalar(a[1],out double rot)) return false;
                board.Angle=rot; break;
            case "SetBoardTextColor": case "SetBoardBackgroundColor":
                if (!Rgba(a[1],out uint color)) return false;
                if (op=="SetBoardTextColor") board.Color=color; else board.Background=color;
                break;
            case "SetBoardDepthTest": case "SetBoardFaceCamera":
                if (a[1].Type!=JTokenType.Boolean) return false;
                if (op=="SetBoardDepthTest") board.Depth=(bool)a[1]; else board.Face=(bool)a[1];
                break;
            case "SetText":
                if (a[1].Type!=JTokenType.String) return false;
                board.Text=(string)a[1]; break;
            default: return false;
        }
        return true;
    }

    /// <summary>
    /// 每帧重新解析绑定目标的位置，目标已移除时隐藏，仍允许脚本解绑
    /// </summary>
    /// <param name="paint">面板背景与文字的绘制回调</param>
    /// <param name="depth">本次绘制的面板深度分组</param>
    internal static void Render(GardenScreen.Painter paint,bool depth)
    {
        foreach (var b in boards.Values)
        {
            if (b.Depth!=depth) continue;
            double x=0,y=0;
            if (b.Owner!=null && !GardenEntities.Anchor(b.Owner,out x,out y)) continue;
            float px=(float)(x+b.X),py=(float)(y+b.Y),angle=b.Face ? 0 : (float)b.Angle;
            int width=0,line=0,lines=1;
            foreach (char c in b.Text)
                if (c=='\n') { width=Math.Max(line,width); line=0; lines++; }
                else line+=c<128?11:19;
            paint(0,"",px,py,(float)((Math.Max(line,width)+14)*b.ScaleX),(float)((lines*23+6)*b.ScaleY),angle,b.Background);
            paint(8,b.Text,px,py,(float)b.ScaleX,(float)b.ScaleY,angle,b.Color);
        }
    }
}
