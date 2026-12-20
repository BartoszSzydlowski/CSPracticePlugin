@echo off
rem Builds, tests and packages the plugin the same way the GitHub release does,
rem like build.sh and build.ps1, with no PowerShell involved.
rem The zip lands in artifacts\CSPracticePlugin.zip. The version is not read or
rem checked here: the release workflow does that and names the release zip.
rem
rem Usage: build.cmd [--skip-tests or -SkipTests]
rem Needs the .NET 10 SDK and tar.exe, which ships with Windows 10 1803 and later.
setlocal EnableExtensions

set "ROOT=%~dp0"
set "CONFIGURATION=Release"
set "ARTIFACTS=%ROOT%artifacts"
set "SKIP_TESTS=0"

:parse_args
if "%~1"=="" goto :args_done
if /I "%~1"=="--skip-tests" goto :skip_tests_arg
if /I "%~1"=="-SkipTests" goto :skip_tests_arg
if /I "%~1"=="-h" goto :usage
if /I "%~1"=="--help" goto :usage
if /I "%~1"=="/?" goto :usage
echo Unknown option: "%~1" 1>&2
call :print_usage 1>&2
exit /b 2

:skip_tests_arg
set "SKIP_TESTS=1"
shift
goto :parse_args

:usage
call :print_usage
exit /b 0

:args_done
pushd "%ROOT%" || exit /b 1

echo ==^> Building CSPracticePlugin (%CONFIGURATION%)
dotnet restore CSPracticePlugin.sln || goto :fail
dotnet build CSPracticePlugin.sln --configuration %CONFIGURATION% --no-restore || goto :fail

if "%SKIP_TESTS%"=="1" goto :no_tests
echo ==^> Testing
dotnet test --solution CSPracticePlugin.sln --configuration %CONFIGURATION% --no-build || goto :fail
goto :package

:no_tests
echo ==^> Skipping tests

:package
echo ==^> Packaging
set "OUTPUT=%ROOT%CSPracticePlugin\bin\%CONFIGURATION%\net10.0"
set "STAGE=%ARTIFACTS%\package"
set "PLUGIN_DIR=%STAGE%\addons\counterstrikesharp\plugins\CSPracticePlugin"
set "ZIP=%ARTIFACTS%\CSPracticePlugin.zip"

if exist "%STAGE%" rmdir /s /q "%STAGE%"
if exist "%ZIP%" del /f /q "%ZIP%"
mkdir "%PLUGIN_DIR%" || goto :fail
copy /y "%OUTPUT%\CSPracticePlugin.dll" "%PLUGIN_DIR%\" >nul || goto :fail
if exist "%OUTPUT%\CSPracticePlugin.pdb" copy /y "%OUTPUT%\CSPracticePlugin.pdb" "%PLUGIN_DIR%\" >nul

rem Windows' own tar.exe (bsdtar) writes a zip with '/' between folders, which unpacks
rem correctly on a Linux server. The full path skips other tars on PATH, such as the
rem GNU tar from Git for Windows, which cannot write zips.
set "TAR=%SystemRoot%\System32\tar.exe"
if not exist "%TAR%" (
	echo %TAR% was not found; it ships with Windows 10 1803 and later. 1>&2
	goto :fail
)
"%TAR%" -a -c -f "%ZIP%" -C "%STAGE%" addons || goto :fail
rmdir /s /q "%STAGE%"

echo ==^> Done: artifacts\CSPracticePlugin.zip
popd
exit /b 0

:fail
set "EXIT_CODE=%ERRORLEVEL%"
if "%EXIT_CODE%"=="0" set "EXIT_CODE=1"
echo Build failed with exit code %EXIT_CODE%. 1>&2
popd
exit /b %EXIT_CODE%

:print_usage
echo Usage: build.cmd [--skip-tests ^| -SkipTests]
echo.
echo   --skip-tests, -SkipTests  build and package without running the tests
exit /b 0
