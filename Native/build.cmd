@echo off
setlocal
if not defined PYTHON_SDK set "PYTHON_SDK=C:\Python313"
if not defined VSCMD_VER call "%ProgramFiles%\Microsoft Visual Studio\2022\Community\VC\Auxiliary\Build\vcvars64.bat"
if errorlevel 1 exit /b 1
pushd "%~dp0.."
if not exist Library\GardenBuild mkdir Library\GardenBuild
if not exist Assets\Plugins\x86_64 mkdir Assets\Plugins\x86_64
if /i "%~1"=="api" goto api
set "GARDEN_DLL=Assets\Plugins\x86_64\GardenNative.dll"
if /i "%~1"=="stage" set "GARDEN_DLL=Library\GardenBuild\GardenNative.dll"
cl /nologo /utf-8 /W3 /O2 /MD /LD /I"%PYTHON_SDK%\include" Native\Garden.c /FoLibrary\GardenBuild\Garden.obj /link /LIBPATH:"%PYTHON_SDK%\libs" /IMPLIB:Library\GardenBuild\Garden.lib /OUT:%GARDEN_DLL%
if errorlevel 1 exit /b 1
:api
cl /nologo /utf-8 /W3 /O2 /MD /LD /I"%PYTHON_SDK%\include" Native\Pvz.c /FoLibrary\GardenBuild\Pvz.obj /link /LIBPATH:"%PYTHON_SDK%\libs" /IMPLIB:Library\GardenBuild\Pvz.lib /OUT:Assets\Plugins\x86_64\GardenApi.dll
exit /b %errorlevel%
