using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

internal static partial class GardenEntities
{
    static readonly HashSet<int> tickTypes = new HashSet<int>();

    /// <summary>
    /// 把实例编号转换为事件使用的字符串，无效来源统一为负一
    /// </summary>
    /// <param name="id">原生实体实例编号</param>
    /// <returns>事件使用的字符串编号，无效来源返回负一</returns>
    static string Id(int id) => id > 0 ? id.ToString() : "-1";

    /// <summary>
    /// 根据实例的类型编号查找带命名空间的标识符
    /// </summary>
    /// <param name="u">要查询的实体</param>
    /// <returns>包含命名空间的实体标识符</returns>
    static string Name(Unit u) => identifiers[u.Type.Id];

    static int hurtCooldown;

    /// <summary>
    /// 在敌人进入战场前询问模组是否阻止本次生成
    /// </summary>
    /// <param name="u">即将进入战场的敌人</param>
    /// <returns>监听器是否取消生成</returns>
    static bool CancelSpawn(Unit u)
    {
        return GardenEvents.Server("ServerSpawnMobEvent", new JObject {
            ["entityId"] = Id(u.Id), ["identifier"] = Name(u), ["realIdentifier"] = Name(u),
            ["type"] = u.Type.Id, ["baby"] = false, ["x"] = u.X, ["y"] = (double)(128 + 99 * u.Row),
            ["cancel"] = false });
    }

    /// <summary>
    /// 依次发送实体加入和种植事件，每次回调后检查实体是否仍在场
    /// </summary>
    /// <param name="u">已创建且完成行为挂接的实体</param>
    static void Announce(Unit u)
    {
        if (u.Announced) return;
        u.Announced = true;
        var data = new JObject { ["id"] = Id(u.Id), ["entityId"] = Id(u.Id), ["identifier"] = Name(u),
            ["engineTypeStr"] = Name(u), ["posX"] = u.X, ["posY"] = (double)(128 + 99 * u.Row),
            ["isBaby"] = false, ["row"] = u.Row, ["x"] = u.X, ["y"] = 128 + 99 * u.Row };
        GardenEvents.Server("AddEntityServerEvent", data);
        if (!units.ContainsKey(u.Id)) return;
        if (u.Type.Kind == Kind.Projectile)
            GardenEvents.Server("SpawnProjectileServerEvent", new JObject {
                ["projectileId"] = Id(u.Id), ["projectileIdentifier"] = Name(u), ["spawnerId"] = Id(u.Owner) });
        if (!units.ContainsKey(u.Id)) return;
        u.Visible = true;
        GardenEvents.Client("AddEntityClientEvent", data);
        if (u.Col >= 0 && units.ContainsKey(u.Id)) PlantEvent(u.Type.Id, u.Row, u.Col, u.Id);
    }

    // 实体表和生命值以宿主为准，死亡事件先于移除事件，归零后即不可再操作
    /// <summary>
    /// 检查实体是否已进入场景且仍存活，抛射物没有生命值，在场即可使用
    /// </summary>
    /// <param name="id">本局实体编号</param>
    /// <param name="unit">按编号查到的实体，仅在返回真时可用</param>
    /// <returns>实体是否已加入战场且仍存活</returns>
    static bool TryGetLivingEntity(int id, out Unit unit)
    {
        return units.TryGetValue(id, out unit) && unit.Announced &&
               (unit.Type.Kind == Kind.Projectile || unit.Health > 0);
    }

    /// <summary>
    /// 返回实体当前是否存活，生命归零后在死亡回调内即可查到 False
    /// </summary>
    /// <param name="id">本局实体编号</param>
    /// <returns>实体当前是否存活</returns>
    static bool IsEntityAlive(int id) => TryGetLivingEntity(id, out _);

    /// <summary>
    /// 直接销毁实例，不触发死亡事件，禁止在同一实体变更血量时重入
    /// </summary>
    /// <param name="id">待销毁的实体编号</param>
    /// <returns>是否成功销毁实体</returns>
    static bool DestroyEntity(int id)
    {
        if (!TryGetLivingEntity(id, out var unit) || unit.Changing) return false;
        RemoveUnit(id);
        return true;
    }

    /// <summary>
    /// 按脚本设血量为零执行击杀，允许血量变更前事件取消，抛射物不适用
    /// </summary>
    /// <param name="id">待击杀的实体编号</param>
    /// <returns>是否成功击杀实体</returns>
    static bool KillEntity(int id)
    {
        if (!TryGetLivingEntity(id, out var unit) || unit.Changing || unit.Type.Kind == Kind.Projectile)
            return false;
        return ChangeHealth(unit, 0, true, -1) == 0;
    }

