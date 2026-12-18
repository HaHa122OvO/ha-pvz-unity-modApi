using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

// 菜单和战场跨场景共享选择，实体、阳光与冷却仅属于当前局
internal static class GardenRun
{
    /// <summary>
    /// 当前白天关卡序号，零表示独立调试关
    /// </summary>
    internal static int Day { get; set; }

    /// <summary>
    /// 玩家确认的本局植物卡组
    /// </summary>
    internal static string[] Deck { get; set; } = Array.Empty<string>();

    /// <summary>
    /// 返回选卡界面时要打开的关卡序号
    /// </summary>
    internal static int ChooseDay { get; set; }

    /// <summary>
    /// 本次运行是否播放菜单音乐
    /// </summary>
    internal static bool MenuMusic { get; set; } = true;

    /// <summary>
    /// 本次运行是否播放菜单音效
    /// </summary>
    internal static bool MenuEffects { get; set; } = true;
}

internal static partial class GardenEntities
{
    const int Shovel = -1;
    static readonly int[,] cells = new int[5, 9];
    static int selected, page, rowMask;
    static bool placing;
    static string[] deck = Array.Empty<string>();

    /// <summary>
    /// 除内置核心模组以外的已加载模组数量
    /// </summary>
    internal static int ModCount => Math.Max(0, mods.Count - 1);

    /// <summary>
    /// 当前加载的全部植物卡标识符，按登记顺序去重
    /// </summary>
    internal static IEnumerable<string> AllCards => cards.Values<string>().Distinct();

    /// <summary>
    /// 当前卡组页面显示的卡片数量
    /// </summary>
    internal static int CardCount => Math.Min(5, deck.Length - page * 5);

    /// <summary>
    /// 本局卡组是否需要分页显示
    /// </summary>
    internal static bool HasPages => deck.Length > 5;

    /// <summary>
    /// 当前是否选中了植物种子或铲子
    /// </summary>
    internal static bool HasChoice => selected != 0;

    /// <summary>
    /// 当前是否选中了铲子
    /// </summary>
    internal static bool HasShovel => selected == Shovel;

    /// <summary>
    /// 获取实体指定贴图的资源路径，省略键时使用默认贴图
    /// </summary>
    /// <param name="name">实体类型标识符</param>
    /// <param name="key">客户端实体定义中的贴图键</param>
    /// <returns>对应贴图的资源路径</returns>
    internal static string Texture(string name, string key = "default")
        => (string)clientDefinitions[name]["textures"][key];

    /// <summary>
    /// 读取装饰物在实体贴图上的位置和大小
    /// </summary>
    /// <param name="name">实体类型标识符</param>
    /// <returns>按配置顺序排列的装饰物位置和尺寸</returns>
    internal static int[] Hat(string name) => clientDefinitions[name]["hatPlacement"].Values<int>().ToArray();

    /// <summary>
    /// 返回种植一张卡片所需的阳光
    /// </summary>
    /// <param name="name">植物标识符</param>
    /// <returns>种植所需的阳光数量</returns>
    internal static int Price(string name) => (int)byName[name].Cost;

    /// <summary>
    /// 把当前页的槽位换算为卡组中的植物标识符
    /// </summary>
    /// <param name="slot">从零开始的当前页卡槽编号</param>
    /// <returns>卡槽对应的植物标识符</returns>
    internal static string CardAt(int slot) => deck[page * 5 + slot];

    /// <summary>
    /// 判断指定植物是否为玩家当前选择的种子
    /// </summary>
    /// <param name="name">植物标识符</param>
    /// <returns>是否已选中该植物</returns>
    internal static bool Selected(string name) => selected == byName[name].Id;

    /// <summary>
    /// 返回植物完整冷却时长，单位为游戏秒
    /// </summary>
    /// <param name="name">植物标识符</param>
    /// <returns>一次种植后的完整冷却秒数</returns>
    internal static double Cooldown(string name) => byName[name].Cooldown;

    /// <summary>
    /// 计算距离下次可以种植还要等待的秒数
    /// </summary>
    /// <param name="name">植物标识符</param>
    /// <param name="time">本局已经过的游戏秒数</param>
    /// <returns>剩余冷却秒数，冷却完成时为零</returns>
    internal static double Remaining(string name, double time) => Math.Max(0, byName[name].Ready - time);

    /// <summary>
    /// 选中植物的预览贴图路径，未选中植物时为空字符串
    /// </summary>
    internal static string Preview => selected > 0 ? Texture(identifiers[selected]) : "";

    /// <summary>
    /// 检查行号是否在当前关卡开放的草坪范围内
    /// </summary>
    /// <param name="row">从零开始的草坪行号</param>
    /// <returns>该行是否在关卡开放范围内</returns>
    internal static bool OpenRow(int row) => row >= 0 && row < 5 && (rowMask & (1 << row)) != 0;

    /// <summary>
    /// 判断目标格子是否开放且没有植物占用
    /// </summary>
    /// <param name="row">目标行号</param>
    /// <param name="col">目标列号</param>
    /// <returns>目标格是否允许种植</returns>
    internal static bool Free(int row, int col) => OpenRow(row) && col >= 0 && col < 9 && cells[row,col] == 0;

