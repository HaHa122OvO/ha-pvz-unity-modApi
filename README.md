# 植物大战僵尸 · Unity ModAPI

**简体中文** · [English](README.en.md)

一个用 Unity、C# 和嵌入式 Python 开发的非官方同人项目。可以直接体验白天篇 10 个关卡，也可以从一份植物 JSON 开始，逐步添加攻击行为、动画和界面。

## 在编辑器运行

1. 克隆仓库，在 Unity Hub 添加包含 `Assets`、`Packages` 和 `ProjectSettings` 的根目录。项目记录的编辑器版本为 **2022.3.62f1c1**。
2. 使用 Windows x64 打开项目。首次导入需要 Git 和网络连接，以便 Unity Package Manager 解析依赖。等待脚本编译完成。
3. 打开 [GardenMenu.unity](Assets/Scenes/GardenMenu.unity)，点击播放，进入冒险并选卡。直接打开 [MorningGarden.unity](Assets/Scenes/MorningGarden.unity) 可以调试战斗。

仓库带有运行时，写模组无需单独安装 Python。安卓 ARM64 只完成静态检查，独立服务所需的 `libGardenServer.so` 尚未提供。当前为开发版。

Windows 编辑器开发需要 .NET 8 SDK 或带有 .NET 8 目标包和运行时的更新 SDK。进入战斗时编辑器增量编译 [GardenServer](Server/GardenServer.csproj)。[状态效果配置示例](Docs/PvZ-ModAPI.md#状态效果配置) · [双进程测试](Native/Runtime.md#通信和测试)

## 第一个模组

将 [SunBonus](ExampleMods/SunBonus) 整个文件夹放到 `Mods` 目录下，重新进入播放模式。Unity Console 中的 `Local Python mods` 会显示实际路径。看到 `Loaded garden pack sun_bonus` 后，每命中 5 次会额外掉落 25 点阳光。可以在 [bonus.json](ExampleMods/SunBonus/behavior_pack/modconfigs/bonus.json) 修改这两个数值。

也可在主菜单导入 ZIP，确保 `manifest.json` 位于包根目录或唯一的顶层目录。**只加载可信的模组**。Python 脚本在游戏进程中运行，具有当前用户的文件访问权限。

## 开发文档

| 简体中文 | English |
| --- | --- |
| [模组开发指南](Docs/PvZ-ModAPI.md) | [Modding guide](Docs/PvZ-ModAPI.en.md) |
| [接口索引](Docs/PvZ-Interfaces.md) | [API reference](Docs/PvZ-Interfaces.en.md) |
| [事件索引](Docs/PvZ-Events.md) | [Events](Docs/PvZ-Events.en.md) |
| [运行时与测试](Native/Runtime.md) | [Runtime and tests](Native/Runtime.en.md) |

## 源码导航

| 目录 | 职责 |
| --- | --- |
| [Assets/Garden](Assets/Garden) | C# 宿主、战斗、动画、结算、UI 和存档 |
| [Scripts](Assets/StreamingAssets/Scripts) | Python 模组加载、系统与组件 |
| [Packs/core](Assets/StreamingAssets/Packs/core) | 内置关卡、实体、行为和语言文件 |
| [Native](Native) | CPython C 桥与平台编译脚本 |
| [Tests/NativeEvents](Tests/NativeEvents) | Windows 回归和安卓静态检查 |

服务端以每秒 30 个逻辑步推进对局。客户端在 Unity 主线程绘制，独立战斗进程和 Unity 通过本机 TCP 交换输入、事件和战斗快照。

从主菜单「加入对局」输入对局左下角的端口和关卡 ID，IP 留空可在局域网查找。访客可以共同种植，阳光和冷却共享。仅在可信网络使用，详见[局域网协作种植](Docs/PvZ-ModAPI.md#局域网协作种植)。

## 许可与资源

选卡、图鉴、温室、对局进度条以及部分角色贴图和音效来自提供的 `PvZ-TV-1.1.5.zip`，原目录为 `app/src/main/assets/files/{images,reanim,sounds}`。中文版主菜单沿用项目原有布局。

本项目原创代码采用 [MIT](LICENSE) 许可。保留 [PvZ-Unity](Assets/StreamingAssets/PvZ-Unity-LICENSE.txt)、[sqlite-net](Assets/Plugins/SQLite-LICENSE.txt) 和 [CPython](Native/Runtime.md) 的许可说明。名称、商标、美术、字体、音频及其他第三方内容归各自权利人所有，项目 MIT 许可不授予这些内容的使用权。该项目与官方无隶属关系。
