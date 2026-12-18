using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;
using SQLite;

// 连接由宿主管理，脚本只持有本端的编号
internal static class GardenSqlite
{
    sealed class Session
    {
        internal string Pack;
        internal bool Server;
        internal SQLiteConnection Db;
    }

    static readonly Dictionary<int,Session> sessions = new Dictionary<int,Session>();
    static int serial;
    static readonly IntPtr transient = new IntPtr(-1);

    /// <summary>
    /// 让所有平台直接读取 UTF-16 原文，避免 Windows 的默认代码页损坏中文表名和字面量
    /// </summary>
    /// <param name="db">数据库连接句柄</param>
    /// <param name="sql">指向 UTF-16 语句文本的地址</param>
    /// <param name="size">语句文本的字节数</param>
    /// <param name="statement">接收编译后的语句句柄</param>
    /// <param name="tail">接收未编译文本的起始地址</param>
    /// <returns>SQLite 编译语句的结果码</returns>
    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl)]
    static extern SQLite3.Result sqlite3_prepare16_v2(IntPtr db, IntPtr sql, int size, out IntPtr statement, out IntPtr tail);

    /// <summary>
    /// 在执行前检查剩余文本，避免传入多条语句时只执行第一条
    /// </summary>
    /// <param name="db">当前数据库连接</param>
    /// <param name="sql">待编译的单条 SQL 语句</param>
    /// <returns>由调用方负责释放的语句句柄</returns>
    static IntPtr Prepare(SQLiteConnection db, string sql)
    {
        IntPtr text = Marshal.StringToHGlobalUni(sql);
        try
        {
            var result = sqlite3_prepare16_v2(db.Handle,text,sql.Length * 2,out var stmt,out var tail);
            if (result != SQLite3.Result.OK) throw new ArgumentException(SQLite3.GetErrmsg(db.Handle));
            if (stmt == IntPtr.Zero) throw new ArgumentException("缺少 SQL 语句");
            if (!string.IsNullOrWhiteSpace(Marshal.PtrToStringUni(tail)))
            {
                SQLite3.Finalize(stmt);
                throw new ArgumentException("一次只能执行一条 SQL 语句");
            }
            return stmt;
        }
        finally { Marshal.FreeHGlobal(text); }
    }

    /// <summary>
    /// 读取已编译语句的参数个数，避免把字符串里的问号当作占位符
    /// </summary>
    /// <param name="statement">已编译的语句句柄</param>
    /// <returns>绑定参数所需的槽位数量</returns>
    [DllImport("sqlite3", CallingConvention = CallingConvention.Cdecl)]
    static extern int sqlite3_bind_parameter_count(IntPtr statement);

    /// <summary>
    /// 退出或重新加载模组时释放剩余连接，未提交的事务由 SQLite 回滚
    /// </summary>
    internal static void CloseAll()
    {
        foreach (var session in sessions.Values) session.Db.Dispose();
        sessions.Clear();
    }

    /// <summary>
    /// 按已加载的包名打开数据库，每次调用均校验连接的归属端
    /// </summary>
    /// <param name="args">按顺序传入的模组名、操作名和操作所需的连接与参数</param>
    /// <returns>连接编号或执行结果，无返回值的操作返回空引用</returns>
    internal static JToken Call(JArray args)
    {
        string pack = (string)args[0], op = (string)args[1];
        bool server = GardenModApi.Server;
        if (op == "Open")
        {
            var db = new SQLiteConnection(Path.Combine(GardenStore.ModRoot, pack + ".db3"));
            // 两端调用时均持有解释器锁，遇到占用立即返回，避免等待另一端提交
            db.BusyTimeout = TimeSpan.Zero;
            sessions.Add(++serial, new Session { Pack = pack, Server = server, Db = db });
            return serial;
        }
        int id = (int)args[2];
        if (!sessions.TryGetValue(id, out var session) || session.Server != server || session.Pack != pack)
            throw new InvalidOperationException("数据库已关闭或连接不属于当前模组和运行端");
        var connection = session.Db;
        switch (op)
        {
            case "Close": connection.Dispose(); sessions.Remove(id); break;
            case "BeginTransaction": connection.BeginTransaction(); break;
            case "Commit": connection.Commit(); break;
            case "Rollback": connection.Rollback(); break;
            case "Execute": return Run(connection, (string)args[3], (JArray)args[4]);
            default: throw new ArgumentException("未知数据库操作");
        }
        return null;
    }

    /// <summary>
    /// 用 sqlite-net 绑定单项参数，文本长度按 UTF-16 字节计
    /// </summary>
    /// <param name="stmt">已编译的语句句柄</param>
    /// <param name="index">从一开始的参数槽位</param>
    /// <param name="value">要绑定的值</param>
    /// <returns>SQLite 参数绑定结果码</returns>
    static int Bind(IntPtr stmt, int index, JToken value)
    {
        switch (value.Type)
        {
            case JTokenType.Null: return SQLite3.BindNull(stmt,index);
            case JTokenType.Boolean: return SQLite3.BindInt(stmt,index,(bool)value ? 1 : 0);
            case JTokenType.Integer: return SQLite3.BindInt64(stmt,index,(long)value);
            case JTokenType.Float: return SQLite3.BindDouble(stmt,index,(double)value);
            case JTokenType.String:
                string text = (string)value;
                return SQLite3.BindText(stmt,index,text,text.Length * 2,transient);
            case JTokenType.Object:
                byte[] bytes = Convert.FromBase64String((string)value["blob"]);
                return SQLite3.BindBlob(stmt,index,bytes.Length == 0 ? new byte[1] : bytes,bytes.Length,transient);
            default: throw new ArgumentException("不支持的 SQL 参数类型");
        }
    }

    /// <summary>
    /// 按列的实际存储类型读取值，保留空值、二进制和整数精度
    /// </summary>
    /// <param name="stmt">正在读取的语句句柄</param>
    /// <param name="i">从零开始的列序号</param>
    /// <returns>该列对应的 JSON 值，二进制数据使用 Base64 编码</returns>
    static JToken Column(IntPtr stmt, int i)
    {
        switch (SQLite3.ColumnType(stmt,i))
        {
            case SQLite3.ColType.Integer: return SQLite3.ColumnInt64(stmt,i);
            case SQLite3.ColType.Float: return SQLite3.ColumnDouble(stmt,i);
            case SQLite3.ColType.Text: return Marshal.PtrToStringUTF8(SQLite3.ColumnText(stmt,i), SQLite3.ColumnBytes(stmt,i));
            case SQLite3.ColType.Blob:
                return new JObject { ["blob"] = Convert.ToBase64String(SQLite3.ColumnByteArray(stmt,i)) };
            default: return JValue.CreateNull();
        }
    }

    /// <summary>
    /// 用 sqlite-net 的语句接口读取动态列，模组不需要预先声明 C# 表类型
    /// </summary>
    /// <param name="db">当前数据库连接</param>
    /// <param name="sql">待执行的单条 SQL 语句</param>
    /// <param name="values">按占位符顺序排列的参数值</param>
    /// <returns>列名、结果行和变更行数，查询语句的变更行数为负一</returns>
    static JObject Run(SQLiteConnection db, string sql, JArray values)
    {
        if (string.IsNullOrWhiteSpace(sql) || sql.IndexOf('\0') >= 0) throw new ArgumentException("无效的 SQL");
        IntPtr stmt = Prepare(db,sql);
        try
        {
            if (sqlite3_bind_parameter_count(stmt) != values.Count)
                throw new ArgumentException("SQL 参数数量不匹配");
            for (int i = 0; i < values.Count; i++)
                if (Bind(stmt,i+1,values[i]) != 0) throw new ArgumentException(SQLite3.GetErrmsg(db.Handle));
            var columns = new JArray();
            var rows = new JArray();
            SQLite3.Result result = SQLite3.Step(stmt);
            for (int i = 0; i < SQLite3.ColumnCount(stmt); i++) columns.Add(SQLite3.ColumnName16(stmt,i));
            while (result == SQLite3.Result.Row)
            {
                var row = new JArray();
                for (int i = 0; i < columns.Count; i++) row.Add(Column(stmt,i));
                rows.Add(row);
                result = SQLite3.Step(stmt);
            }
            if (result != SQLite3.Result.Done) throw new InvalidOperationException(SQLite3.GetErrmsg(db.Handle));
            return new JObject { ["columns"] = columns, ["rows"] = rows,
                ["changes"] = columns.Count == 0 ? SQLite3.Changes(db.Handle) : -1 };
        }
        finally { SQLite3.Finalize(stmt); }
    }
}
