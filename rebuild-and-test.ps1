# Script para rebuild e teste da API
Write-Host "🔄 Parando containers existentes..." -ForegroundColor Yellow
docker-compose -f docker-compose.backend.yml down

Write-Host "🗑️ Removendo imagens antigas..." -ForegroundColor Yellow
docker rmi backend-backend -f 2>$null

Write-Host "🏗️ Fazendo rebuild completo..." -ForegroundColor Yellow
docker-compose -f docker-compose.backend.yml build --no-cache

Write-Host "🚀 Subindo containers..." -ForegroundColor Yellow
docker-compose -f docker-compose.backend.yml up -d

Write-Host "⏳ Aguardando aplicação inicializar..." -ForegroundColor Yellow
Start-Sleep -Seconds 15

Write-Host "🔍 Verificando containers..." -ForegroundColor Yellow
docker ps

Write-Host "🧪 Testando endpoints..." -ForegroundColor Yellow

# Testar Health
try {
    $health = Invoke-RestMethod -Uri "http://localhost:5000/api/health" -Method GET
    Write-Host "✅ Health endpoint: $($health.status)" -ForegroundColor Green
} catch {
    Write-Host "❌ Health endpoint falhou: $($_.Exception.Message)" -ForegroundColor Red
}

# Testar Projetos
try {
    $projetos = Invoke-RestMethod -Uri "http://localhost:5000/api/projetos" -Method GET
    Write-Host "✅ Projetos endpoint: $($projetos.Count) projetos encontrados" -ForegroundColor Green
} catch {
    Write-Host "❌ Projetos endpoint falhou: $($_.Exception.Message)" -ForegroundColor Red
}

# Testar Tarefas
try {
    $tarefas = Invoke-RestMethod -Uri "http://localhost:5000/api/tarefas" -Method GET
    Write-Host "✅ Tarefas endpoint: $($tarefas.Count) tarefas encontradas" -ForegroundColor Green
} catch {
    Write-Host "❌ Tarefas endpoint falhou: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "🌐 Acesse o Swagger em: http://localhost:5000/swagger" -ForegroundColor Cyan
Write-Host "✅ Rebuild e teste concluídos!" -ForegroundColor Green
