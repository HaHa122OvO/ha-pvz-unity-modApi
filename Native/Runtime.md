# 双端运行时和依赖

原生函数签名变更时需要一起更新两个库。已加载旧 DLL 的编辑器需重启。解释器入口为 `garden_start_typed`，本地调用与事件在持有解释器锁时直接转换对象。

**简体中文** · [English](Runtime.en.md)

工程内已包含 Windows x64 和 Android ARM64 使用的库。普通模组开发不需要重新编译桥接库。

## Windows x64

沿用工程里的 CPython 3.13。更新 Windows 运行时请将同版本的 `DLLs/unicodedata.pyd` 放到 `stdlib.zip` 旁，异常堆栈需要它计算中文字符的显示宽度。游戏内导入 `sqlite3` 会使用宿主绑定，无需加载 `_sqlite3.pyd`。执行 `Native/build.cmd` 会编译 `GardenNative.dll` 和 `GardenApi.dll`。替换文件前需关闭已加载旧版原生库的编辑器。

单独编译 `Native/Pvz.c` 可用 `Native/build.cmd api`，输出 `GardenApi.dll`。Android 脚本同时编译 `libGardenApi.so`，可加 `-ApiOnly` 仅编译接口库。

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

[SQLitePCLRaw.lib.e_sqlite3 3.53.3](https://www.nuget.org/packages/SQLitePCLRaw.lib.e_sqlite3/3.53.3) 的 NuGet 包 SHA-256 为 `72cb724779218e024833a21e2903c795a9e90c0bfa01520f27990c36413f32d4`。将 win-x64 与 android-arm64 对应的原生库按 sqlite-net 的导入名称分别保存为 sqlite3.dll 与 libsqlite3.so。Windows 和 Android 的模组统一通过 `mod.common.sqlite → pvz.storage.SQLite → GardenSqlite → SQLiteNet.dll` 访问上述原生库。解释器包中保留的 Python SQLite 扩展不参与这条调用链。

## 通信和测试

Unity 只启动客户端解释器，服务端由独立进程承载。`GardenPeer.cs` 使用 127.0.0.1 临时端口，先验证一次性令牌，再传递启动参数、核对模组和实体编号，随后关闭监听。输入、事件与对局快照仅通过 TCP 交换。静态资源和存档仍可在磁盘上读取。两个进程都有当前用户的权限，请只加载可信模组。

房主通过 `GardenLan.cs` 额外监听联机端口。访客使用独立客户端连接，不启动本机战斗进程。详见[局域网协作种植](../Docs/PvZ-ModAPI.md#局域网协作种植)。

Windows x64 编辑器使用 .NET 8 和项目中已有的原生运行时。正式分发前需要把独立宿主及其依赖放入 `StreamingAssets/Server/`，入口是 `GardenServer.exe`。启动失败时终止当前会话，禁止回退到共享解释器。

从项目根目录用 PowerShell 7 执行以下测试，存档使用独立的临时 SQLite 文件。

```powershell
dotnet build Server/GardenServer.csproj -c Release
./Tests/NativeEvents/Verify.ps1 -Tcp
./Tests/NativeEvents/Verify.ps1 -Lan
./Tests/NativeEvents/Verify.ps1
python -B Tests/NativeEvents/CheckAndroid.py
```

`-Tcp` 验证真实双进程和两份 CPython、跨端模块缺失、玩家加入离开、碰撞、状态与客户端镜像。`-Lan` 验证同机发现、指定地址连接、关卡匹配、访客事件、共享种植扣费和指令隔离。无参数的逐步回归使用测试专用的单解释器夹具，覆盖菜单、旧事件和白天关卡。

安卓使用应用私有服务 `:garden_server`。Java 通过 JNI 进入 `Server/Host.cs`。当前仅静态检查 Java、C# 分支、清单及已有 ARM64 依赖。尚缺用兼容 Android Bionic 的 NativeAOT 工具链生成的 `libGardenServer.so`，需放入 `Assets/Plugins/Android/libs/arm64-v8a/`，并验证回调、裁剪和 16 KiB 对齐后再测试。Windows 版宿主不能用于安卓。