    /// <summary>
    /// 释放宿主实例、格子及两端脚本引用，清场时不重复发送战斗内的自定义移除事件
    /// </summary>
    /// <param name="id">待移除的实体编号</param>
    /// <param name="clearing">是否正在清空整局实体</param>
    static void RemoveUnit(int id, bool clearing = false)
    {
        if (!units.TryGetValue(id, out var u)) return;
        units.Remove(id);
        watching.Remove(Id(id));
        if (u.Effects!=null)
            foreach (string name in new List<string>(u.Effects.Keys)) EndEffect(u,name);
        if (u.Col >= 0 && cells[u.Row,u.Col] == id) cells[u.Row,u.Col] = 0;
        if (!u.Announced) return;
        GardenEvents.Server("EntityRemoveEvent", new JObject {
            ["id"] = Id(id), ["entityId"] = Id(id), ["identifier"] = Name(u) });
        if (u.Visible)
            GardenEvents.Client("LeaveEntityClientEvent", new JObject { ["entityId"] = Id(id), ["playerId"] = LocalId });
        if (!clearing)
            GardenEvents.Server("core:removed", new JObject { ["entity_id"] = id });
    }

    /// <summary>
    /// 仅为已登记白名单的类型累积时间并派发每秒二十次的实体事件
    /// </summary>
    /// <param name="u">本步更新的实体</param>
    /// <param name="dt">本步经过的游戏秒数</param>
    static void EntityTick(Unit u, double dt)
    {
        if (!tickTypes.Contains(u.Type.Id)) return;
        u.TickTime += dt;
        if (u.TickTime + 1e-9 < .05) return;
        u.TickTime -= .05;
        GardenEvents.Server("EntityTickServerEvent", new JObject {
            ["entityId"] = Id(u.Id), ["identifier"] = Name(u) });
    }

    /// <summary>
    /// 余额实际变化时同步旧值、新值和增量
    /// </summary>
    /// <param name="value">调整后的阳光余额</param>
    static void ChangeSun(int value)
    {
        if (Sun == value) return;
        int before = Sun;
        Sun = value;
        GardenEvents.Server("SunChangeEvent", new JObject {
            ["from"] = before, ["to"] = Sun, ["delta"] = Sun - before });
    }

    /// <summary>
    /// 派发种植前或种植后事件，种植前允许模组取消
    /// </summary>
    /// <param name="type">植物类型编号</param>
    /// <param name="row">种植行号</param>
    /// <param name="col">种植列号</param>
    /// <param name="id">种植前传零，种植后传新实例编号</param>
    /// <returns>种植前返回是否允许继续，种植完成后返回真</returns>
    static bool PlantEvent(int type, int row, int col, int id)
    {
        var data = new JObject { ["identifier"] = identifiers[type], ["row"] = row, ["col"] = col,
            ["cost"] = types[type].Cost, ["playerId"]=activePlanter ?? LocalId };
        if (id == 0)
        {
            data["cancel"] = false;
            return !GardenEvents.Server("PlantBeforeEvent", data);
        }
        data["entityId"] = Id(id);
        GardenEvents.Server("PlantAfterEvent", data);
        return true;
    }

    /// <summary>
    /// 发送攻击者、目标和攻击方式，供服务端模组监听
    /// </summary>
    /// <param name="source">发起攻击的实体</param>
    /// <param name="target">受到攻击的实体</param>
    /// <param name="kind">攻击方式</param>
    static void Attack(Unit source, int target, string kind)
    {
        GardenEvents.Server("EntityAttackEvent", new JObject {
            ["entityId"] = Id(source.Id), ["targetId"] = Id(target), ["attackType"] = kind });
    }

    /// <summary>
    /// 通知服务端弹体即将命中，返回是否跳过当前目标
    /// </summary>
    /// <param name="shot">即将命中的抛射物</param>
    /// <param name="target">本次命中的目标</param>
    /// <returns>是否取消本次命中</returns>
    static bool CancelHit(Unit shot, Unit target)
    {
        return GardenEvents.Server("ProjectileDoHitEffectEvent", new JObject {
            ["id"] = Id(shot.Id), ["srcId"] = Id(shot.Owner), ["targetId"] = Id(target.Id),
            ["hitTargetType"] = "ENTITY", ["hitFace"] = -1, ["x"] = shot.X,
            ["y"] = (double)(116 + 99 * shot.Row),
            ["blockPosX"] = 0, ["blockPosY"] = 0, ["cancel"] = false });
    }

    /// <summary>
    /// 变更实例生命上限，必要时同步降低当前生命值
    /// </summary>
    /// <param name="u">目标实体</param>
    /// <param name="value">新的生命值上限</param>
    /// <returns>变更是否通过校验且未被监听器取消</returns>
    static bool SetMaxHealth(Unit u, double value)
    {
        if (u.Changing || value <= 0 || u.MaxHealth <= 0 || double.IsInfinity(value) || double.IsNaN(value)) return false;
        if (value == u.MaxHealth) return true;
        u.Changing = true;
        try
        {
            var change = new JObject { ["entityId"] = Id(u.Id), ["from"] = u.MaxHealth, ["to"] = value,
                ["byScript"] = true, ["attribute"] = "maxHealth", ["cancel"] = false };
            if (GardenEvents.Server("HealthChangeBeforeServerEvent", change)) return false;
            if (u.Health > value)
            {
                change["from"] = u.Health;
                change["attribute"] = "health";
                if (GardenEvents.Server("HealthChangeBeforeServerEvent", change)) return false;
                u.Health = value;
                change.Remove("cancel");
                GardenEvents.Server("HealthChangeServerEvent", change);
                change.Remove("byScript");
                GardenEvents.Client("HealthChangeClientEvent", change);
            }
            u.MaxHealth = value;
            return true;
        }
        finally { u.Changing = false; }
    }

