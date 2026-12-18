using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

// 形状是持续存在的客户端对象，每帧在战场和原生控件之间绘制
internal static class GardenDrawing
{
    sealed class Shape
    {
        public int Id, Kind, Segments=20, Priority;
        public bool Visible=true;
        public double X,Y,EndX,EndY,W=1,H=1,Radius=.5,Length=1;
        public JArray Color=new JArray(1.0,1.0,1.0);
        public string Text="";
    }
    static readonly Dictionary<int,Shape> shapes=new Dictionary<int,Shape>();
    static readonly string[] names={"Box","Line","Arrow","Circle","Sphere","Text"};
    static int serial;

    /// <summary>
    /// 释放本关全部形状，保留编号计数器以免旧句柄误操作新对象
    /// </summary>
    internal static void Clear() => shapes.Clear();

    /// <summary>
    /// 按图形类型验证属性和值，验证失败时保持原属性不变
    /// </summary>
    /// <param name="s">要修改的图形</param>
    /// <param name="field">属性名称</param>
    /// <param name="value">待校验的属性值</param>
    /// <returns>是否成功应用属性变更</returns>
    static bool Set(Shape s,string field,JToken value)
    {
        switch (field)
        {
            case "Color":
                if (!(value is JArray c) || c.Count!=3 || c.Any(x=>!GardenEntities.Scalar(x,out double n)||n<0||n>1)) return false;
                s.Color=c; return true;
            case "Visible":
                if (value.Type!=JTokenType.Boolean) return false;
                s.Visible=(bool)value; return true;
            case "Priority":
                if (value.Type!=JTokenType.Integer || !int.TryParse(value.ToString(),out int priority)) return false;
                s.Priority=priority; return true;
            case "Segments":
                if (s.Kind<2 || s.Kind>4 || value.Type!=JTokenType.Integer || !int.TryParse(value.ToString(),out int count) ||
                    count<(s.Kind==2?3:1) || count>512) return false;
                s.Segments=count; return true;
            case "Text":
                if (s.Kind!=5 || value.Type!=JTokenType.String) return false;
                s.Text=(string)value; return true;
            case "Length": case "Radius":
                if (!GardenEntities.Scalar(value,out double v) || v<0 || v>1000000) return false;
                if (field=="Length" && s.Kind==2) s.Length=v;
                else if (field=="Radius" && s.Kind>=2 && s.Kind<=4) s.Radius=v;
                else return false;
                return true;
        }
        if (!GardenEntities.Point(value,out double x,out double y)) return false;
        if (field=="Pos") { s.X=x; s.Y=y; }
        else if (field=="EndPos" && (s.Kind==1 || s.Kind==2)) { s.EndX=x; s.EndY=y; }
        else if (field=="BoxScale" && s.Kind==0 && x>=0 && y>=0) { s.W=x; s.H=y; }
        else return false;
        return true;
    }

    /// <summary>
    /// 执行图形的创建、查询、设置和移除，新建返回整数编号，修改返回是否成功
    /// </summary>
    /// <param name="op">绘图组件方法名</param>
    /// <param name="a">按接口顺序排列的图形参数</param>
    /// <returns>图形编号、查询值或操作是否成功</returns>
    internal static JToken Call(string op,JArray a)
    {
        if (op=="RemoveAll") { Clear(); return true; }
        if (op.StartsWith("Add",StringComparison.Ordinal))
        {
            int kind=Array.FindIndex(names,n=>"Add"+n+"Shape"==op);
            var shape=new Shape { Kind=kind };
            if (kind<0 || !Set(shape,"Pos",a[0]) || !Set(shape,"Color",a[2])) return null;
            string[] fields={"BoxScale","EndPos","EndPos","Radius","Radius","Text"};
            if (!Set(shape,fields[kind],a[1])) return null;
            if (kind>=2 && kind<=4 && !Set(shape,"Segments",a[3])) return null;
            if (kind==2 && (!Set(shape,"Length",a[4]) || !Set(shape,"Radius",a[5]))) return null;
            shape.Id=++serial;
            shapes.Add(shape.Id,shape);
            return shape.Id;
        }
        if (!shapes.TryGetValue((int)a[0],out var s))
            return op.StartsWith("Get",StringComparison.Ordinal) ? JValue.CreateNull() : new JValue(false);
        if (op.StartsWith("Set",StringComparison.Ordinal)) return Set(s,op.Substring(3),a[1]);
        switch(op)
        {
            case "Remove": return shapes.Remove(s.Id);
            case "GetPos": return new JArray(s.X,s.Y);
            case "GetColor": return s.Color;
            case "GetType": return s.Kind;
            case "GetPriority": return s.Priority;
            case "GetVisible": return s.Visible;
            case "GetBoxScale": return s.Kind==0 ? new JArray(s.W,s.H) : null;
            case "GetEndPos": return s.Kind==1 || s.Kind==2 ? new JArray(s.EndX,s.EndY) : null;
            case "GetText": return s.Kind==5 ? s.Text : null;
            case "GetRadius": return s.Kind>=2 && s.Kind<=4 ? new JValue(s.Radius) : null;
            case "GetLength": return s.Kind==2 ? new JValue(s.Length) : null;
            case "GetSegments": return s.Kind>=2 && s.Kind<=4 ? new JValue(s.Segments) : null;
            default: return null;
        }
    }

