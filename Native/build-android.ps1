# 从项目根目录执行，仅编译 ARM64 桥接库
param(
    [Parameter(Mandatory=$true)][string]$Ndk,
    [Parameter(Mandatory=$true)][string]$PythonInclude
)
$ErrorActionPreference = 'Stop'
$clang = Join-Path $Ndk 'toolchains/llvm/prebuilt/windows-x86_64/bin/clang.exe'
$libs = 'Assets/Plugins/Android/libs/arm64-v8a'
& $clang --target=aarch64-linux-android24 -O2 -fPIC -shared '-Wl,-z,max-page-size=16384' '-Wl,--no-undefined' "-I$PythonInclude" Native/Garden.c "-L$libs" '-lpython3.14' -o "$libs/libGardenNative.so"
if ($LASTEXITCODE -ne 0) { throw "Android ARM64 桥接库编译失败" }
