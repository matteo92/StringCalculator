# Assicurati di essere nella directory dello script
Set-Location $PSScriptRoot

$useDocker = $false
if ($args.Count -gt 0 -and $args[0] -eq "--docker") {
    $useDocker = $true
}

if ($useDocker) {
    Write-Host "Verifica Docker..." -ForegroundColor Yellow
    docker --version
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Docker non trovato! Prova a eseguire senza --docker."
        exit
    }

    Write-Host "Building Docker images..." -ForegroundColor Yellow
    docker compose build

    Write-Host "Avvio della LOGIC CONSOLE (Server)..." -ForegroundColor Green
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "docker compose up logic-console"

    Write-Host "Attendere l'avvio del server (5 secondi)..." -ForegroundColor Cyan
    Start-Sleep -Seconds 5

    Write-Host "Avvio della INPUT CONSOLE (Client)..." -ForegroundColor Magenta
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "docker compose run --rm input-console"
} else {
    Write-Host "Avvio in modalità LOCALE (senza Docker)..." -ForegroundColor Cyan
    
    $projectPath = "src\StringCalculator.ConsoleApp\StringCalculator.ConsoleApp.csproj"

    # Verifica se dotnet è installato
    dotnet --version
    if ($LASTEXITCODE -ne 0) {
        Write-Error ".NET SDK non trovato!"
        exit
    }

    Write-Host "Avvio della LOGIC CONSOLE (Server)..." -ForegroundColor Green
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "dotnet run --project $projectPath -- --mode=server"

    Write-Host "Attendere l'avvio del server (3 secondi)..." -ForegroundColor Cyan
    Start-Sleep -Seconds 3

    Write-Host "Avvio della INPUT CONSOLE (Client)..." -ForegroundColor Magenta
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "dotnet run --project $projectPath -- --mode=input"
}

Write-Host "`nFatto! Se le finestre non si sono aperte, controlla gli errori sopra." -ForegroundColor White
Write-Host "Puoi anche avviare manualmente:" -ForegroundColor Gray
Write-Host "  Server: dotnet run --project $projectPath -- --mode=server" -ForegroundColor Gray
Write-Host "  Client: dotnet run --project $projectPath -- --mode=input" -ForegroundColor Gray