    /// <summary>
    /// 按优先级和创建顺序绘制，使用画布对象池中的旋转线段表达轮廓与箭头
    /// </summary>
    /// <param name="paint">绘制线段和文字的画布回调</param>
    internal static void Render(GardenScreen.Painter paint)
    {
        if (shapes.Count==0) return;
        foreach (var s in shapes.Values.Where(v=>v.Visible).OrderBy(v=>v.Priority).ThenBy(v=>v.Id))
        {
            uint color=0;
            foreach (double c in s.Color.Values<double>()) color=(color<<8)|(uint)Math.Round(c*255);
            color=(color<<8)|255;
            double x=s.X,y=s.Y;

            /// <summary>
            /// 以两点的中点和方向绘制一条有宽度的线段
            /// </summary>
            /// <param name="x1">起点横坐标</param>
            /// <param name="y1">起点纵坐标</param>
            /// <param name="x2">终点横坐标</param>
            /// <param name="y2">终点纵坐标</param>
            void Line(double x1,double y1,double x2,double y2)
            {
                double dx=x2-x1,dy=y2-y1;
                paint(0,"",(float)((x1+x2)/2),(float)((y1+y2)/2),(float)Math.Sqrt(dx*dx+dy*dy)+1,2,
                    (float)(Math.Atan2(dy,dx)*180/Math.PI),color);
            }

            /// <summary>
            /// 按分段数依次连接椭圆周上的点，用于圆形和球体投影
            /// </summary>
            /// <param name="w">椭圆的水平半径</param>
            /// <param name="h">椭圆的垂直半径</param>
            void Ring(double w,double h)
            {
                for(int i=0;i<s.Segments;i++)
                {
                    double a=i*2*Math.PI/s.Segments,b=(i+1)*2*Math.PI/s.Segments;
                    Line(x+w*Math.Cos(a),y+h*Math.Sin(a),x+w*Math.Cos(b),y+h*Math.Sin(b));
                }
            }
            switch (s.Kind)
            {
                case 0:
                    double l=x-s.W/2,r=x+s.W/2,t=y-s.H/2,b=y+s.H/2;
                    Line(l,t,r,t); Line(r,t,r,b); Line(r,b,l,b); Line(l,b,l,t); break;
                case 1: case 2:
                    Line(x,y,s.EndX,s.EndY);
                    if (s.Kind==1) break;
                    double dir=Math.Atan2(s.EndY-y,s.EndX-x),vx=Math.Cos(dir),vy=Math.Sin(dir);
                    for(int i=0;i<=s.Segments;i++)
                    {
                        double offset=s.Radius*(2.0*i/s.Segments-1);
                        Line(s.EndX,s.EndY,s.EndX-s.Length*vx-offset*vy,s.EndY-s.Length*vy+offset*vx);
                    }
                    break;
                case 3: case 4:
                    if (s.Segments<=1) break;
                    Ring(s.Radius,s.Radius);
                    if (s.Kind==4) { Ring(s.Radius*.4,s.Radius); Ring(s.Radius,s.Radius*.4); }
                    break;
                case 5: paint(1,s.Text,(float)x,(float)y,480,40,18,color); break;
            }
        }
    }
}
