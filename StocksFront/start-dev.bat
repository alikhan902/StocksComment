@echo off
REM Stocks Frontend Startup Script

echo ===========================================
echo Stocks Portfolio Frontend Startup
echo ===========================================
echo.

cd /d "%~dp0"

echo Checking if node_modules exists...
if not exist "node_modules" (
    echo Installing dependencies... This may take a few minutes.
    call npm install
    if errorlevel 1 (
        echo Error: Failed to install dependencies
        pause
        exit /b 1
    )
)

echo.
echo Starting development server...
echo.
echo Your application will open at http://localhost:3000
echo Frontend is configured to connect to: https://localhost:7139/api
echo.
echo To stop the server, press Ctrl+C
echo.

call npm start

pause
