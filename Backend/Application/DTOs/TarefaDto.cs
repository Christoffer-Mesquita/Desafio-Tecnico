namespace Backend.Application.DTOs;

public class TarefaDto : BaseDto
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Responsavel { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime? DataPrazo { get; set; }
    public DateTime? DataConclusao { get; set; }
    public int Prioridade { get; set; }
    public int ProjetoId { get; set; }
    public string? ProjetoNome { get; set; }
    public bool EstaVencida { get; set; } // Sinalização automática de tarefas com prazo vencido
}

public class CreateTarefaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string Status { get; set; } = "Pendente";
    public string Responsavel { get; set; } = string.Empty;
    public DateTime? DataPrazo { get; set; }
    public int Prioridade { get; set; } = 1;
    public int ProjetoId { get; set; }
}

public class UpdateTarefaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Responsavel { get; set; } = string.Empty;
    public DateTime? DataPrazo { get; set; }
    public int Prioridade { get; set; }
    public int ProjetoId { get; set; }
}

public class UpdateTarefaStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class TarefaFilterDto
{
    public int? ProjetoId { get; set; }
    public string? Status { get; set; }
    public string? Responsavel { get; set; }
    public DateTime? DataPrazoInicio { get; set; }
    public DateTime? DataPrazoFim { get; set; }
}

public class DashboardMetricasDto
{
    public Dictionary<string, int> TotalTarefasPorStatus { get; set; } = new();
    public int TarefasAtrasadas { get; set; }
    public int TarefasConcluidasNoPrazo { get; set; }
    public double TaxaConclusao { get; set; }
}