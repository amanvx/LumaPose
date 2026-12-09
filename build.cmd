@echo off
pushd "%~dp0"
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /optimize+ /target:winexe /win32icon:LumaPose.ico /out:LumaPose.exe LumaPose.cs Motion.cs Render.cs UI.cs Demo.cs Poses.cs Palette.cs
set result=%errorlevel%
popd
exit /b %result%




