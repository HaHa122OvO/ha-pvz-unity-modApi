using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

// 服务端推进战斗，配置按类型保存，战斗状态按实例保存
// 命令与 mod/common/entities.py 对应，所有 ID 都是本局的正整数
internal static partial class GardenEntities
{
    /// <summary>
    /// 定义原生实体命令的回调签名，返回写入结果缓冲区的数值个数
    /// </summary>
    /// <param name="op">实体操作编号</param>
    /// <param name="id">实体实例编号或类型编号，按操作确定</param>
    /// <param name="a">第一个数值参数，含义由操作编号决定</param>
    /// <param name="b">第二个数值参数，含义由操作编号决定</param>
    /// <param name="c">第三个数值参数，含义由操作编号决定</param>
    /// <param name="d">第四个数值参数，含义由操作编号决定</param>
    /// <param name="output">由调用方提供的数值结果缓冲区</param>
    /// <returns>写入缓冲区的元素数量，失败时返回负一</returns>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate int EntityCall(int op, int id, double a, double b, double c, double d, IntPtr output);
    internal static readonly EntityCall Callback = Execute;

    enum Op { Reset, Spawn, DestroyEntity, Step, Damage, SetHealth, Buy, Victim, Fire, GetSun, SetSun, AddSun, Announce, Plant, TickType, Loaded, MaxHealth, HurtCD, Day, Rows, Board, Query, UnlockPlant, IsPlantUnlocked, UnlockedPlants, ResolveBattle, IsEntityAlive, KillEntity, BindApi, StartTick, EndTick, ClientFrame }
    enum Kind { Plant, Enemy, Projectile }
    enum Action { None, Fired, Converted, Hit, Expired, Bite, Landed }

    sealed class Definition
    {
        public int Id, Ammo, Ignite, Facing = 1;
        public Kind Kind;
        public SpriteGraph Sprites;
        public double Health, Cost, Cooldown, Ready, Interval, Speed, Damage, Range, SlamDamage;
        public bool Walker, Vault, Trigger;
        public int Burst = 1, BlastRows;
        public EffectType OnHit;
        public double Duration;
        public int Amplifier;
        public double Fuse, Radius, BlastDamage, Chomp, Digest;
    }

    sealed class Unit
    {
        public int Id, Row, Direction, Owner, Col = -1;
        public bool Announced, Visible, Changing;
        public double TickTime, LastHurt, MaxHealth, Y, Angle;
        public bool Immune, Blocked, Frozen, JustStarted;
        public List<string> Tags;
        public Newtonsoft.Json.Linq.JObject Data, Overrides;
        public string SavedData;
        public int HurtTicks, Shots;
        public bool Jumped;
        public double Age, Jump;
        public Dictionary<string,Effect> Effects;
        public bool Applying;
        public HashSet<int> PassThrough;
        public Definition Type;
        public SpriteState Sprite;
        public double Elapsed;
        public Dictionary<int,float> Variables;
        public double ChewTime = -1;
        public double X, Health, Attack, Shot = .3, Bite = .3, Landing = -1;
    }

    static readonly Dictionary<int, Definition> types = new Dictionary<int, Definition>();
    static readonly Dictionary<int, Unit> units = new Dictionary<int, Unit>();
    static readonly List<int> victims = new List<int>();
    [ThreadStatic] static double[] result;
    [ThreadStatic] static int depth;
    static int serial;

    /// <summary>
    /// 当前关卡可用的阳光数量
    /// </summary>
    internal static int Sun { get; private set; }

    /// <summary>
    /// 将阳光余额限制在非负整数范围，拒绝非数值输入
    /// </summary>
    /// <param name="value">变更后的阳光数值</param>
    /// <returns>限定在非负整数范围的阳光余额</returns>
    static int Balance(double value)
    {
        if (double.IsNaN(value)) throw new ArgumentOutOfRangeException(nameof(value));
        return (int)Math.Max(0, Math.Min(int.MaxValue, value));
    }

