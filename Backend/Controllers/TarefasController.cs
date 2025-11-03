using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Core.Entities;
using Backend.Core.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarefasController : BaseController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapperService _mapper;
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;
    private readonly IMemoryCache _cache;

    public TarefasController(
        IUnitOfWork unitOfWork, 
        IMapperService mapper, 
        ApplicationDbContext context,
        INotificationService notificationService,
        IMemoryCache cache)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
        _notificationService = notificationService;
        _cache = cache;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TarefaFilterDto filter)
    {
        var query = _context.Tarefas.AsQueryable();

        // Aplicar filtros
        if (filter.ProjetoId.HasValue)
            query = query.Where(t => t.ProjetoId == filter.ProjetoId.Value);

        if (!string.IsNullOrEmpty(filter.Status))
            query = query.Where(t => t.Status == filter.Status);

        if (!string.IsNullOrEmpty(filter.Responsavel))
            query = query.Where(t => t.Responsavel.Contains(filter.Responsavel));

        if (filter.DataPrazoInicio.HasValue)
            query = query.Where(t => t.DataPrazo.HasValue && t.DataPrazo.Value >= filter.DataPrazoInicio.Value);

        if (filter.DataPrazoFim.HasValue)
            query = query.Where(t => t.DataPrazo.HasValue && t.DataPrazo.Value <= filter.DataPrazoFim.Value);

        var tarefas = await query.Include(t => t.Projeto).ToListAsync();
        var tarefasDto = _mapper.Map<IEnumerable<TarefaDto>>(tarefas);
        
        // Regra de negócio: Tarefas com prazo vencido devem ser sinalizadas automaticamente
        // (Já é feito no mapeamento, mas podemos adicionar lógica adicional se necessário)
        
        return HandleResult(tarefasDto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tarefa = await _context.Tarefas
            .Include(t => t.Projeto)
            .FirstOrDefaultAsync(t => t.Id == id);
        
        if (tarefa == null)
            return NotFound();

        var tarefaDto = _mapper.Map<TarefaDto>(tarefa);
        return HandleResult(tarefaDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTarefaDto createDto)
    {
        // Verificar se o projeto existe
        var projeto = await _unitOfWork.Repository<Projeto>().GetByIdAsync(createDto.ProjetoId);
        if (projeto == null)
            return BadRequest("Projeto não encontrado");

        // Validar status inicial
        if (createDto.Status != "Pendente" && createDto.Status != "EmAndamento")
        {
            return BadRequest("Status inicial da tarefa deve ser 'Pendente' ou 'EmAndamento'");
        }

        var tarefa = _mapper.Map<Tarefa>(createDto);
        await _unitOfWork.Repository<Tarefa>().AddAsync(tarefa);
        await _unitOfWork.SaveChangesAsync();

        // Invalidar cache do dashboard
        _cache.Remove("dashboard_metricas");

        // Notificar responsável sobre atribuição de tarefa
        if (!string.IsNullOrEmpty(tarefa.Responsavel))
        {
            await _notificationService.NotificarTarefaAtribuidaAsync(
                tarefa.Responsavel, 
                tarefa.Titulo, 
                tarefa.Id);
        }

        var tarefaDto = _mapper.Map<TarefaDto>(tarefa);
        return CreatedAtAction(nameof(GetById), new { id = tarefa.Id }, tarefaDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTarefaDto updateDto)
    {
        var tarefa = await _context.Tarefas
            .Include(t => t.Projeto)
            .FirstOrDefaultAsync(t => t.Id == id);
        
        if (tarefa == null)
            return NotFound();

        // Verificar se o projeto existe
        var projeto = await _unitOfWork.Repository<Projeto>().GetByIdAsync(updateDto.ProjetoId);
        if (projeto == null)
            return BadRequest("Projeto não encontrado");

        // Validar transição de status
        if (!IsValidStatusTransition(tarefa.Status, updateDto.Status))
        {
            return BadRequest($"Transição de status inválida. Status atual: {tarefa.Status}. " +
                            "Fluxo permitido: Pendente → EmAndamento → Concluida");
        }

        // Verificar se houve mudança de responsável
        var responsavelAlterado = tarefa.Responsavel != updateDto.Responsavel;

        tarefa.Titulo = updateDto.Titulo;
        tarefa.Descricao = updateDto.Descricao;
        tarefa.Status = updateDto.Status;
        tarefa.Responsavel = updateDto.Responsavel;
        tarefa.DataPrazo = updateDto.DataPrazo;
        tarefa.Prioridade = updateDto.Prioridade;
        tarefa.ProjetoId = updateDto.ProjetoId;
        tarefa.Id = id;

        // Se status for "Concluida", definir data de conclusão automaticamente
        if (updateDto.Status == "Concluida" && !tarefa.DataConclusao.HasValue)
        {
            tarefa.DataConclusao = DateTime.UtcNow;
        }
        else if (updateDto.Status != "Concluida")
        {
            tarefa.DataConclusao = null;
        }

        await _context.SaveChangesAsync();

        // Invalidar cache do dashboard
        _cache.Remove("dashboard_metricas");

        // Notificar novo responsável se houve mudança
        if (responsavelAlterado && !string.IsNullOrEmpty(updateDto.Responsavel))
        {
            await _notificationService.NotificarTarefaAtribuidaAsync(
                updateDto.Responsavel, 
                tarefa.Titulo, 
                tarefa.Id);
        }

        var tarefaDto = _mapper.Map<TarefaDto>(tarefa);
        return HandleResult(tarefaDto);
    }

    private bool IsValidStatusTransition(string statusAtual, string novoStatus)
    {
        // Fluxo permitido: Pendente → EmAndamento → Concluida
        // Também permite voltar para Pendente se estiver EmAndamento (para casos de pausa)
        
        return statusAtual switch
        {
            "Pendente" => novoStatus == "EmAndamento" || novoStatus == "Concluida" || novoStatus == "Pendente",
            "EmAndamento" => novoStatus == "Concluida" || novoStatus == "Pendente" || novoStatus == "EmAndamento",
            "Concluida" => novoStatus == "Concluida", // Uma vez concluída, só pode permanecer concluída
            "Cancelada" => novoStatus == "Pendente" || novoStatus == "Cancelada", // Pode reativar
            _ => false
        };
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTarefaStatusDto statusDto)
    {
        var tarefa = await _context.Tarefas
            .Include(t => t.Projeto)
            .FirstOrDefaultAsync(t => t.Id == id);
        
        if (tarefa == null)
            return NotFound();

        // Validar transição de status
        if (!IsValidStatusTransition(tarefa.Status, statusDto.Status))
        {
            return BadRequest($"Transição de status inválida. Status atual: {tarefa.Status}. " +
                            "Fluxo permitido: Pendente → EmAndamento → Concluida");
        }

        tarefa.Status = statusDto.Status;
        
        // Regra de negócio: Ao concluir tarefa, definir automaticamente a DataConclusao
        if (statusDto.Status == "Concluida")
        {
            tarefa.DataConclusao = DateTime.UtcNow;
        }
        else
        {
            // Se mudar de "Concluida" para outro status, limpar data de conclusão
            tarefa.DataConclusao = null;
        }

        await _context.SaveChangesAsync();

        // Invalidar cache do dashboard
        _cache.Remove("dashboard_metricas");

        var tarefaDto = _mapper.Map<TarefaDto>(tarefa);
        return HandleResult(tarefaDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tarefa = await _unitOfWork.Repository<Tarefa>().GetByIdAsync(id);
        if (tarefa == null)
            return NotFound();

        // Regra de negócio: Tarefa não pode ser excluída se estiver com status "Em Andamento"
        if (tarefa.Status == "EmAndamento")
        {
            return BadRequest("Não é possível excluir uma tarefa com status 'Em Andamento'. " +
                            "Finalize ou cancele a tarefa antes de excluí-la.");
        }

        await _unitOfWork.Repository<Tarefa>().DeleteAsync(tarefa);
        await _unitOfWork.SaveChangesAsync();

        // Invalidar cache do dashboard
        _cache.Remove("dashboard_metricas");

        return NoContent();
    }
}
