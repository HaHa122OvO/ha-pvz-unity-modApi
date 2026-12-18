@echo off
setlocal
if not defined PYTHON_SDK set "PYTHON_SDK=C:\Python313"
if not defined VSCMD_VER call "%ProgramFiles%\Microsoft Visual Studio\2022\Community\VC\Auxiliary\Build\vcvars64.bat"
if errorlevel 1 exit /b 1
pushd "%~dp0.."
if not exist Library\GardenBuild mkdir Library\GardenBuild
if not exist Assets\Plugins\x86_64 mkdir Assets\Plugins\x86_64
cl /nologo /utf-8 /W3 /O2 /MD /LD /I"%PYTHON_SDK%\include" Native\Garden.c /FoLibrary\GardenBuild\Garden.obj /link /LIBPATH:"%PYTHON_SDK%\libs" /IMPLIB:Library\GardenBuild\Garden.lib /OUT:Assets\Plugins\x86_64\GardenNative.dll
exit /b %errorlevel%