    /// <summary>
    /// 释放当前包的实体、类型、计时器和事件状态，准备重新加载
    /// </summary>
    internal static void Clear()
    {
        SaveWorldData();
        ResetSession();
        timers.Clear();
        tickMillis=0;
        levelData=null;
        units.Clear();
        tickTypes.Clear();
        hurtCooldown = 0;
        GardenEvents.Reset();
        levelConfig = null;
        ClearPacks();
        types.Clear();
        byName.Clear();
        behaviors.Clear();
        // 同一场景重开时脚本系统仍持有旧 ID，避免复用后误删新实体
        serial = 0;
        Reset();
    }

    /// <summary>
    /// 重开对局时清除实体、阳光和冷却，保留已加载的类型及递增编号
    /// </summary>
    static void Reset()
    {
        foreach (int id in new List<int>(units.Keys)) RemoveUnit(id, clearing: true);
        units.Clear();
        watching.RemoveWhere(id=>id!=LocalId);
        victims.Clear();
        clientActors.Clear();
        GardenDrawing.Clear();
        GardenTextBoards.Clear();
        ResetOutcome();
        Sun = 0;
        ResetBoard();
        foreach (var type in types.Values) type.Ready = 0;
    }

    /// <summary>
    /// 按类型创建独立实例并初始化生命值和动画，暂不通知客户端
    /// </summary>
    /// <param name="type">实体类型编号</param>
    /// <param name="row">棋盘行号</param>
    /// <param name="x">画布横坐标</param>
    /// <param name="direction">行进方向，正一向右，负一向左</param>
    /// <returns>尚未通知客户端的原生实体</returns>
    static Unit Spawn(int type, int row, double x, int direction)
    {
        var def = types[type];
        var u = new Unit { Id = ++serial, Type = def, Y = 128 + row * 99, Health = def.Health, MaxHealth = def.Health, Row = row,
                           X = x, Direction = direction };
        u.Sprite = def.Sprites?.Initial;
        units.Add(u.Id, u);
        return u;
    }

    /// <summary>
    /// 统一处理脚本创建和关卡生成的实体，在挂接行为前派发可取消的出怪事件
    /// </summary>
    /// <param name="type">实体类型编号</param>
    /// <param name="row">棋盘行号</param>
    /// <param name="x">出生横坐标</param>
    /// <param name="direction">行进方向</param>
    /// <returns>原生实体，取消生成时返回空引用</returns>
    static Unit TrySpawn(int type, int row, double x, int direction)
    {
        var unit = Spawn(type, row, x, direction);
        if (unit.Type.Kind != Kind.Enemy || !CancelSpawn(unit)) return unit;
        units.Remove(unit.Id);
        return null;
    }

    /// <summary>
    /// 执行原生实体请求，为事件中的嵌套调用隔离返回缓冲区
    /// </summary>
    /// <param name="op">实体操作编号</param>
    /// <param name="id">实体实例编号或类型编号，按操作确定</param>
    /// <param name="a">第一个数值参数，含义由操作编号决定</param>
    /// <param name="b">第二个数值参数，含义由操作编号决定</param>
    /// <param name="c">第三个数值参数，含义由操作编号决定</param>
    /// <param name="d">第四个数值参数，含义由操作编号决定</param>
    /// <param name="output">由调用方提供的数值结果缓冲区</param>
    /// <returns>写入缓冲区的元素数量，异常时返回负一</returns>
    [AOT.MonoPInvokeCallback(typeof(EntityCall))]
    static int Execute(int op, int id, double a, double b, double c, double d, IntPtr output)
    {
        // 监听器内允许再次调用实体 API，外层返回缓冲不能被覆盖
        if (result==null) result = new double[8];
        var previous = result;
        if (depth++ != 0) result = new double[8];
        try
        {
            Array.Clear(result, 0, result.Length);
            int count = Command((Op)op, id, a, b, c, d);
            if (count > 0) Marshal.Copy(result, 0, output, count);
            return count;
        }
        catch (Exception error)
        {
            UnityEngine.Debug.LogException(error);
            return -1;
        }
        finally { result = previous; depth--; }
    }

