using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    static readonly HashSet<string> visitors=new HashSet<string>();
    static string activePlanter;

    /// <summary>
    /// 获取当前会话已完成加入流程的玩家
    /// </summary>
    /// <returns>本机及所有访客的玩家编号列表</returns>
    static JArray Players()
    {
        if (!playerJoined) return new JArray();
        var ids=new JArray(LocalId);
        foreach (var id in visitors) ids.Add(id);
        return ids;
    }

    /// <summary>
    /// 只在独立战斗进程处理房主转发的访客操作，按当前卡组重新校验
    /// </summary>
    /// <param name="message">房主生成的操作和会话玩家编号</param>
    internal static void Visit(JArray message)
    {
        string kind=(string)message[1], id=(string)message[2];
        if (!GardenTransport.Server || !playerJoined || id==null || !id.StartsWith("guest:",StringComparison.Ordinal)) return;
        if (kind=="join" && visitors.Add(id))
        {
            GardenEvents.Server("AddServerPlayerEvent",new JObject { ["id"]=id, ["uid"]=0, ["proxyId"]=0,
                ["isPeUser"]=(bool)message[3], ["isTransfer"]=false, ["isReconnect"]=false, ["transferParam"]="" });
            GardenEvents.Server("ClientLoadAddonsFinishServerEvent",new JObject { ["playerId"]=id });
        }
        else if (kind=="leave" && visitors.Contains(id))
        {
            GardenEvents.Server("PlayerIntendLeaveServerEvent",new JObject { ["playerId"]=id });
            visitors.Remove(id);
            GardenEvents.Server("DelServerPlayerEvent",new JObject { ["id"]=id, ["uid"]=0, ["proxyId"]=0, ["isTransfer"]=false });
        }
        else if (kind=="plant" && visitors.Contains(id))
        {
            int index=(int)message[3], row=(int)message[4], col=(int)message[5];
            bool success=false;
            if (index>=0 && index<deck.Length && row>=0 && row<5 && col>=0 && col<9 && Free(row,col))
            {
                activePlanter=id;
                try
                {
                    success=GardenEvents.Server("_GuestPlant",new JObject {
                        ["identifier"]=deck[index], ["row"]=row, ["col"]=col });
                }
                finally { activePlanter=null; }
            }
            GardenTransport.Post(true,new JArray("visitorResult",id,success));
        }
    }

    /// <summary>
    /// 访客选卡只改变自己的指针，种植只发送卡组索引与格子
    /// </summary>
    /// <param name="key">本地输入动作</param>
    /// <param name="x">指针横坐标</param>
    /// <param name="y">指针纵坐标</param>
    /// <returns>种植请求或空</returns>
    internal static JArray GuestInput(int key,double x,double y)
    {
        if (key==2 || key==7 || key>=10 && key<=14)
        {
            BoardInput(key,x,y,lastTime);
            if (BoardHint!=null || BoardSound!=null) GardenScreen.Feedback(BoardHint,BoardSound);
        }
        if (key!=1 || selected<=0) return null;
        int row=(int)Math.Floor((y-78)/99), col=(int)Math.Floor((x-174)/80);
        if (row<0 || row>=5 || col<0 || col>=9) return null;
        int slot=Array.IndexOf(deck,identifiers[selected]);
        return slot<0 ? null : new JArray("plant",slot,row,col);
    }

    /// <summary>
    /// 房主确认后清除选卡，失败时允许换位置重试
    /// </summary>
    /// <param name="success">本次种植是否成功</param>
    internal static void GuestAnswer(bool success)
    {
        if (success) selected=0;
        GardenScreen.Feedback(success ? "种植成功" : "无法种植，请检查位置、阳光和冷却", success ? "plant" : "unable");
    }

    /// <summary>
    /// 拒绝空值、非数字和超出表现范围的远程数值
    /// </summary>
    /// <param name="value">待验证的快照字段</param>
    /// <returns>是否为可绘制的有限数值</returns>
    static bool DisplayNumber(JToken value)
        => (value?.Type==JTokenType.Integer || value?.Type==JTokenType.Float) && Math.Abs((double)value)<=int.MaxValue;

    /// <summary>
    /// 限制远程快照的实体、棋盘与表现数据，不接受组件覆盖或资源路径
    /// </summary>
    /// <param name="state">远程传入的战斗状态</param>
    internal static void ValidateGuestState(JObject state)
    {
        if (!(state["board"] is JObject board) || !(board["deck"] is JArray cards) ||
            !(state["units"] is JArray actors) || actors.Count>4096 || cards.Count>byName.Count ||
            !(state["drops"] is JArray drops) || drops.Count>1024 ||
            !(state["effects"] is JArray fx) || fx.Count>4096) throw new System.IO.InvalidDataException();
        string status=(string)state["status"];
        if (status!="ready" && status!="playing" && status!="paused" && status!="won" && status!="lost")
            throw new System.IO.InvalidDataException();
        if (!(state["players"] is JArray players) || players.Count>13 ||
            !DisplayNumber(state["time"]) || !DisplayNumber(state["sun"]) ||
            !DisplayNumber(board["rows"]) || !(board["ready"] is JObject cooldowns))
            throw new System.IO.InvalidDataException();
        foreach (string card in cards.Values<string>())
            if (!byName.TryGetValue(card,out var type) || type.Kind!=Kind.Plant || !DisplayNumber(cooldowns[card]))
                throw new System.IO.InvalidDataException();
        foreach (JObject drop in drops)
            if (!DisplayNumber(drop["x"]) || !DisplayNumber(drop["y"])) throw new System.IO.InvalidDataException();
        foreach (JArray effect in fx)
            if (effect.Count<3 || effect.Count>4 || !effect.All(DisplayNumber)) throw new System.IO.InvalidDataException();
        var seen=new HashSet<int>();
        foreach (JObject unit in actors)
        {
            int row=(int)unit["row"], col=(int?)unit["col"]??-1;
            if (row<0 || row>=5 || col< -1 || col>=9 || !byName.ContainsKey((string)unit["name"]))
                throw new System.IO.InvalidDataException();
            if (!seen.Add((int)unit["id"]) || !DisplayNumber(unit["x"]) || !DisplayNumber(unit["y"]) ||
                !DisplayNumber(unit["hp"]) || !DisplayNumber(unit["max_hp"]) || !DisplayNumber(unit["attack"]) ||
                unit["frozen"]==null) throw new System.IO.InvalidDataException();
            if (unit["statuses"] is JArray list)
            {
                if (list.Count>effects.Count) throw new System.IO.InvalidDataException();
                foreach (JObject entry in list)
                    if (!effects.ContainsKey((string)entry["effectName"]) || !DisplayNumber(entry["duration_f"]) ||
                        !DisplayNumber(entry["amplifier"]) || entry["show"]?.Type!=JTokenType.Boolean)
                        throw new System.IO.InvalidDataException();
            }
            unit.Remove("overrides");
            unit.Remove("tags");
        }
        board["choice"]="";
        board["reward"]=null;
    }

    static bool playerJoined, clientReady, mobile;
    static readonly HashSet<string> watching = new HashSet<string>();
    static double lastTime;

    /// <summary>
    /// 客户端从战斗快照中读取的通关奖励提示
    /// </summary>
    internal static string RewardMessage { get; private set; }

    /// <summary>
    /// 同一套宿主源码在独立进程中运行，限制客户端只对镜像执行查询和本地表现操作
    /// </summary>
    /// <param name="op">宿主操作名</param>
    static void CheckSide(string op)
    {
        if (!GardenTransport.Connected) return;
        if (GardenTransport.Server)
        {
            if (op=="Screen" || op=="GetClientEntityConfig" || op=="ReadBattle" || op=="ReadNative" || op=="CreateClientEntityByTypeStr" ||
                op=="DestroyClientEntity" || op=="BoardFeedback")
                throw new InvalidOperationException("客户端专用接口");
            return;
        }
        switch (op)
        {
            case "Hurt": case "GetPythonBehaviors": case "GetBehaviorBindings":
            case "GetEntityConfig": case "GetCardList": case "GetEntityTypeId": case "GetEntityIdentifier":
            case "AddEffectToEntity": case "RemoveEffectFromEntity": case "GetLoadEffects":
            case "GetLevelConfig": case "StartLevel": case "ClearPendingWaves": case "GetWaveState": case "SyncBattle": case "SetPos":
            case "ImmuneDamage": case "SetBlockControlAi": case "AddActorComponent":
            case "RemoveActorComponent": case "AddActorComponentGroup": case "RemoveActorComponentGroup":
            case "AddEntityTag": case "RemoveEntityTag": case "SetExtraData": case "GetExtraData":
            case "GetWholeExtraData": case "SaveExtraData": case "CleanExtraData":
                throw new InvalidOperationException("服务端专用接口");
        }
    }

    /// <summary>
    /// 清除连接关联状态，重开关卡不会重复触发加入事件
    /// </summary>
    static void ResetSession()
    {
        visitors.Clear();
        activePlanter=null;
        playerJoined = clientReady = false;
        RewardMessage = null;
        lastTime = 0;
        watching.Clear();
    }

    /// <summary>
    /// 在本端系统完成注册后登记玩家，离线模式不伪造外部账号和转服数据
    /// </summary>
    /// <param name="phone">玩家是否使用移动设备</param>
    static void Join(bool phone)
    {
        if (playerJoined) return;
        playerJoined = true;
        mobile = phone;
        if (GardenTransport.Server)
            GardenEvents.Server("AddServerPlayerEvent",new JObject {
                ["id"]=LocalId, ["isTransfer"]=false, ["isReconnect"]=false, ["isPeUser"]=mobile,
                ["transferParam"]="", ["uid"]=0, ["proxyId"]=0 });
    }

    /// <summary>
    /// 客户端加载完成后经 TCP 应答，服务端仅接受一次就绪通知
    /// </summary>
    static void Ready()
    {
        if (!playerJoined || clientReady) return;
        clientReady = true;
        if (GardenTransport.Server)
            GardenEvents.Server("ClientLoadAddonsFinishServerEvent",new JObject { ["playerId"]=LocalId });
        else
        {
            GardenEvents.Client("LoadClientAddonScriptsAfter");
            GardenTransport.Post(false,new JArray("ready"));
        }
    }

    /// <summary>
    /// 离开前仍可查询玩家，删除后列表立即变空
    /// </summary>
    static void Leave()
    {
        if (!playerJoined) return;
        if (GardenTransport.Server)
            GardenEvents.Server("PlayerIntendLeaveServerEvent",new JObject { ["playerId"]=LocalId });
        playerJoined = clientReady = false;
        watching.Remove(LocalId);
        if (GardenTransport.Server)
            GardenEvents.Server("DelServerPlayerEvent",new JObject { ["id"]=LocalId,["isTransfer"]=false,["uid"]=0 });
    }

    /// <summary>
    /// 生成服务端本局的完整渲染快照，包含选卡、冷却和结算奖励
    /// </summary>
    /// <param name="state">当前对局快照</param>
    static void SendBattle(JObject state)
    {
        state.Merge(GetWaveState());
        state["players"]=Players();
        var cooldowns = new JObject();
        foreach (string name in deck) cooldowns[name]=byName[name].Ready;
        state["board"]=new JObject {
            ["rows"]=rowMask, ["page"]=page, ["choice"]=selected==Shovel ? "shovel" : selected>0 ? identifiers[selected] : "",
            ["deck"]=new JArray(deck), ["ready"]=cooldowns, ["reward"]=Progress.UnlockMessage };
        foreach (JObject item in (JArray)state["units"])
            if (units.TryGetValue((int)item["id"],out var u))
            {
                item["statuses"]=EffectList(u,true);
                if (u.Overrides!=null) item["overrides"]=u.Overrides;
                item["x"]=u.X; item["y"]=u.Y; item["hp"]=u.Health; item["max_hp"]=u.MaxHealth;
                item["attack"]=u.Attack; item["tags"]=u.Tags==null ? null : new JArray(u.Tags);
            }
        GardenTransport.Post(true,new JArray("battle",state));
    }

    /// <summary>
    /// 只在客户端创建镜像，保留已有实例的本地动画进度和渲染变量
    /// </summary>
    /// <param name="id">实体实例编号</param>
    /// <param name="name">实体类型标识符</param>
    /// <returns>新建或复用的客户端实体镜像</returns>
    static Unit Mirror(int id, string name)
    {
        if (units.TryGetValue(id,out var u) && Name(u)==name) return u;
        var type=byName[name];
        return units[id]=new Unit { Id=id, Type=type, Visible=true, Announced=true,
            Health=type.Health, MaxHealth=type.Health, Sprite=type.Sprites?.Initial };
    }

    /// <summary>
    /// 按服务器时间差推进动画，在客户端调用模组监听器前先更新本地世界
    /// </summary>
    /// <param name="state">当前对局快照</param>
    static void ReadBattle(JObject state)
    {
        double now=(double)state["time"], dt=Math.Max(0,now-lastTime);
        lastTime=now;
        var board=state["board"];
        deck=board["deck"].Values<string>().ToArray();
        if (state["players"] is JArray roster)
        {
            visitors.Clear();
            foreach (string id in roster.Values<string>()) if (id!=LocalId) visitors.Add(id);
        }
        rowMask=(int)board["rows"];
        if (!GardenTransport.Guest) page=(int)board["page"];
        else if (page*5>=deck.Length) page=0;
        string choice=(string)board["choice"];
        if (!GardenTransport.Guest) selected=choice=="" ? 0 : choice=="shovel" ? Shovel : byName[choice].Id;
        foreach (string name in deck) byName[name].Ready=(double)board["ready"][name];
        RewardMessage=(string)board["reward"];
        Sun=(int)state["sun"];
        string status=(string)state["status"];
        battleResult=status=="won" || status=="lost" ? status : null;
        Array.Clear(cells,0,cells.Length);
        var seen=new HashSet<int>();
        foreach (var item in state["units"])
        {
            int id=(int)item["id"];
            var u=Mirror(id,(string)item["name"]);
            u.Overrides=item["overrides"] as JObject;
            ReadEffects(u,(JObject)item);
            seen.Add(id);
            u.Row=(int)item["row"]; u.Col=(int?)item["col"] ?? -1;
            u.X=(double)item["x"]; u.Y=(double)item["y"];
            u.Health=(double)item["hp"]; u.MaxHealth=(double)item["max_hp"];
            u.Attack=(double)item["attack"]; u.Frozen=item["frozen"].Type!=JTokenType.Null;
            u.Tags=(item["tags"] as JArray)?.Values<string>().ToList();
            if (u.Col>=0) cells[u.Row,u.Col]=id;
            // 动作消息通常先于同一逻辑步的快照抵达，首次绘制保留第零帧
            if (!u.Frozen && !u.JustStarted) AdvanceSprite(u,dt);
            u.JustStarted=false;
        }
        foreach (int id in units.Keys.Where(id=>!seen.Contains(id)).ToArray())
        {
            units.Remove(id);
            RemovedClient(Id(id));
        }
    }

    /// <summary>
    /// 在客户端事件到达时立即更新镜像，避免加入回调查询不到位置
    /// </summary>
    /// <param name="name">引擎事件名</param>
    /// <param name="data">事件携带的参数</param>
    static void ReadNative(string name,JObject data)
    {
        if (name=="LevelModLoadedEvent")
        {
            lastTime=0;
            foreach (int local in clientActors.Keys.ToArray())
                if (clientActors.Remove(local)) RemovedClient(Id(local));
            return;
        }
        if (name=="LevelFinishedEvent") battleResult=(string)data["result"];
        if (data==null || !int.TryParse((string)data["entityId"],out int id)) return;
        if (name=="AddEntityClientEvent")
        {
            var u=Mirror(id,(string)data["identifier"]);
            u.X=(double)data["x"]; u.Y=(double)data["y"]; u.Row=(int)data["row"];
        }
        if (name=="HealthChangeClientEvent" && units.TryGetValue(id,out var target))
            target.Health=(double)data["to"];
        if (name=="LeaveEntityClientEvent" && units.Remove(id))
        {
            watching.Remove(Id(id));
            GardenEvents.Client("RemoveEntityClientEvent",new JObject { ["id"]=Id(id) });
        }
    }

    /// <summary>
    /// 本地显示实体退出时也派发移除和离开视野通知
    /// </summary>
    /// <param name="id">实体实例编号</param>
    static void RemovedClient(string id)
    {
        watching.Remove(id);
        GardenEvents.Client("RemoveEntityClientEvent",new JObject { ["id"]=id });
        GardenEvents.Client("LeaveEntityClientEvent",new JObject { ["entityId"]=id,["playerId"]=LocalId });
    }

    /// <summary>
    /// 开启或停止对本端玩家指针、植物和敌人的碰撞检测
    /// </summary>
    /// <param name="id">实体实例编号</param>
    /// <param name="enable">是否开启碰撞监听</param>
    /// <returns>监听状态是否设置成功</returns>
    static bool WatchHits(string id,bool enable)
    {
        if (id==LocalId ? !playerJoined : !Lookup(id,!GardenTransport.Server,out var u) || u.Type.Kind==Kind.Projectile)
            return false;
        if (enable) watching.Add(id); else watching.Remove(id);
        return true;
    }

    /// <summary>
    /// 双方分别按二维碰撞盒检测，指针按点处理，未开启时不遍历实体
    /// </summary>
    static void CheckHits()
    {
        if (watching.Count==0) return;
        bool server=GardenTransport.Server;
        var actors=units.Values.Concat(clientActors.Values).Where(u=>u.Announced && u.Type.Kind!=Kind.Projectile).ToArray();
        foreach (var id in watching.ToArray())
        {
            Unit from=null;
            if (!watching.Contains(id) || id!=LocalId && !Lookup(id,!server,out from)) continue;
            double x=from?.X ?? PointerX, y=from?.Y ?? PointerY;
            double dx=from==null ? 0 : from.Type.Kind==Kind.Plant ? 40 : 25;
            double dy=from==null ? 0 : from.Type.Kind==Kind.Plant ? 43 : 60;
            var hits=new JArray();
            foreach (var other in actors)
            {
                if (from==other || !units.ContainsKey(other.Id) && !clientActors.ContainsKey(other.Id)) continue;
                bool plant=other.Type.Kind==Kind.Plant;
                if (Math.Abs(x-other.X)<dx+(plant ? 40 : 25) && Math.Abs(y-other.Y)<dy+(plant ? 43 : 60))
                    hits.Add(Id(other.Id));
            }
            if (from!=null && playerJoined && Math.Abs(x-PointerX)<dx && Math.Abs(y-PointerY)<dy) hits.Add(LocalId);
            if (hits.Count>0) GardenEvents.Send(!server,server ? "OnMobHitMobServerEvent" : "OnMobHitMobClientEvent",
                new JObject { ["mobId"]=id, ["hittedMobList"]=hits });
        }
    }
}
