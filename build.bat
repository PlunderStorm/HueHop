@echo off
rem Builds HueHop.exe with the C# compiler that ships with Windows. Nothing to install.
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" /nologo /codepage:65001 /optimize /target:winexe /out:HueHop.exe /win32icon:src\icon.ico /resource:src\icon.ico,HueHop.icon.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll src\*.cs
if errorlevel 1 (echo Build failed.) else (echo Done: HueHop.exe)
pause
