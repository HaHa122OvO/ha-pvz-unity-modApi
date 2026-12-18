# Plants vs. Zombies · Unity ModAPI

[简体中文](README.md) · **English**

An unofficial fan project built with Unity, C# and embedded Python. Play ten daytime levels or start with a JSON plant definition and add custom attacks, animations and UI.

## Run in the editor

1. Clone the repository and add its root directory to Unity Hub. It contains `Assets`, `Packages` and `ProjectSettings`. The recorded editor version is **2022.3.62f1c1**.
2. Open the project on Windows x64. Unity Package Manager needs Git and network access on first import. Wait for script compilation to finish.
3. Open [GardenMenu.unity](Assets/Scenes/GardenMenu.unity), press Play and choose Adventure to select cards. Open [MorningGarden.unity](Assets/Scenes/MorningGarden.unity) directly to debug a battle.

The repository includes Python runtimes. You can develop mods without installing Python separately. This is a development version. Android ARM64 has only been checked statically and still requires `libGardenServer.so`.

Windows editor development requires the .NET 8 SDK or a newer SDK with the .NET 8 targeting pack and runtime. Entering battle builds [GardenServer](Server/GardenServer.csproj) incrementally. Run `dotnet build Server/GardenServer.csproj -c Release` then `pwsh -File Tests/NativeEvents/Verify.ps1 -Tcp` to check both processes. See [effect configuration](Docs/PvZ-ModAPI.en.md#effect-configuration).

## Try a mod

Copy the entire [SunBonus](ExampleMods/SunBonus) directory into `Mods` and restart Play mode. Find the actual directory by searching the Unity Console for `Local Python mods`. Once the log shows `Loaded garden pack sun_bonus`, every fifth hit drops 25 extra sun. Change both settings in [bonus.json](ExampleMods/SunBonus/behavior_pack/modconfigs/bonus.json).

You can also import ZIP files from the main menu. Put `manifest.json` at the archive root or in its only top-level directory. **Load trusted mods only.** Python scripts run in the game process with the current user's file permissions.

## Documentation

| 简体中文 | English |
| --- | --- |
| [模组开发指南](Docs/PvZ-ModAPI.md) | [Modding guide](Docs/PvZ-ModAPI.en.md) |
| [接口索引](Docs/PvZ-Interfaces.md) | [API reference](Docs/PvZ-Interfaces.en.md) |
| [事件索引](Docs/PvZ-Events.md) | [Events](Docs/PvZ-Events.en.md) |
| [运行时与测试](Native/Runtime.md) | [Runtime and tests](Native/Runtime.en.md) |

## Source tree

| Directory | Purpose |
| --- | --- |
| [Assets/Garden](Assets/Garden) | C# host, combat, animation, results, UI and storage |
| [Scripts](Assets/StreamingAssets/Scripts) | Python loader, systems and component API |
| [Packs/core](Assets/StreamingAssets/Packs/core) | Built-in levels, entities, behaviors and localization |
| [Native](Native) | CPython C bridge and platform build scripts |
| [Tests/NativeEvents](Tests/NativeEvents) | Windows regression suite and static Android checks |

The server advances combat at 30 ticks per game second. The client renders on Unity's main thread. The two processes exchange input, events and combat snapshots over loopback TCP.

Select **加入对局** (Join battle) and enter the port and level ID shown at the bottom left of the host’s battle. Leave IP blank for LAN discovery. Guests share sun and cooldowns. Use a trusted network. See [LAN co-op planting](Docs/PvZ-ModAPI.en.md#lan-co-op-planting).

## License and assets

The seed chooser, almanac, greenhouse, wave meter, selected character sprites and sound effects use assets from `app/src/main/assets/files/{images,reanim,sounds}` in the supplied `PvZ-TV-1.1.5.zip`. The Chinese main menu retains the existing layout.

Original code is available under the [MIT license](LICENSE). See the notices for [PvZ-Unity](Assets/StreamingAssets/PvZ-Unity-LICENSE.txt), [sqlite-net](Assets/Plugins/SQLite-LICENSE.txt) and [CPython](Native/Runtime.en.md). Game names, trademarks, artwork, fonts, audio and other third-party material belong to their respective owners. The project's MIT license grants no rights to that material. This project is independent of the official game and its publishers.
