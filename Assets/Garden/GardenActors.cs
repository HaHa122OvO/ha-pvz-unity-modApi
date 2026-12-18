using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    static readonly Dictionary<int,Unit> clientActors = new Dictionary<int,Unit>();

    /// <summary>
    /// 校验 JSON 数值，拒绝布尔、非数值和无穷大
    /// </summary>
    /// <param name="t">待解析的数值</param>
    /// <param name="v">解析成功时输出的有限数值</param>
    /// <returns>输入是否为有效数值</returns>
    internal static bool Scalar(JToken t,out double v)
    {
        v = 0;
        if (t==null || t.Type!=JTokenType.Float && t.Type!=JTokenType.Integer) return false;
        v = (double)t;
        return !double.IsNaN(v) && !double.IsInfinity(v);
    }

    /// <summary>
    /// 读取画布坐标 (x, y)，坐标原点位于左上角，向右和向下为正
    /// </summary>
    /// <param name="t">包含横纵坐标的数组</param>
    /// <param name="x">解析出的横坐标</param>
    /// <param name="y">解析出的纵坐标</param>
    /// <returns>两个坐标是否均为有效数值</returns>
    internal static bool Point(JToken t,out double x,out double y)
    {
        x=y=0;
        return t is JArray p && p.Count==2 && Scalar(p[0],out x) && Scalar(p[1],out y)
            && Math.Abs(x)<=1000000 && Math.Abs(y)<=1000000;
    }

    /// <summary>
    /// 按实例编号查找实体，服务端不可访问纯客户端实例，客户端仅能访问已可见的实体
    /// </summary>
    /// <param name="key">待查询的实体编号</param>
    /// <param name="client">是否按客户端可见范围查找</param>
    /// <param name="u">查找到的实体实例</param>
    /// <returns>当前端是否可以访问该实体</returns>
    static bool Lookup(JToken key,bool client,out Unit u)
    {
        u=null;
        if (key==null || key.Type!=JTokenType.String && key.Type!=JTokenType.Integer ||
            !int.TryParse((string)key,NumberStyles.None,CultureInfo.InvariantCulture,out int id)) return false;
        if (client && clientActors.TryGetValue(id,out u)) return true;
        return units.TryGetValue(id,out u) && u.Announced && (!client || u.Visible);
    }

    internal static double PointerX, PointerY;

    /// <summary>
    /// 将位置绑定到战斗实体、客户端实体或本地玩家指针
    /// </summary>
    /// <param name="id">实体或本地玩家编号</param>
    /// <param name="x">目标在画布上的横坐标</param>
    /// <param name="y">目标在画布上的纵坐标</param>
    /// <returns>是否找到有效的定位目标</returns>
    internal static bool Anchor(JToken id,out double x,out double y)
    {
        if ((string)id==LocalId) { x=PointerX; y=PointerY; return true; }
        x=y=0;
        if (!Lookup(id,true,out var u)) return false;
        x=u.X; y=u.Y;
        return true;
    }

    /// <summary>
    /// 将画布纵坐标转换为最近的草坪行号
    /// </summary>
    /// <param name="y">画布纵坐标</param>
    /// <returns>与该位置对应的行号</returns>
    static int RowAt(double y) => Math.Max(0, Math.Min(4,(int)Math.Floor((y-78.5)/99)));

    /// <summary>
    /// 验证目标格子，成功后同时更新宿主位置、占位和脚本镜像，目标不可用时不释放原格
    /// </summary>
    /// <param name="u">要移动的实体</param>
    /// <param name="pos">目标位置的二维坐标数组</param>
    /// <returns>是否成功更新位置和占位</returns>
    static bool Teleport(Unit u, JToken pos)
    {
        if (!Point(pos,out double x,out double y)) return false;
        int row = RowAt(y);
        if (u.Col>=0)
        {
            int col = (int)Math.Floor((x-174)/80);
            if (y<78.5 || y>=573.5 || !OpenRow(row) || col<0 || col>=9 ||
                cells[row,col]!=0 && cells[row,col]!=u.Id) return false;
            cells[u.Row,u.Col]=0;
            cells[row,col]=u.Id;
            u.Col=col;
        }
        u.Row=row; u.X=x; u.Y=y; u.Landing=-1;
        GardenEvents.Server("_Move",new JObject { ["id"]=u.Id,["row"]=row,["col"]=u.Col,["x"]=x,["y"]=y });
        return true;
    }

    /// <summary>
    /// 返回用于 is_family 过滤的实体分类
    /// </summary>
    /// <param name="u">待分类的实体</param>
    /// <returns>过滤器使用的分类名称</returns>
    static string Family(Unit u) => u.Type.Kind==Kind.Enemy ? "enemy" : u.Type.Kind==Kind.Plant ? "plant" : "projectile";

    /// <summary>
    /// 读取当前实例的覆盖配置，未修改过的实例共享只读类型定义
    /// </summary>
    /// <param name="u">要查询的实体</param>
    /// <returns>当前实例实际使用的组件配置</returns>
    static JObject Components(Unit u) => u.Overrides ?? (JObject)definitionsByName[Name(u)]["components"];

    /// <summary>
    /// 按组合过滤器检查候选实体，不识别的条件按不匹配处理
    /// </summary>
    /// <param name="u">待筛选的实体</param>
    /// <param name="token">单个条件或组合过滤器</param>
    /// <returns>实体是否满足筛选条件</returns>
    static bool Matches(Unit u,JToken token)
    {
        if (token==null || token.Type==JTokenType.Null) return true;
        if (!(token is JObject f)) return false;
        if (f.Count==0) return true;
        foreach (string group in new[]{"all_of","any_of","none_of"})
            if (f[group]!=null)
            {
                if (!(f[group] is JArray children)) return false;
                if (group=="all_of") return children.All(c=>Matches(u,c));
                return children.Any(c=>Matches(u,c)) == (group=="any_of");
            }
        string value=(string)f["value"], test=(string)f["test"];
        bool hit;
        switch (test)
        {
            case "is_family": hit = value==Family(u) || value=="zombie" && u.Type.Kind==Kind.Enemy ||
                value=="mob" && u.Type.Kind!=Kind.Projectile; break;
            case "is_type": case "is_identifier": hit=Name(u)==value; break;
            case "has_tag": hit=u.Tags!=null && u.Tags.Contains(value); break;
            case "has_component": hit=value!=null && Components(u)[value]!=null; break;
            case "has_equipment": hit=false; break;
            default: return false;
        }
        switch ((string)f["operator"])
        {
            case "not": case "!=": case "not_equals": return !hit;
            case null: case "=": case "==": case "equals": return hit;
            default: return false;
        }
    }

    /// <summary>
    /// 查询附近、指定类型或矩形范围内的实体，矩形按碰撞盒判断，只接触边界不算相交
    /// </summary>
    /// <param name="op">范围查询方法名</param>
    /// <param name="a">按方法签名排列的查询中心、范围和筛选条件</param>
    /// <returns>匹配查询的实体编号集合，无匹配或范围无效时返回空列表</returns>
    static JToken Region(string op,JArray a)
    {
        bool client=(bool)a[0], local=op=="GetEntitiesAroundForClientEntity";
        var list=new JArray();
        bool square=op=="GetEntitiesInSquareArea", typed=op=="GetEntitiesAroundByType";
        double left,top,right,bottom;
        Unit center=null;
        if (square)
        {
            if (!Point(a[1],out left,out top)||!Point(a[2],out right,out bottom) ||
                right<=left || bottom<=top) return list;
        }
        else
        {
            if (!Scalar(a[2],out double r) || r<0) return list;
            if ((string)a[1]!=LocalId && !Lookup(a[1],client,out center)) return list;
            double x=center?.X ?? PointerX, y=center?.Y ?? PointerY;
            left=x-r; right=x+r; top=y-r; bottom=y+r;
        }
        foreach (var u in (local ? clientActors : units).Values)
        {
            if (u==center || !u.Announced || client && !u.Visible) continue;
            if (square)
            {
                double dx=u.Type.Kind==Kind.Plant ? 40 : u.Type.Kind==Kind.Enemy ? 25 : 11;
                double dy=u.Type.Kind==Kind.Plant ? 43 : u.Type.Kind==Kind.Enemy ? 60 : 11;
                if (u.X+dx<=left || u.X-dx>=right || u.Y+dy<=top || u.Y-dy>=bottom) continue;
            }
            else
            {
                if (u.X<left || u.X>right || u.Y<top || u.Y>bottom) continue;
                if (typed)
                {
                    if (a[3].Type==JTokenType.Integer) {
                        int mask=(int)a[3];
                        if ((mask & (1 << (int)u.Type.Kind))==0) continue;
                    }
                    else if ((string)a[3]!=Name(u) && (string)a[3]!=Family(u)) continue;
                }
                else if (!Matches(u,a[3])) continue;
            }
            list.Add(Id(u.Id));
        }
        return list;
    }

    /// <summary>
    /// 创建或删除纯客户端显示实例，它们不进入服务端单位表，不触发战斗或占格
    /// </summary>
    /// <param name="op">客户端实体操作名</param>
    /// <param name="a">创建所需的类型和位置参数，或待删除的实例编号</param>
    /// <returns>创建成功返回实例编号，删除或创建失败时返回空引用</returns>
    static JToken LocalActor(string op,JArray a)
    {
        if (op=="DestroyClientEntity")
        {
            if (Lookup(a[0],true,out var old) && clientActors.Remove(old.Id))
                RemovedClient(Id(old.Id));
            return null;
        }
        if (!byName.TryGetValue((string)a[0],out var type) || !Point(a[1],out double x,out double y) ||
            !Scalar(a[2],out double angle)) return null;
        var u=new Unit { Id=int.MaxValue - ++serial, Type=type, X=x,Y=y,Row=RowAt(y),Angle=angle,Sprite=type.Sprites?.Initial,
            Health=type.Health,MaxHealth=type.Health, Visible=true, Announced=true };
        clientActors.Add(u.Id,u);
        GardenEvents.Client("AddEntityClientEvent", new JObject { ["entityId"]=Id(u.Id),["id"]=Id(u.Id),
            ["identifier"]=Name(u),["engineTypeStr"]=Name(u),["x"]=x,["y"]=y,["row"]=u.Row,["posX"]=x,["posY"]=y });
        return clientActors.ContainsKey(u.Id) ? Id(u.Id) : null;
    }

    /// <summary>
    /// 绘制客户端专用实体，按画布中心位置和顺时针角度变换
    /// </summary>
    /// <param name="paint">客户端画布绘制回调</param>
    internal static void DrawClientActors(GardenScreen.Painter paint)
    {
        foreach (var u in clientActors.Values)
        {
            float size=u.Type.Kind==Kind.Projectile ? 22 : 82;
            paint(0,SpritePath(u.Id,0),(float)u.X,(float)u.Y,size,u.Type.Kind==Kind.Enemy ? 112 : size,(float)u.Angle,0xffffffff);
        }
    }

    /// <summary>
    /// 先在副本上解析整组组件，通过约束校验后再替换实例定义，避免污染同类型其他实例
    /// </summary>
    /// <param name="u">要修改的实体</param>
    /// <param name="op">添加或移除组件及组件组的方法名</param>
    /// <param name="a">实体编号、组件名称及操作所需的配置</param>
    /// <returns>是否成功应用全部变更</returns>
    static bool ChangeComponent(Unit u,string op,JArray a)
    {
        if (u.Changing || u.Health<=0 && u.Type.Kind!=Kind.Projectile) return false;
        var cfg=(JObject)Components(u).DeepClone();
        string key=(string)a[1];
        if (string.IsNullOrWhiteSpace(key)) return false;
        if (key=="minecraft:attack") key="ha:attack";
        bool add=op.StartsWith("Add",StringComparison.Ordinal);
        var updates=new JObject();
        try
        {
            if (op.EndsWith("Group",StringComparison.Ordinal))
            {
                var group=definitionsByName[Name(u)]["component_groups"]?[key] as JObject;
                if (group==null) return false;
                updates=group;
            }
            else updates[key]=add ? a[2] : new JObject();
            foreach (var p in updates.Properties())
            {
                if (p.Name.StartsWith("python:",StringComparison.Ordinal) || !(p.Value is JObject)) return false;
                if (add) cfg[p.Name]=p.Value.DeepClone();
                else cfg.Remove(p.Name);
            }
            var next=new Definition { Id=u.Type.Id, Kind=u.Type.Kind, Sprites=u.Type.Sprites };
            foreach (var p in cfg.Properties())
                if (!p.Name.StartsWith("python:",StringComparison.Ordinal) && p.Name!="ha:attack")
                    Configure(next,p.Name,(JObject)p.Value);
            if (cfg["ha:attack"] is JObject attack) next.Damage=Number(attack,"damage");
            if (next.Kind!=Kind.Projectile && next.Health<=0 || next.Kind==Kind.Plant && cfg["ha:plant"]==null ||
                next.Kind==Kind.Projectile && cfg["ha:projectile"]==null) return false;
            if (updates["ha:health"]!=null && !SetMaxHealth(u,next.Health)) return false;
            if (!units.ContainsKey(u.Id)) return false;
            u.Type=next;
            u.Overrides=cfg;
            GardenEvents.Server("_Components",new JObject { ["id"]=u.Id,["components"]=cfg,["max"]=u.MaxHealth,["hp"]=u.Health });
            return true;
        }
        catch (Exception e) when (e is InvalidDataException || e is Newtonsoft.Json.JsonException ||
            e is ArgumentException || e is FormatException || e is OverflowException || e is InvalidCastException) { return false; }
    }

    /// <summary>
    /// 执行实体组件命令，只读结果按实际类型复制给 Python，脚本无法直接修改宿主对象
    /// </summary>
    /// <param name="op">实体组件方法名</param>
    /// <param name="a">按方法签名排列的实体编号和操作参数</param>
    /// <returns>对应的查询值或操作结果</returns>
    static JToken ActorCall(string op,JArray a)
    {
        switch (op)
        {
            case "GetEngineActor":
                var map=new JObject();
                foreach (var actor in units.Values)
                    if (actor.Announced && (!(bool)a[0] || actor.Visible))
                        map[Id(actor.Id)]=new JObject { ["identifier"]=Name(actor) };
                return map;
            case "GetEntitiesAround": case "GetEntitiesInSquareArea": case "GetEntitiesAroundByType":
            case "GetEntitiesAroundForClientEntity": return Region(op,a);
            case "CreateClientEntityByTypeStr": case "DestroyClientEntity": return LocalActor(op,a);
            case "GameOwner": return (string)a[0]==LevelId || (string)a[0]==LocalId || Lookup(a[0],(bool)a[1],out _);
        }
        bool client=(op=="GetPos" || op=="GetEngineTypeStr" || op=="GetRow") && (bool)a[1];
        bool found=Lookup(a[0],client,out var u);
        switch (op)
        {
            case "GetPos":
                if ((string)a[0]==LocalId) return new JArray(PointerX,PointerY);
                return found ? new JArray(u.X,u.Y) : null;
            case "GetRow": return found ? new JValue(u.Row) : null;
            case "GetEngineTypeStr": return found ? Name(u) : null;
            case "SetPos": return found && Teleport(u,a[1]);
            case "GetEntityDamage":
                if (!found || u.Type.Kind==Kind.Projectile) return 0.0;
                return u.Type.Damage;
            case "ImmuneDamage":
                if (!found || a[1].Type!=JTokenType.Boolean) return false;
                u.Immune=(bool)a[1]; return true;
            case "SetBlockControlAi":
                if (!found || u.Type.Kind==Kind.Projectile || a[1].Type!=JTokenType.Boolean || a[2].Type!=JTokenType.Boolean) return false;
                u.Blocked=!(bool)a[1]; u.Frozen=u.Blocked && (bool)a[2];
                GardenEvents.Server("_Freeze",new JObject { ["id"]=u.Id,["frozen"]=u.Frozen });
                return true;
            case "GetBlockControlAi": return found && !u.Blocked;
            case "GetComponents":
                if (!found) return null;
                var config=(JObject)Components(u).DeepClone();
                if (config["ha:health"]!=null) config["ha:health"]["value"]=u.Health;
                return config;
            case "AddActorComponent": case "RemoveActorComponent":
            case "AddActorComponentGroup": case "RemoveActorComponentGroup": return found && ChangeComponent(u,op,a);
            case "GetEntityTags": return found && u.Tags!=null ? new JArray(u.Tags) : new JArray();
            case "AddEntityTag": case "RemoveEntityTag": case "EntityHasTag":
                if (!found || a[1].Type!=JTokenType.String || string.IsNullOrEmpty((string)a[1])) return false;
                if (u.Tags==null) u.Tags=new List<string>();
                string tag=(string)a[1];
                if (op=="EntityHasTag") return u.Tags.Contains(tag);
                if (op=="RemoveEntityTag") return u.Tags.Remove(tag);
                if (u.Tags.Contains(tag)) return false;
                u.Tags.Add(tag); return true;
            default: throw new ArgumentException("未知模组接口 "+op);
        }
    }
}