    /// <summary>
    /// 按操作码执行实体或棋盘命令，返回写入结果数组的元素数
    /// </summary>
    /// <param name="op">实体操作编号</param>
    /// <param name="id">实体实例编号或类型编号，按操作确定</param>
    /// <param name="a">第一个数值参数，含义由操作编号决定</param>
    /// <param name="b">第二个数值参数，含义由操作编号决定</param>
    /// <param name="c">第三个数值参数，含义由操作编号决定</param>
    /// <param name="d">第四个数值参数，含义由操作编号决定</param>
    /// <returns>本次命令写入的结果数量</returns>
    static int Command(Op op, int id, double a, double b, double c, double d)
    {
        if (GardenTransport.Connected && !GardenTransport.Server &&
            op!=Op.BindApi && op!=Op.Query && op!=Op.ClientFrame)
            throw new InvalidOperationException("客户端无权执行战斗命令");
        switch (op)
        {
            case Op.BindApi:
                GardenModApi.Bind();

#if UNITY_5_3_OR_NEWER
                gameVersion = UnityEngine.Application.version;
#endif
                timers.Clear();
                break;
            case Op.StartTick: StartTick(); break;
            case Op.EndTick:
                tickMillis=(System.Diagnostics.Stopwatch.GetTimestamp()-tickStart)*1000.0/System.Diagnostics.Stopwatch.Frequency;
                break;
            case Op.ClientFrame:
                // 在客户端持有解释器锁期间读取音源绑定的实体位置
                PointerX=b; PointerY=c;
                AudioUpdate?.Invoke((float)a);
                AdvanceTimers(true,a);
                foreach (var local in clientActors.Values) AdvanceSprite(local,a);
                break;
            case Op.Reset: Reset(); break;
            case Op.Spawn:
                result[0] = TrySpawn(id, (int)a, b, (int)c)?.Id ?? 0;
                return 1;
            case Op.IsEntityAlive: result[0] = IsEntityAlive(id) ? 1 : 0; return 1;
            case Op.DestroyEntity: result[0] = DestroyEntity(id) ? 1 : 0; return 1;
            case Op.KillEntity: result[0] = KillEntity(id) ? 1 : 0; return 1;
            case Op.Announce: Announce(units[id]); break;
            case Op.Plant:
                return BoardResult(PlacePlant(id, (int)a, (int)b, c, d != 0));
            case Op.Day: result[0] = GardenRun.Day; return 1;
            case Op.ResolveBattle:
                ResolveBattle();
                break;
            case Op.UnlockPlant:
            case Op.IsPlantUnlocked:
                if (identifiers.TryGetValue(id, out string plantName))
                    result[0] = (op == Op.UnlockPlant ? Progress.Unlock(plantName) : Progress.IsUnlocked(plantName)) ? 1 : 0;
                return 1;
            case Op.UnlockedPlants:
                int count = 0;
                foreach (string name in Progress.Available.Skip(id).Take(result.Length))
                    result[count++] = byName[name].Id;
                return count;
            case Op.Rows: rowMask = id & 31; break;
            case Op.Board:
                int changed = BoardInput(id, a, b, c);
                if (BoardHint!=null || BoardSound!=null)
                    GardenEvents.Client("_BoardFeedback",new Newtonsoft.Json.Linq.JObject {
                        ["message"]=BoardHint, ["sound"]=BoardSound });
                return BoardResult(changed);
            case Op.TickType:
                result[0] = types.ContainsKey(id) && tickTypes.Add(id) ? 1 : 0;
                return 1;
            case Op.Loaded:
                GardenEvents.Server("LoadServerAddonScriptsAfter");

                break;
            case Op.Query:
                int slot = (int)a;
                if (slot < 1 || slot > defaults.Count) return 0;
                if (!units.TryGetValue(id,out var actor)) clientActors.TryGetValue(id,out actor);
                if (actor == null && id != 0) return 0;
                if (b != 0)
                {
                    if (actor == null || float.IsNaN((float)c) || float.IsInfinity((float)c)) return 0;
                    if (actor.Variables == null) actor.Variables = new Dictionary<int,float>();
                    bool variableChanged = ReadVariable(actor,slot) != (float)c;
                    actor.Variables[slot] = (float)c;
                    // 客户端可能在下个服务端逻辑步前复位脉冲，写入时立即检查状态但不推进播放时间
                    if (variableChanged && !actor.Frozen)
                    {
                        var before=actor.Sprite;
                        AdvanceSprite(actor,0);
                        if (actor.Sprite!=before) actor.JustStarted=true;
                    }
                }
                result[0] = ReadVariable(actor,slot);
                return 1;
            case Op.Step:
                var u = units[id];
                if (u.HurtTicks > 0) u.HurtTicks--;
                double scaled=TickEffects(u,a);
                if (units.ContainsKey(id)) EntityTick(u, a);
                var action = !u.Blocked && units.ContainsKey(id) ? Step(u, scaled, (int)b) : Action.None;
#if GARDEN_FIXTURE
                // 单解释器逐步测试不建立客户端镜像，按同样的逻辑步推进动画
                if (!GardenTransport.Connected && !u.Frozen) AdvanceSprite(u,a);
#endif
                result[0] = u.X;
                result[1] = u.Attack;
                result[2] = u.Landing;
                result[3] = (int)action;
                if (u.Type.Kind == Kind.Enemy)
                {
                    // 啃咬进度与实际伤害共用时钟，减速或冻结时动画同步变化
                    result[6] = u.ChewTime;
                    result[7] = u.Jump > 0 ? u.Jump : u.Jumped ? -1 : 0;
                }
                return 8;
            case Op.MaxHealth:
                result[0] = SetMaxHealth(units[id], a) ? 1 : 0;
                return 1;
            case Op.HurtCD:
                hurtCooldown = (int)a;
                if (hurtCooldown == 0)
                    foreach (var item in units.Values) item.HurtTicks = 0;
                break;
            case Op.Damage:
            case Op.SetHealth:
                var target = units[id];
                result[0] = ChangeHealth(target, a, op == Op.SetHealth, (int)b);
                return 1;
            case Op.GetSun: result[0] = Sun; return 1;
            case Op.SetSun: ChangeSun(Balance(a)); result[0] = Sun; return 1;
            case Op.AddSun: ChangeSun(Balance(Sun + a)); result[0] = Sun; return 1;
            case Op.Buy:
                var plant = types[id];
                bool ok = a >= plant.Ready && Sun >= plant.Cost;
                if (ok && b != 0)
                {
                    plant.Ready = a + plant.Cooldown;
                    ChangeSun(Sun - (int)plant.Cost);
                }
                result[0] = ok ? 1 : 0;
                result[1] = plant.Ready;
                result[2] = Sun;
                return 3;
            case Op.Victim:
                result[0] = victims[id];
                return 1;
            case Op.Fire:
                if (types[(int)a].Kind != Kind.Projectile) throw new ArgumentException("无效弹体");
                Fire(units[id], (int)a, (int)b, false);
                return 8;
            default: throw new ArgumentException("Unknown entity operation");
        }
        return 0;
    }

