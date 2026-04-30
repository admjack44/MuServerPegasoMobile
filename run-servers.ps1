param(
    [string]$Root = "E:\MuPegaso_Project"
)

$ErrorActionPreference = "Stop"

$publishDataServer = Join-Path $Root "publish\DataServer\DS_Pegaso.exe"
$publishGameServer = Join-Path $Root "publish\GameServer\GS_Pegaso.exe"
$logsRoot = Join-Path $Root "logs"

if (!(Test-Path $publishDataServer)) {
    throw "No se encontró DataServer: $publishDataServer"
}

if (!(Test-Path $publishGameServer)) {
    throw "No se encontró GameServer: $publishGameServer"
}

if (!(Test-Path $logsRoot)) {
    New-Item -ItemType Directory -Path $logsRoot -Force | Out-Null
}

$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$dsLog = Join-Path $logsRoot "DataServer_$timestamp.log"
$gsLog = Join-Path $logsRoot "GameServer_$timestamp.log"

Write-Host "Iniciando servidores MuPegaso..." -ForegroundColor Cyan
Write-Host "DataServer: $publishDataServer"
Write-Host "GameServer: $publishGameServer"
Write-Host "Logs:"
Write-Host " - $dsLog"
Write-Host " - $gsLog"

$dsCmd = "`"$publishDataServer`" *>> `"$dsLog`""
$gsCmd = "`"$publishGameServer`" *>> `"$gsLog`""

Start-Process powershell -ArgumentList "-NoExit", "-Command", $dsCmd -WorkingDirectory (Split-Path $publishDataServer -Parent) | Out-Null
Start-Sleep -Seconds 1
Start-Process powershell -ArgumentList "-NoExit", "-Command", $gsCmd -WorkingDirectory (Split-Path $publishGameServer -Parent) | Out-Null

Write-Host "Servidores lanzados en ventanas separadas." -ForegroundColor Green