    /// <summary>
    /// 从脚本伤害请求读取来源、原因和标签，返回伤害结算后的生命值
    /// </summary>
    /// <param name="request">包含目标、伤害值、攻击者、原因和自定义标签的请求</param>
    /// <returns>伤害结算后的剩余生命值</returns>
    static double Hurt(JObject request)
    {
        var u = units[(int)request["entityId"]];
        return ChangeHealth(u, (double)request["damage"], false, (int)request["attackerId"],
                            (string)request["cause"], (string)request["customTag"], (int)request["childId"]);
    }

    /// <summary>
    /// 统一处理伤害、脚本设血量和死亡流程，免伤只拦截普通伤害，返回实际剩余生命值
    /// </summary>
    /// <param name="u">目标实体</param>
    /// <param name="amount">脚本设置时为目标生命值，普通攻击时为伤害量</param>
    /// <param name="byScript">是否由脚本直接设置生命值</param>
    /// <param name="sourceId">攻击者或抛射物的实例编号</param>
    /// <param name="sourceCause">伤害原因，省略时由宿主判断</param>
    /// <param name="tag">伤害事件携带的自定义标签</param>
    /// <param name="child">关联的子实体编号，负一表示不存在</param>
    /// <returns>完成伤害和事件处理后的实际生命值</returns>
    static double ChangeHealth(Unit u, double amount, bool byScript, int sourceId,
                               string sourceCause = null, string tag = "", int child = -1)
    {
        if (u.Changing || (!byScript && u.Immune) || u.Health <= 0 || double.IsNaN(amount) || double.IsInfinity(amount)) return u.Health;
        u.Changing = true;
        try
        {
            double before = u.Health;
            units.TryGetValue(sourceId, out var source);
            bool shot = source?.Type.Kind == Kind.Projectile;
            string attacker = Id(shot ? source.Owner : sourceId);
            string cause = sourceCause ?? (byScript ? "script" : shot ? "projectile" : "entity_attack");
            if (!byScript)
            {
                amount = Math.Max(0, amount);
                string projectile = Id(shot ? sourceId : child);
                double raw = GardenEvents.Send(false, "DamageEvent", new JObject {
                    ["entityId"] = Id(u.Id), ["srcId"] = attacker, ["projectileId"] = projectile,
                    ["damage"] = amount, ["absorption"] = 0, ["cause"] = cause, ["customTag"] = tag });
                if (raw >= 0 && !double.IsInfinity(raw)) amount = raw;
                if (u.HurtTicks > 0) amount = Math.Max(0, amount - u.LastHurt);
                if (amount == 0) return before;
                double edited = GardenEvents.Send(false, "ActuallyHurtServerEvent", new JObject {
                    ["entityId"] = Id(u.Id), ["srcId"] = attacker, ["projectileId"] = projectile,
                    ["damage"] = amount, ["invulnerableTime"] = u.HurtTicks, ["lastHurt"] = u.LastHurt,
                    ["cause"] = cause, ["customTag"] = tag });
                if (edited >= 0 && !double.IsInfinity(edited)) amount = edited;
            }
            double after = Math.Max(0, Math.Min(u.MaxHealth, byScript ? amount : before - amount));
            if (before == after || !units.ContainsKey(u.Id)) return before;
            var change = new JObject { ["entityId"] = Id(u.Id), ["from"] = before, ["to"] = after,
                                      ["attribute"] = "health", ["byScript"] = byScript, ["cancel"] = false };
            if (GardenEvents.Server("HealthChangeBeforeServerEvent", change) || !units.ContainsKey(u.Id)) return before;
            u.Health = after;
            change.Remove("cancel");
            GardenEvents.Server("HealthChangeServerEvent", change);
            change.Remove("byScript");
            GardenEvents.Client("HealthChangeClientEvent", change);
            if (!byScript)
            {
                double actual = before - after;
                u.LastHurt = u.HurtTicks > 0 ? u.LastHurt + actual : actual;
                u.HurtTicks = hurtCooldown;
                GardenEvents.Server("ActorHurtServerEvent", new JObject {
                    ["entityId"] = Id(u.Id), ["cause"] = cause, ["damage"] = actual,
                    ["absorbedDamage"] = 0, ["customTag"] = tag });
            }
            if (after == 0)
            {
                GardenEvents.Server("MobDieEvent", new JObject {
                    ["id"] = Id(u.Id), ["attacker"] = attacker, ["cause"] = cause, ["customTag"] = tag });
                RemoveUnit(u.Id);
            }
            return after;
        }
        finally { u.Changing = false; }
    }
}
