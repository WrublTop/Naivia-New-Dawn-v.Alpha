@echo off
cd /d "%~dp0"

REM Check if exe exists in current directory (flat publish)
if exist "C#_Programming_Project.exe" (
    echo Starting Naivia: New Dawn...
    start "" "C#_Programming_Project.exe"
    exit
)

REM Check if exe exists in publish subdirectory
if exist "publish\C#_Programming_Project.exe" (
    echo Starting Naivia: New Dawn...
    start "" "publish\C#_Programming_Project.exe"
    exit
)

REM Otherwise, run from source using dotnet
if exist "C#_Programming_Project.csproj" (
    dotnet run --project "C#_Programming_Project.csproj"
    pause
    exit
)

echo ERROR: Could not find game executable or project file.
echo Run this from the project folder or the build output folder.
pause