    /// <summary>
    /// 推进单个实体的移动、攻击和技能计时，将本步动作交给脚本同步
    /// </summary>
    /// <param name="u">参与本步模拟的实体</param>
    /// <param name="dt">本步经过的秒数</param>
    /// <param name="flags">禁用原生移动与攻击的标记位</param>
    /// <returns>实体本步产生的战斗动作</returns>
    static Action Step(Unit u, double dt, int flags)
    {
        u.Age += dt;
        u.Attack -= dt;
        u.Shot -= dt;
        double nextChew=u.ChewTime<0 ? 0 : u.ChewTime+dt;
        u.ChewTime=-1;
        u.Bite -= dt;
        var type = u.Type;
        bool move = (flags & 1) == 0, attack = (flags & 2) == 0;
        if (type.Kind == Kind.Projectile)
            return move ? Fly(u, dt) : Action.None;
        if (type.Walker && move)
        {
            if (u.Jump > 0)
            {
                double step = Math.Min(u.Jump, dt);
                u.X -= 94 * step / .75;
                u.Jump -= step;
                if (u.X < 137) breached = true;
                return Action.None;
            }
            Unit plant = null;
            foreach (var p in units.Values)
            {
                if (p.Row != u.Row || p.Type.Kind != Kind.Plant) continue;
                if (u.X - p.X > -16 && u.X - p.X < 52 && (plant == null || p.X > plant.X))
                    plant = p;
            }
            if (plant == null)
            {
                u.X -= type.Speed * dt * (u.Jumped ? .52 : 1);
                if (u.X < 137) breached = true;
            }
            else if (type.Vault && !u.Jumped)
            {
                u.Jump = .75;
                u.Jumped = true;
            }
            else if (attack)
            {
                u.Attack = .2;
                u.ChewTime=nextChew;
                if (u.Bite <= 0)
                {
                    u.Bite = .5;
                    Attack(u, plant.Id, "bite");
                    result[4] = plant.Id;
                    result[5] = type.Damage * .5;
                    return Action.Bite;
                }
            }
        }
        if (!attack) return Action.None;
        if (type.Radius > 0 && u.Age >= type.Fuse)
        {
            victims.Clear();
            foreach (var enemy in units.Values)
                if (enemy.Type.Kind == Kind.Enemy && Math.Abs(enemy.Row - u.Row) <= type.BlastRows &&
                    Math.Abs(enemy.X - u.X) <= type.Radius && (!type.Trigger || enemy.Jump <= 0))
                    victims.Add(enemy.Id);
            if (!type.Trigger || victims.Count > 0)
            {
                result[4] = victims.Count;
                result[5] = type.BlastDamage;
                Attack(u, -1, "blast");
                return Action.Landed;
            }
        }
        if (type.Chomp > 0 && u.Attack <= 0)
        {
            Unit closest = null;
            foreach (var z in units.Values)
                if (z.Type.Kind == Kind.Enemy && z.Row == u.Row && z.Jump <= 0 && z.X >= u.X - 20 &&
                    z.X <= u.X + type.Chomp && (closest == null || z.X < closest.X)) closest = z;
            if (closest != null)
            {
                u.Attack = type.Digest;
                Attack(u, closest.Id, "chomp");
                result[4] = closest.Id;
                result[5] = closest.Health;
                return Action.Bite;
            }
        }
        if (type.Range > 0)
        {
            if (u.Landing >= 0 && u.Attack <= 0)
            {
                victims.Clear();
                foreach (var z in units.Values)
                    if (z.Row == u.Row && z.Type.Kind == Kind.Enemy && Math.Abs(z.X - u.Landing) < 65)
                        victims.Add(z.Id);
                result[4] = victims.Count;
                result[5] = type.SlamDamage;
                return Action.Landed;
            }
            if (u.Landing < 0)
            {
                foreach (var z in units.Values)
                    if (z.Row == u.Row && z.Type.Kind == Kind.Enemy && z.X - u.X > -30 &&
                        z.X - u.X < type.Range && (u.Landing < 0 || z.X < u.Landing))
                        u.Landing = z.X;
                if (u.Landing >= 0) { u.Attack = .45; Attack(u, -1, "slam"); }
            }
            if (u.Landing >= 0) return Action.None;
        }
        if (type.Ammo != 0 && u.Shot <= 0)
        {
            foreach (var z in units.Values)
            {
                if (z.Row != u.Row || z.Type.Kind != Kind.Enemy || (z.X - u.X) * type.Facing < -22) continue;
                if (u.Shots == 0) u.Shots = type.Burst;
                u.Shot = --u.Shots > 0 ? .18 : Math.Max(.1, type.Interval - .18 * (type.Burst - 1));
                u.Attack = .5;
                return Fire(u, type.Ammo, type.Facing, false, z.Id);
            }
        }
        return Action.None;
    }

