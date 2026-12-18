import importlib
import os
import sys
import re
from pathlib import Path


def Check(system, side):
    other = "server" if side == "client" else "client"
    for module in ("mod." + other + ".extra" + other.title() + "Api", "pack_probe.scripts." + other):
        try:
            importlib.import_module(module)
        except ModuleNotFoundError:
            continue
        raise AssertionError(module)
    assert not (Path(__file__).parent / "scripts" / (other + ".py")).exists()
    for missing in ("mod." + other, f"mod.{other}.component", f"mod.{other}.system", f"mod.{side}.effectComp{side.title()}",
                    "mod.common.components", "mod.common.actor", "mod.common.unity"):
        try:
            importlib.import_module(missing)
        except ModuleNotFoundError as error:
            assert error.name == missing or error.name == f"mod.{other}", error
        else:
            raise AssertionError(missing)
    CheckPaths(system, side)
    system.path = system.folder / (side + ".txt")
    system.path.write_text(str(os.getpid()) + "\n", encoding="utf8")


def Record(system, name):
    with system.path.open("a", encoding="utf8") as stream:
        print(name, file=stream)


def CheckPaths(system, side):
    """实际导入双语文档标明的类，逐个核对方法及工厂返回实例"""
    other = "server" if side == "client" else "client"
    api = importlib.import_module(f"mod.{side}.extra{side.title()}Api")
    level = importlib.import_module("pvz." + side + "level")
    assert isinstance(level.GetPvZVersion, type(len))
    assert level.GetPvZVersion() == api.GetPvZVersion()
    assert level.GetEngineActor() == api.GetEngineActor()
    assert level.GetModConfigJson("missing") == {}
    assert not hasattr(importlib.import_module("_unity"), "Call")
    for suffix in ("level", "net", "entity" if other == "server" else "ui"):
        name = "pvz." + other + suffix
        try:
            importlib.import_module(name)
        except ModuleNotFoundError as error:
            assert error.name == name
        else:
            raise AssertionError(name)
    for name, module in tuple(sys.modules.items()):
        if name.startswith("pvz."):
            for key, method in vars(module).items():
                if not key.startswith("_"):
                    assert isinstance(method, type(len)), key
                    assert re.search("[一-龥]", method.__doc__) and "。" not in method.__doc__, key
    factory = api.GetEngineCompFactory()
    # 在隔离后的脚本目录中逐一导入本端和公共模块，覆盖未出现在接口索引中的内部文件
    package = Path(importlib.import_module("mod").__file__).parent
    assert not (package / other).exists()
    for file in sorted(package.rglob("*.py")):
        relative = file.relative_to(package.parent).with_suffix("")
        if relative.name == "__init__":
            relative = relative.parent
        importlib.import_module(".".join(relative.parts))
    listing = None
    for suffix in (".md", ".en.md"):
        text = (system.folder / ("PvZ-Interfaces" + suffix)).read_text(encoding="utf8")
        entries = set()
        for section in text.split("\n## ")[1:]:
            method = section.split()[0]
            for owner in re.findall(r"^method in `([^`]+)`", section, re.M):
                if owner.startswith(f"mod.{other}."):
                    continue
                entries.add((method, owner))
        if listing is not None:
            assert entries == listing, entries ^ listing
        listing = entries

    checked = set()
    for method, owner in sorted(listing):
        if owner in ("sqlite3", api.__name__):
            cls = importlib.import_module(owner)
        else:
            module, name = owner.rsplit(".", 1)
            cls = getattr(importlib.import_module(module), name)
            if module != "sqlite3":
                assert cls.__module__ == module, (cls, module)
        assert callable(getattr(cls, method, None)), (owner, method)
        if cls is not type(factory) or method == "CreateComponent":
            continue
        create = getattr(factory, method)
        arg = api.GetLevelId() if "levelId" in create.__code__.co_varnames else "1"
        obj = create(arg)
        assert obj is not None, method
        assert type(obj).__module__.startswith(f"mod.{side}.component."), type(obj)
        advertised = re.search(r":rtype: (\w+)", create.__doc__).group(1)
        assert type(obj).__name__ == advertised, (method, type(obj), advertised)
        assert any(path == type(obj).__module__ + "." + advertised for _, path in listing), method
        checked.add(method)
    assert checked == {n for n in dir(factory) if n.startswith("Create") and n != "CreateComponent"}
    assert type(factory).__name__ == "EngineCompFactory" + side.title()
    assert isinstance(system, getattr(api, "Get" + side.title() + "SystemCls")())
    if side == "server":
        from mod.server.gamePlay.AI.customGoal import CustomGoal
        assert api.GetCustomGoalCls() is CustomGoal
    else:
        from mod.client.ui.CustomUIScreenProxy import CustomUIScreenProxy
        from mod.client.ui.NativeScreenManager import NativeScreenManager
        assert api.GetUIScreenProxyCls() is CustomUIScreenProxy
        assert api.GetNativeScreenManagerCls() is NativeScreenManager
    print("PASS paths", side, len(listing), "methods", len(checked), "components")
