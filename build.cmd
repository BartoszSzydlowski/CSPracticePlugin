@echo off
rem Builds, tests and packages the plugin by running build.ps1 with PowerShell.
rem Arguments are passed on, e.g.:  build.cmd -SkipTests
setlocal

where pwsh >nul 2>nul
if %ERRORLEVEL% equ 0 (
	set "POWERSHELL=pwsh"
) else (
	set "POWERSHELL=powershell"
)

"%POWERSHELL%" -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1" %*
exit /b %ERRORLEVEL%
