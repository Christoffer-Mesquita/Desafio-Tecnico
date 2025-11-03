# Script para testar a API
Write-Host "Iniciando teste da API..." -ForegroundColor Green

# Iniciar o projeto em background
Start-Process -FilePath "dotnet" -ArgumentList "run", "--project", "Backend", "--urls", "http://localhost:5000" -WindowStyle Hidden

# Aguardar a aplicação inicializar
Write-Host "Aguardando aplicação inicializar..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Testar endpoint de health
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/health" -Method GET
    Write-Host "✅ Health endpoint funcionando!" -ForegroundColor Green
    Write-Host "Response: $($response | ConvertTo-Json)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ Erro ao testar health endpoint: $($_.Exception.Message)" -ForegroundColor Red
}

# Testar Swagger
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5000/swagger" -Method GET
    Write-Host "✅ Swagger funcionando!" -ForegroundColor Green
} catch {
    Write-Host "❌ Erro ao testar Swagger: $($_.Exception.Message)" -ForegroundColor Red
}

# Parar o processo
Write-Host "Parando aplicação..." -ForegroundColor Yellow
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Stop-Process -Force

Write-Host "Teste concluído!" -ForegroundColor Green
