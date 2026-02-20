# Stocks Frontend Startup Script for PowerShell

Write-Host "==========================================="
Write-Host "Stocks Portfolio Frontend Startup"
Write-Host "==========================================="
Write-Host ""

# Get the script directory
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptDir

# Check if node_modules exists
if (-not (Test-Path "node_modules")) {
    Write-Host "Installing dependencies... This may take a few minutes."
    npm install
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Error: Failed to install dependencies" -ForegroundColor Red
        Read-Host "Press Enter to exit"
        exit 1
    }
}

Write-Host ""
Write-Host "Starting development server..."
Write-Host ""
Write-Host "Your application will open at http://localhost:3000" -ForegroundColor Green
Write-Host "Frontend is configured to connect to: https://localhost:7139/api" -ForegroundColor Green
Write-Host ""
Write-Host "To stop the server, press Ctrl+C"
Write-Host ""

npm start

Read-Host "Press Enter to exit"
