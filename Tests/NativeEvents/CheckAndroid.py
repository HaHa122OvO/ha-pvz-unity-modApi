# -*- coding: utf-8 -*-
"""从项目根目录运行，静态核对 ARM64 运行时的依赖、ELF 对齐及关键资源"""
import struct
from pathlib import Path
from zipfile import ZipFile


def Dependencies(name, data):
    """
    读取 ELF64 程序头，解析动态依赖并检查加载段
    :param name: 库文件名
    :type name: str
    :param data: 共享库字节
    :type data: bytes
    :return: 动态依赖的库名
    :rtype: set[str]
    """
    assert data.startswith(b"\x7fELF\x02\x01") and struct.unpack_from("<H", data, 18)[0] == 183, name
    offset = struct.unpack_from("<Q", data, 32)[0]
    size, count = struct.unpack_from("<HH", data, 54)
    segments = [struct.unpack_from("<IIQQQQQQ", data, offset + i * size) for i in range(count)]
    load = [item for item in segments if item[0] == 1]
    assert all(item[-1] >= 16384 and (item[2] - item[3]) % 16384 == 0 for item in load), name
    offset = next(item[2] for item in segments if item[0] == 2)
    required = []
    while True:
        tag, value = struct.unpack_from("<QQ", data, offset)
        if tag == 0:
            break
        if tag == 5:
            table = next(item[2] + value - item[3] for item in load if item[3] <= value < item[3] + item[5])
        if tag == 1:
            required.append(value)
        offset += 16
    return {data[table+i:data.index(b"\x00", table+i)].decode() for i in required}


root = Path("Assets/Plugins/Android/libs/arm64-v8a")
runtime = Path("Assets/StreamingAssets/Runtime/android-arm64")
libs = {p.name: p.read_bytes() for p in root.glob("*.so")}
assert {"libGardenNative.so", "libGardenApi.so", "libpython3.14.so", "libsqlite3.so"} <= libs.keys()
with ZipFile(runtime/"modules.zip") as modules:
    assert modules.testzip() is None
    libs.update({name: modules.read(name) for name in modules.namelist()})
with ZipFile(runtime/"stdlib.zip") as stdlib:
    assert stdlib.testzip() is None
    assert {"threading.py", "encodings/__init__.py", "json/__init__.py"} <= set(stdlib.namelist())
assert any(name.startswith("binascii.") for name in libs)
assert any(name.startswith("unicodedata.") for name in libs)
for symbol in ("pvz_bind", "pvz_read", "pvz_next", "pvz_new", "pvz_put", "pvz_error", "pvz_release"):
    assert symbol.encode() + b"\0" in libs["libGardenApi.so"]
for symbol in ("garden_start_typed", "garden_event_value", "garden_frame", "garden_stop"):
    assert symbol.encode() + b"\0" in libs["libGardenNative.so"]
assert b"libpython3.14.so\0" in libs["libGardenApi.so"]
assert b"sqlite3_prepare16_v2\0" in libs["libsqlite3.so"]
assert b"sqlite3_bind_parameter_count\0" in libs["libsqlite3.so"]
needed = set().union(*(Dependencies(name, data) for name, data in libs.items()))
missing = needed - libs.keys() - {"liblog.so", "libm.so", "libz.so", "libdl.so", "libc.so", "libandroid.so"}
assert not missing, missing
manifest = Path("Assets/Plugins/Android/GardenNetwork.androidlib/AndroidManifest.xml").read_text(encoding="utf-8")
assert "android.permission.INTERNET" in manifest
assert 'android:process=":garden_server"' in manifest and 'android:exported="false"' in manifest
service = Path("Assets/Plugins/Android/GardenNetwork.androidlib/src/dev/ha/garden/network/GardenService.java").read_text(encoding="utf8")
assert service.index('System.loadLibrary("GardenApi")') < service.index('System.loadLibrary("GardenServer")')
assert 'Java_dev_ha_garden_network_GardenService_run' in Path("Server/Host.cs").read_text(encoding="utf8")
if "libGardenServer.so" not in libs:
    print("PENDING: libGardenServer.so missing, Android dual-process runtime is not ready")
print("PASS:", len(libs), "ARM64 libraries, 16 KiB alignment, dependencies, Python stdlib and TCP manifest")
