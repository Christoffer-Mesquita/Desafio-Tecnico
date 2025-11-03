using Backend.Application.DTOs;
using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public DashboardController(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    [HttpGet("metricas")]
    public async Task<IActionResult> GetMetricas()
    {
        const string cacheKey = "dashboard_metricas";
        
        if (_cache.TryGetValue(cacheKey, out DashboardMetricasDto? cachedMetricas))
        {
            return HandleResult(cachedMetricas!);
        }

        var agora = DateTime.UtcNow;

        // Buscar todas as tarefas (excluindo as deletadas)
        var todasTarefas = await _context.Tarefas
            .Where(t => !t.IsDeleted)
            .ToListAsync();

        // Total de tarefas por status
        var totalPorStatus = todasTarefas
            .GroupBy(t => t.Status)
            .ToDictionary(g => g.Key, g => g.Count());

        // Tarefas atrasadas: Status não é "Concluida" e DataPrazo < agora
        var tarefasAtrasadas = todasTarefas.Count(t => 
            t.Status != "Concluida" && 
            t.DataPrazo.HasValue && 
            t.DataPrazo.Value < agora);

        // Tarefas concluídas no prazo: Status é "Concluida" e DataConclusao <= DataPrazo
        var tarefasConcluidasNoPrazo = todasTarefas.Count(t => 
            t.Status == "Concluida" && 
            t.DataConclusao.HasValue && 
            t.DataPrazo.HasValue && 
            t.DataConclusao.Value <= t.DataPrazo.Value);

        // Taxa de conclusão: (Tarefas concluídas / Total de tarefas) * 100
        var totalTarefas = todasTarefas.Count;
        var tarefasConcluidas = todasTarefas.Count(t => t.Status == "Concluida");
        var taxaConclusao = totalTarefas > 0 ? (double)tarefasConcluidas / totalTarefas * 100 : 0;

        var metricas = new DashboardMetricasDto
        {
            TotalTarefasPorStatus = totalPorStatus,
            TarefasAtrasadas = tarefasAtrasadas,
            TarefasConcluidasNoPrazo = tarefasConcluidasNoPrazo,
            TaxaConclusao = Math.Round(taxaConclusao, 2)
        };

        // Cache por 5 minutos
        _cache.Set(cacheKey, metricas, TimeSpan.FromMinutes(5));

        return HandleResult(metricas);
    }
}
