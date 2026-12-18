# Native runtime and dependencies

Rebuild both libraries together after a change to the native signatures. Restart an editor that has already loaded the old DLLs. The interpreter starts through `garden_start_typed`. Local calls and events exchange typed objects under the interpreter lock.

[简体中文](Runtime.md) · **English** · [Modding guide](../Docs/PvZ-ModAPI.en.md)

The project includes Windows x64 and Android ARM64 libraries. Mod authors can use the supplied bridge.

## Windows x64

The game embeds [CPython 3.13](../Assets/StreamingAssets/Runtime/win-x64/LICENSE.txt). Keep the matching `DLLs/unicodedata.pyd` beside `stdlib.zip` so tracebacks can measure the width of Chinese characters. The host handles `import sqlite3`, so normal mod calls do not load `_sqlite3.pyd`. To rebuild the bridge, set `PYTHON_SDK` to the Python SDK directory and run `Native/build.cmd` from a Visual Studio x64 developer shell. The script defaults to `C:\Python313`. Close editors holding the old DLL before replacing it.

Use `Native/build.cmd api` to rebuild only `GardenApi.dll` from `Native/Pvz.c`. The Android script also builds `libGardenApi.so` and accepts `-ApiOnly`.

## Android ARM64

Target ARM64, IL2CPP and Android API 24 or newer. C# extracts Scripts, Packs and Runtime/android-arm64 from the APK into private code cache. Extension modules sit beside stdlib.zip. Saves use the persistent data directory. Split APKs and external asset packs remain unverified.

1. Use [CPython 3.14.4 ARM64](https://www.python.org/ftp/python/3.14.4/python-3.14.4-aarch64-linux-android.tar.gz), SHA-256 `410fff96f47d818136f91f79c8f83202e1364aeaab2022d00fa70e53007ebde1`. See its [license](../Assets/StreamingAssets/Runtime/android-arm64/LICENSE.txt).
2. Keep `libpython3.14.so` and the `_python` dependencies under prefix/lib. Store the standard library .py files with relative paths in an uncompressed stdlib.zip. Omit tests, demos, desktop UI and ensurepip. Package the original lib-dynload .so filenames separately in modules.zip.
3. With Unity's NDK run `./Native/build-android.ps1 -Ndk <NDK> -PythonInclude <root>/prefix/include/python3.14` for aarch64-linux-android24.

## SQLite

Use [sqlite-net 1.6.292](https://www.nuget.org/packages/sqlite-net/1.6.292), SHA-256 `c6245ff082be289b7c6c2e96278dde19c799c4117cfb12f70287e1c8bf23776e`. Compile only content/SQLite.cs against Unity's .NET Standard 2.1 reference assembly.

```text
csc -target:library -optimize -deterministic -nostdlib -r:<Unity>/Editor/Data/NetStandard/ref/2.1.0/netstandard.dll -out:Assets/Plugins/SQLiteNet.dll SQLite.cs
```

Use [SQLitePCLRaw.lib.e_sqlite3 3.53.3](https://www.nuget.org/packages/SQLitePCLRaw.lib.e_sqlite3/3.53.3), SHA-256 `72cb724779218e024833a21e2903c795a9e90c0bfa01520f27990c36413f32d4`. For win-x64 and android-arm64 name the native libraries sqlite3.dll and libsqlite3.so respectively. Both platforms invoke the same binding through `mod.common.sqlite → pvz.storage.SQLite → GardenSqlite → SQLiteNet.dll`.

## Networking and checks

The host starts the combat server in a separate process. Its private loopback listener closes after the handshake. GardenLan maintains a separate IPv4 port for [LAN co-op planting](../Docs/PvZ-ModAPI.en.md#lan-co-op-planting). Guests run only the client. Only load trusted mods.

Build the test host with `dotnet build Server/GardenServer.csproj -c Release`. Run `./Tests/NativeEvents/Verify.ps1 -Tcp` to test both interpreters and `./Tests/NativeEvents/Verify.ps1 -Lan` to test discovery, direct joins, session checks, guest events, shared planting and command isolation.

From the project root run `./Tests/NativeEvents/Verify.ps1` with PowerShell 7 on Windows. The test uses an embedded interpreter and temporary SQLite databases. Optionally pass `-RadishPack <path-to-ha_fist>` for the separate animation regression.

Run `python Tests/NativeEvents/CheckAndroid.py` for static ARM64 library, alignment, runtime and manifest checks. This cannot verify Android dynamic loading, storage permissions or IL2CPP callbacks on a device.
