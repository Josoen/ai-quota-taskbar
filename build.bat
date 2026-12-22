@echo off
setlocal
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo [ERROR] csc.exe not found: %CSC%
    exit /b 1
)

"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /utf8output /out:"%~dp0AiQuotaTaskbar.exe" /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll "%~dp0Config.cs" "%~dp0UsageClient.cs" "%~dp0UiTheme.cs" "%~dp0WidgetApp.cs"
if errorlevel 1 (
    echo [ERROR] Build failed.
    exit /b 1
)
echo [OK] Built: %~dp0AiQuotaTaskbar.exe
