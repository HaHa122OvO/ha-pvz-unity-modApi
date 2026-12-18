# -*- coding: utf-8 -*-
"""游戏内 sqlite3 接口，连接、语句和事务由 C# 的 sqlite-net 管理"""
import pvz.storage
from binascii import a2b_base64, b2a_base64
from pathlib import Path
from mod import runtime


def _Namespace():
    """
    查找当前模组的命名空间
    :return: 当前回调所属的模组名
    :rtype: str
    """
    engine = runtime.engine()
    for pack in engine.mods:
        if engine.active_pack == Path(pack["folder"]):
            return pack["namespace"]
    raise RuntimeError("请在模组回调中使用数据库")


def Open():
    """
    在本端打开当前模组的本地数据库
    :return: 由 C# 管理的独立连接
    :rtype: SQLiteConnection
    """
    return SQLiteConnection()


class Cursor:
    """保存本次语句返回的列名和结果行"""

    def __init__(self, data):
        """
        还原 C# 返回的二进制列，按查询顺序读取
        :param data: 宿主返回的结果
        :type data: dict
        :return: 无返回值
        :rtype: None
        """
        self.columns = data["columns"]
        self.rowcount = data["changes"]
        self._rows = (tuple(a2b_base64(v["blob"]) if isinstance(v, dict) else v for v in row)
                      for row in data["rows"])

    def fetchone(self):
        """
        读取下一行
        :return: 一行数据，读完后返回 None
        :rtype: tuple|None
        """
        return next(self._rows, None)

    def fetchall(self):
        """
        读取剩余结果
        :return: 剩余行的列表
        :rtype: list[tuple]
        """
        return list(self._rows)


class SQLiteConnection:
    """当前模组在本端的连接，使用 with 管理事务，使用 Close 释放连接"""

    def __init__(self):
        """
        在当前端打开本模组的数据库
        :return: 无返回值
        :rtype: None
        """
        self._id = pvz.storage.SQLite(_Namespace(), "Open")

    def _Call(self, operation, *args):
        """
        向宿主提交连接操作
        :param operation: 宿主操作名
        :type operation: str
        :param args: 操作参数
        :type args: object
        :return: 宿主处理结果
        :rtype: dict|None
        """
        return pvz.storage.SQLite(_Namespace(), operation, self._id, *args)

    def execute(self, sql, parameters=()):
        """
        执行单条参数化语句，结果可按行读取
        :param sql: SQL 语句，位置参数使用问号
        :type sql: str
        :param parameters: 按占位符排列的值
        :type parameters: tuple|list
        :return: 查询结果
        :rtype: Cursor
        """
        values = []
        for value in parameters:
            if isinstance(value, (bytes, bytearray)):
                value = {"blob": b2a_base64(value, newline=False).decode("ascii")}
            elif value is not None and not isinstance(value, (str, int, float)):
                raise TypeError("不支持的 SQL 参数类型")
            values.append(value)
        return Cursor(self._Call("Execute", sql, values))

    def Execute(self, sql, *args):
        """
        执行单条写入语句
        :param sql: SQL 语句，位置参数使用问号
        :type sql: str
        :param args: 按顺序传入的绑定值
        :type args: int|float|str|bytes|bool|None
        :return: 变更行数
        :rtype: int
        """
        return self.execute(sql, args).rowcount

    def ExecuteScalar(self, sql, *args):
        """
        获取首行首列
        :param sql: SQL 语句，位置参数使用问号
        :type sql: str
        :param args: 按顺序传入的绑定值
        :type args: int|float|str|bytes|bool|None
        :return: 首个值，无结果时返回 None
        :rtype: object|None
        """
        row = self.execute(sql, args).fetchone()
        return row[0] if row else None

    def Query(self, sql, *args):
        """
        按列名查询多行数据
        :param sql: SQL 语句，位置参数使用问号
        :type sql: str
        :param args: 按顺序传入的绑定值
        :type args: int|float|str|bytes|bool|None
        :return: 以列名为键的行列表
        :rtype: list[dict]
        """
        cursor = self.execute(sql, args)
        return [dict(zip(cursor.columns, row)) for row in cursor.fetchall()]

    def BeginTransaction(self):
        """
        开始事务
        :return: 无返回值
        :rtype: None
        """
        self._Call("BeginTransaction")

    def Commit(self):
        """
        提交事务
        :return: 无返回值
        :rtype: None
        """
        self._Call("Commit")

    def Rollback(self):
        """
        回滚事务
        :return: 无返回值
        :rtype: None
        """
        self._Call("Rollback")

    def Close(self):
        """
        释放连接并回滚未提交的事务
        :return: 无返回值
        :rtype: None
        """
        if self._id is not None:
            self._Call("Close")
            self._id = None

    close = Close
    commit = Commit
    rollback = Rollback

    def __enter__(self):
        """
        进入事务
        :return: 当前连接
        :rtype: SQLiteConnection
        """
        self.BeginTransaction()
        return self

    def __exit__(self, exc_type, exc, tb):
        """
        正常退出时提交，异常时回滚
        :param exc_type: 异常类型
        :type exc_type: type|None
        :param exc: 异常实例
        :type exc: BaseException|None
        :param tb: 异常回溯
        :type tb: traceback|None
        :return: 无返回值
        :rtype: None
        """
        if exc_type is None:
            self.Commit()
        else:
            self.Rollback()


connect = Open
