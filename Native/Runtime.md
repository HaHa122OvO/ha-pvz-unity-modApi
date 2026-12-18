# 双端运行时和依赖

**简体中文** · [English](Runtime.en.md)

工程内已包含 Windows x64 和 Android ARM64 使用的库。普通模组开发不需要重新编译桥接库。

## Windows x64

沿用工程里的 CPython 3.13。游戏内导入 `sqlite3` 会使用宿主绑定，无需加载 `_sqlite3.pyd`。执行 `Native/build.cmd` 会编译 `GardenNative.dll`。替换文件前需关闭已加载旧版原生库的编辑器。

## Android ARM64

Unity 目标选 ARM64、IL2CPP，最低 Android API 24。本次没有切换编辑器的活动平台。C# 在 Android 环境从 APK 的 assets 目录提取 Scripts、Packs 和 Runtime/android-arm64 到私有代码缓存。扩展模块与 stdlib.zip 位于同一目录。应用的长期存档位于独立的 persistentDataPath。本实现按单 APK 加载资源，拆分安装包和外置资源包需另行验证。

- [CPython 3.14.4 Android ARM64](https://www.python.org/ftp/python/3.14.4/python-3.14.4-aarch64-linux-android.tar.gz) 的 SHA-256 为 `410fff96f47d818136f91f79c8f83202e1364aeaab2022d00fa70e53007ebde1`。保留 prefix/lib 中的 libpython3.14.so 和带 _python 后缀的依赖。将 prefix/lib/python3.14 下的标准库 .py 保留相对路径打成无压缩 stdlib.zip，lib-dynload 下的运行时 .so 单独打成 modules.zip，保留原文件名。跳过测试、开发演示、桌面 UI 和 ensurepip。
- 用 Unity 自带 NDK，运行 `./Native/build-android.ps1 -Ndk <NDK目录> -PythonInclude <解压目录>/prefix/include/python3.14`。编译目标为 aarch64-linux-android24。
- 从根目录运行 `python Tests/NativeEvents/CheckAndroid.py` 静态核对 ARM64 依赖及对齐。此检查不能验证 Android 动态装载、实际存储权限或 IL2CPP 回调。

## SQLite

[sqlite-net 1.6.292](https://www.nuget.org/packages/sqlite-net/1.6.292) 的 NuGet 包 SHA-256 为 `c6245ff082be289b7c6c2e96278dde19c799c4117cfb12f70287e1c8bf23776e`。只编译包内的 content/SQLite.cs，使用 Unity 提供的 netstandard 2.1 引用程序集，输出 Assets/Plugins/SQLiteNet.dll。编译参数如下。

```text
csc -target:library -optimize -deterministic -nostdlib -r:<Unity>/Editor/Data/NetStandard/ref/2.1.0/netstandard.dll -out:Assets/Plugins/SQLiteNet.dll SQLite.cs
```

[SQLitePCLRaw.lib.e_sqlite3 3.53.3](https://www.nuget.org/packages/SQLitePCLRaw.lib.e_sqlite3/3.53.3) 的 NuGet 包 SHA-256 为 `72cb724779218e024833a21e2903c795a9e90c0bfa01520f27990c36413f32d4`。将 win-x64 与 android-arm64 对应的原生库按 sqlite-net 的导入名称分别保存为 sqlite3.dll 与 libsqlite3.so。Windows 和 Android 的模组统一通过 `mod.common.sqlite → _unity.Call → GardenSqlite → SQLiteNet.dll` 访问上述原生库。解释器包中保留的 Python SQLite 扩展不参与这条调用链。

## 通信和测试

`GardenTransport.cs` 使用 127.0.0.1 临时端口，完成双端握手后关闭监听。仅用于单机双端。原生 Python 解释器和模组仍在同一进程，导入检查不提供恶意代码隔离。不要加载不可信脚本。

在 Windows 使用 PowerShell 7 从项目根目录运行 `./Tests/NativeEvents/Verify.ps1`。测试使用单独的临时 SQLite 文件和内置解释器，不会操作实际游戏存档。