    /// <summary>
    /// 清空棋盘占位和选中状态，按存档过滤本局卡组
    /// </summary>
    static void ResetBoard()
    {
        selected = page = 0;
        placing = false;
        rowMask = 31;
        Array.Clear(cells, 0, cells.Length);
        deck = GardenRun.Day > 0 ? GardenRun.Deck.Where(name => Progress != null && Progress.IsUnlocked(name)).Distinct().Take(5).ToArray()
                                 : AllCards.ToArray();
        if (deck.Length == 0 && Progress != null) deck = Progress.Available.Take(1).ToArray();
    }

    /// <summary>
    /// 最近一次棋盘操作产生的提示文字
    /// </summary>
    internal static string BoardHint { get; private set; }

    /// <summary>
    /// 最近一次棋盘操作需要播放的反馈音效
    /// </summary>
    internal static string BoardSound { get; private set; }

    /// <summary>
    /// 检查冷却和阳光是否允许种植，并提供失败提示
    /// </summary>
    /// <param name="type">待种植的植物定义</param>
    /// <param name="time">本局已经过的游戏秒数</param>
    /// <returns>植物是否已冷却且阳光充足</returns>
    static bool CanBuy(Definition type, double time)
    {
        if (type.Ready > time) BoardHint = "种子正在恢复";
        else if (type.Cost > Sun) BoardHint = "阳光不足";
        else return true;
        return false;
    }

    /// <summary>
    /// 校验格子、派发可取消的种植事件，成功后登记实例并按需扣费
    /// </summary>
    /// <param name="typeId">植物类型编号</param>
    /// <param name="row">目标行号</param>
    /// <param name="col">目标列号</param>
    /// <param name="time">本局已经过的游戏秒数</param>
    /// <param name="paid">是否检查卡组和冷却并扣除阳光</param>
    /// <returns>新植物实例编号，种植失败或被取消时返回零</returns>
    static int PlacePlant(int typeId, int row, int col, double time, bool paid)
    {
        if (placing || !Free(row,col) || !types.TryGetValue(typeId, out var type) || type.Kind != Kind.Plant)
            return 0;
        if (paid && (!deck.Contains(identifiers[typeId]) || !CanBuy(type,time))) return 0;
        placing = true;
        try
        {
            if (!PlantEvent(typeId,row,col,0) || !Free(row,col) || (paid && !CanBuy(type,time))) return 0;
            var plant = Spawn(typeId,row,214 + 80 * col,1);
            plant.Col = col;
            cells[row,col] = plant.Id;
            if (paid)
            {
                type.Ready = time + type.Cooldown;
                ChangeSun(Sun - (int)type.Cost);
            }
            return plant.Id;
        }
        finally { placing = false; }
    }

    // 正数为新增实例，负数为移除实例，脚本仅挂接或释放相应的行为对象
    /// <summary>
    /// 将指针和按键操作转换为选卡、种植或铲除，负编号表示铲除
    /// </summary>
    /// <param name="key">输入动作编号</param>
    /// <param name="x">指针横坐标</param>
    /// <param name="y">指针纵坐标</param>
    /// <param name="time">本局已经过的游戏秒数</param>
    /// <returns>种植返回正编号，铲除返回负编号，未增删植物时返回零</returns>
    static int BoardInput(int key, double x, double y, double time)
    {
        BoardHint = BoardSound = null;
        if (placing) return 0;
        if (key == 2) selected = 0;
        else if (key == 7 && HasPages)
        {
            page = (page + 1) % ((deck.Length + 4) / 5);
            selected = 0;
        }
        else if (key == 4 || (key >= 10 && key < 10 + CardCount))
        {
            int target = key == 4 ? Shovel : byName[CardAt(key - 10)].Id;
            if (target == selected) selected = 0;
            else if (target == Shovel || CanBuy(types[target],time)) selected = target;
            if (BoardHint == null) BoardSound = "seedLift";
        }
        else if (key == 1 && selected != 0)
        {
            int row = (int)Math.Floor((y - 78) / 99), col = (int)Math.Floor((x - 174) / 80);
            if (row < 0 || row >= 5 || col < 0 || col >= 9) return 0;
            if (!OpenRow(row)) { BoardHint = "这行草坪还未开放"; return 0; }
            int old = cells[row,col];
            if (selected == Shovel)
            {
                if (old == 0) return 0;
                selected = 0;
                if (!DestroyEntity(old)) return 0;
                BoardSound = "shovelPlant";
                return -old;
            }
            if (old != 0) { BoardHint = "这里已经种过了"; return 0; }
            int id = PlacePlant(selected,row,col,time,true);
            if (id != 0) { selected = 0; BoardSound = "plant"; }
            return id;
        }
        return 0;
    }

    /// <summary>
    /// 把棋盘变更打包成实例编号、类型、行列和横坐标，供脚本同步
    /// </summary>
    /// <param name="id">带种植或铲除标记的实例编号</param>
    /// <returns>写入结果缓冲区的元素数量</returns>
    static int BoardResult(int id)
    {
        result[0] = id;
        if (id > 0)
        {
            var plant = units[id];
            result[1] = plant.Type.Id;
            result[2] = plant.Row;
            result[3] = plant.Col;
            result[4] = plant.X;
        }
        return 5;
    }
}
