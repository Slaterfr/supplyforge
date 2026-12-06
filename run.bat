@echo off
title SupplyForge Launcher
echo ==============================================
echo  SUPPLYFORGE: Launching Backend and Frontend
echo ==============================================
echo.

:: 1. Launch C# ASP.NET Core Web API in the background
echo [1/3] Starting Web API Backend in background...
start "" /B dotnet run --project SupplyForge.csproj --launch-profile https
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Failed to start backend Web API.
    pause
    exit /b %ERRORLEVEL%
)

:: 2. Wait for backend to boot up and bind to its ports
echo [2/3] Waiting 5 seconds for Web API to initialize...
timeout /t 5 /nobreak >nul

:: 3. Launch Tauri Desktop Client in the foreground
echo [3/3] Launching Tauri Desktop Client...
cd SupplyForge.Desktop
call npm run tauri dev
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Desktop Client exited with error code %ERRORLEVEL%.
    pause
    exit /b %ERRORLEVEL%
)

echo SupplyForge session terminated.