    /// <summary>
    /// 根据发射方向创建弹体，点燃转化时沿用原发射者
    /// </summary>
    /// <param name="source">发射抛射物的实体</param>
    /// <param name="type">实体类型编号</param>
    /// <param name="direction">行进方向，正一向右，负一向左</param>
    /// <param name="convert">是否允许转换抛射物类型</param>
    /// <param name="target">追踪目标编号，负一表示没有目标</param>
    /// <returns>发射产生的动作类型</returns>
    static Action Fire(Unit source, int type, int direction, bool convert, int target = -1)
    {
        double x = source.X + (convert ? 0 : direction * 27);
        if (!convert)
        {
            Attack(source, target, "projectile");
            if (!units.ContainsKey(source.Id)) return Action.None;
        }
        Unit shot = Spawn(type, source.Row, x, direction);
        shot.Owner = convert ? source.Owner : source.Id;
        result[4] = shot.Id;
        result[5] = type;
        result[6] = x;
        result[7] = direction;
        return convert ? Action.Converted : Action.Fired;
    }

    // 沿本帧整段轨迹取最先接触的目标，支持向左发射和高速弹体
    /// <summary>
    /// 沿本步运动轨迹选择最先碰到的目标，避免高速弹体跳过敌人
    /// </summary>
    /// <param name="shot">本步飞行的抛射物</param>
    /// <param name="dt">本步经过的秒数</param>
    /// <returns>飞行、命中或离场产生的动作</returns>
    static Action Fly(Unit shot, double dt)
    {
        double distance = shot.Type.Speed * dt;
        int dir = shot.Direction;
        double nearest = double.PositiveInfinity;
        Unit hit = null;
        foreach (var other in units.Values)
        {
            if (other.Row != shot.Row || (shot.PassThrough?.Contains(other.Id) ?? false)) continue;
            bool enemy = other.Type.Kind == Kind.Enemy;
            if (!enemy && (other.Type.Ignite == 0 || other.Type.Ignite == shot.Type.Id)) continue;
            double radius = enemy ? 25 : 12;
            double along = (other.X - shot.X) * dir;
            if (along < -radius || along > distance + radius) continue;
            double contact = Math.Max(0, along - radius);
            if (contact < nearest || (contact == nearest && !enemy))
            {
                nearest = contact;
                hit = other;
            }
        }
        shot.X += dir * Math.Min(distance, nearest);
        if (hit != null)
        {
            if (hit.Type.Kind == Kind.Plant) return Fire(shot, hit.Type.Ignite, dir, true);
            if (CancelHit(shot, hit))
            {
                if (shot.PassThrough == null) shot.PassThrough = new HashSet<int>();
                shot.PassThrough.Add(hit.Id);
                return Action.None;
            }
            if (shot.Type.OnHit!=null && units.ContainsKey(hit.Id))
                ApplyEffect(hit,shot.Type.OnHit,shot.Type.Duration,shot.Type.Amplifier,true);
            result[4] = hit.Id;
            result[5] = shot.Type.Damage;
            return Action.Hit;
        }
        if (shot.X >= 0 && shot.X <= 1070) return Action.None;
        return Action.Expired;
    }
}
