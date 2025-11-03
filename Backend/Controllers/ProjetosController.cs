using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Core.Entities;
using Backend.Core.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjetosController : BaseController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapperService _mapper;
    private readonly ApplicationDbContext _context;

    public ProjetosController(IUnitOfWork unitOfWork, IMapperService mapper, ApplicationDbContext context)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projetos = await _context.Projetos
            .Include(p => p.Tarefas)
            .ToListAsync();
        var projetosDto = _mapper.Map<IEnumerable<ProjetoDto>>(projetos);
        return HandleResult(projetosDto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var projeto = await _context.Projetos
            .Include(p => p.Tarefas)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (projeto == null)
            return NotFound();

        var projetoDto = _mapper.Map<ProjetoDto>(projeto);
        return HandleResult(projetoDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjetoDto createDto)
    {
        var projeto = _mapper.Map<Projeto>(createDto);
        await _unitOfWork.Repository<Projeto>().AddAsync(projeto);
        await _unitOfWork.SaveChangesAsync();

        var projetoDto = _mapper.Map<ProjetoDto>(projeto);
        return CreatedAtAction(nameof(GetById), new { id = projeto.Id }, projetoDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjetoDto updateDto)
    {
        var projeto = await _unitOfWork.Repository<Projeto>().GetByIdAsync(id);
        if (projeto == null)
            return NotFound();

        projeto = _mapper.Map<UpdateProjetoDto, Projeto>(updateDto);
        projeto.Id = id;
        await _unitOfWork.Repository<Projeto>().UpdateAsync(projeto);
        await _unitOfWork.SaveChangesAsync();

        var projetoDto = _mapper.Map<ProjetoDto>(projeto);
        return HandleResult(projetoDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var projeto = await _context.Projetos
            .Include(p => p.Tarefas)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (projeto == null)
            return NotFound();

        // Regra de negócio: Um projeto só pode ser excluído se não possuir tarefas vinculadas
        if (projeto.Tarefas != null && projeto.Tarefas.Any())
        {
            return BadRequest("Não é possível excluir um projeto que possui tarefas vinculadas. " +
                            "Remova ou transfira todas as tarefas antes de excluir o projeto.");
        }

        await _unitOfWork.Repository<Projeto>().DeleteAsync(projeto);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}
