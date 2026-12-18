# -*- coding: utf-8 -*-
"""启动已由 Unity 宿主加载的模组"""
import sys

# 先加入扩展模块目录，安卓上的 math 等模块由标准库的依赖导入
for _entry in tuple(sys.path):
    if _entry.endswith("stdlib.zip"):
        sys.path.insert(0, _entry[:-len("stdlib.zip")])
        break

import logging
import traceback
import _unity
from mod.common.entities import BIND_API

# 在导入任何依赖原生包的脚本之前注册本端函数表
_unity.entity(BIND_API)
import pvz.engine
from mod.common import log

log.Install()
from mod import runtime
from mod.common import sqlite

# 模组两端共用宿主提供的 sqlite-net 绑定
sys.modules["sqlite3"] = sqlite
from sdk import Engine


def Load(mods):
    """
    注册两端的脚本系统并创建第一局
    :param mods: C# 返回的模组清单
    :type mods: list[dict]
    :return: 每帧更新函数
    :rtype: Callable
    """
    engine = Engine()
    engine.mods = mods
    runtime._current = engine
    try:
        for mod in mods:
            engine.loader.ImportEntries(engine, mod)
            print("Loaded garden pack", mod["namespace"])
        engine.initialize()
        logging.getLogger("Garden").info(f"Garden ready / CPython {sys.version.split()[0]} / {pvz.engine.GetEntityCount()} definitions")
        return engine.Frame
    except BaseException:
        engine.shutdown()
        runtime._current = None
        raise


def Start():
    """
    按握手确认的同一份模组清单启动，加载失败时终止本次连接
    :return: 每帧更新函数
    :rtype: Callable
    """
    return Load(pvz.engine.GetModList())
