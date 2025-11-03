namespace Backend.Application.DTOs;

public class ProjetoDto : BaseDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Responsavel { get; set; }
    public int TotalTarefas { get; set; }
    public int TarefasConcluidas { get; set; }
}

public class CreateProjetoDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public string Status { get; set; } = "Ativo";
    public string? Responsavel { get; set; }
}

public class UpdateProjetoDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Responsavel { get; set; }
}
