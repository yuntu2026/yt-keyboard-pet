@echo off
setlocal DisableDelayedExpansion
set "compiler=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "maker=%TEMP%\PetMaker-%RANDOM%-%RANDOM%-%RANDOM%.exe"
if not exist "%compiler%" (
 echo Windows x64 and .NET Framework 4.8 are required.
 if "%~1"=="" pause
 exit /b 1
)
if exist "%maker%" exit /b 1
"%compiler%" /nologo /optimize+ /codepage:65001 /platform:x64 /r:System.Web.Extensions.dll /r:System.Drawing.dll /out:"%maker%" "%~dp0Maker.cs"
if errorlevel 1 (
 if "%~1"=="" pause
 exit /b 1
)
"%maker%" "%~dp0." %*
set "rc=%errorlevel%"
del /q "%maker%"
if "%~1"=="" pause
exit /b %rc%
