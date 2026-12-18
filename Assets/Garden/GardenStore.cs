using System;
using System.IO;
using SQLite;
using UnityEngine;

// 共享连接只在短事务内持锁，事务内不回调模组或绘制界面
internal static class GardenStore
{
    const string Wins = "Garden.Day.Wins", Plants = "Garden.Plants.Unlocked";
    static readonly object gate = new object();
    static SQLiteConnection db;

    /// <summary>
    /// 当前存档下各模组数据库的根目录
    /// </summary>
    internal static string ModRoot { get; private set; }

    /// <summary>
    /// 打开本机存档，首次启动时把原有进度和关卡数据复制到同一个事务
    /// </summary>
    /// <param name="root">游戏持久化数据根目录</param>
    internal static void Open(string root)
    {
        lock (gate)
        {
            Close();
            Directory.CreateDirectory(root);
            ModRoot = Directory.CreateDirectory(Path.Combine(root, "ModData")).FullName;
            db = new SQLiteConnection(Path.Combine(root, "Garden.db3"));
            try
            {
                db.BusyTimeout = TimeSpan.FromSeconds(2);
                db.Execute("CREATE TABLE IF NOT EXISTS garden_data (name TEXT PRIMARY KEY, value TEXT NOT NULL)");
#if !GARDEN_SERVER
                if (Find("schema") == null)
                {
                    db.RunInTransaction(() => {
                        Write(Wins, PlayerPrefs.GetInt(Wins, 0).ToString());
                        Write(Plants, PlayerPrefs.GetString(Plants,"[]"));
                        Write("Garden.ExtraData",PlayerPrefs.GetString("Garden.ExtraData","{}"));
                        Write("schema","1");
                    });
                }
#endif
            }
            catch { Close(); throw; }
        }
    }

    /// <summary>
    /// 使用绑定参数读取单个存档键，调用方持有连接锁
    /// </summary>
    /// <param name="key">存档键名</param>
    /// <returns>存档中的文本值，键不存在时返回空引用</returns>
    static string Find(string key) => db.ExecuteScalar<string>("SELECT value FROM garden_data WHERE name=?", key);

    /// <summary>
    /// 按键读取数据，首次读取旧版客户端配置时按原名迁移
    /// </summary>
    /// <param name="key">存档键名</param>
    /// <param name="fallback">键不存在时使用的默认值</param>
    /// <returns>读取或迁移后的存档值，未找到时返回默认值</returns>
    internal static string Read(string key, string fallback)
    {
        lock (gate)
        {
            string value = Find(key);
#if !GARDEN_SERVER
            if (value == null && key.StartsWith("Garden.Config.",StringComparison.Ordinal))
            {
                value = PlayerPrefs.GetString(key, fallback);
                Write(key, value);
            }
#endif
            return value ?? fallback;
        }
    }

    /// <summary>
    /// 绑定键和值，避免把模组数据拼接进 SQL
    /// </summary>
    /// <param name="key">存档键名</param>
    /// <param name="value">要保存的文本值</param>
    internal static void Write(string key, string value)
    {
        lock (gate) db.Execute("INSERT OR REPLACE INTO garden_data(name,value) VALUES(?,?)", key, value);
    }

    /// <summary>
    /// 将通关记录与植物奖励一起提交，异常时一起回滚
    /// </summary>
    /// <param name="day">已通过的最高关卡序号</param>
    /// <param name="cards">持久化保存的植物标识符数组</param>
    internal static void SaveProgress(int day, string cards)
    {
        lock (gate) db.RunInTransaction(() => {
            Write(Wins,day.ToString());
            Write(Plants,cards);
        });
    }

    /// <summary>
    /// 在服务端退出后释放数据库文件句柄
    /// </summary>
    internal static void Close()
    {
        lock (gate) { GardenSqlite.CloseAll(); db?.Dispose(); db = null; }
    }
}
