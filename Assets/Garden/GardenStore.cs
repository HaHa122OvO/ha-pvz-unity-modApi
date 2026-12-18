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
    internal static string ModRoot { get; private set; }

    /// <summary>打开本机存档，首次启动时把原有进度和关卡数据复制到同一个事务</summary>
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
                if (Find("schema") == null)
                {
                    db.RunInTransaction(() => {
                        Write(Wins, PlayerPrefs.GetInt(Wins, 0).ToString());
                        Write(Plants, PlayerPrefs.GetString(Plants,"[]"));
                        Write("Garden.ExtraData",PlayerPrefs.GetString("Garden.ExtraData","{}"));
                        Write("schema","1");
                    });
                }
            }
            catch { Close(); throw; }
        }
    }

    /// <summary>使用绑定参数读取单个存档键，调用方持有连接锁</summary>
    static string Find(string key) => db.ExecuteScalar<string>("SELECT value FROM garden_data WHERE name=?", key);

    /// <summary>按键读取数据，首次读取旧版客户端配置时按原名迁移</summary>
    internal static string Read(string key, string fallback)
    {
        lock (gate)
        {
            string value = Find(key);
            if (value == null && key.StartsWith("Garden.Config.",StringComparison.Ordinal))
            {
                value = PlayerPrefs.GetString(key, fallback);
                Write(key, value);
            }
            return value ?? fallback;
        }
    }

    /// <summary>绑定键和值，避免把模组数据拼接进 SQL</summary>
    internal static void Write(string key, string value)
    {
        lock (gate) db.Execute("INSERT OR REPLACE INTO garden_data(name,value) VALUES(?,?)", key, value);
    }

    /// <summary>将通关记录与植物奖励一起提交，异常时一起回滚</summary>
    internal static void SaveProgress(int day, string cards)
    {
        lock (gate) db.RunInTransaction(() => {
            Write(Wins,day.ToString());
            Write(Plants,cards);
        });
    }

    /// <summary>在服务端退出后释放数据库文件句柄</summary>
    internal static void Close()
    {
        lock (gate) { GardenSqlite.CloseAll(); db?.Dispose(); db = null; }
    }
}
