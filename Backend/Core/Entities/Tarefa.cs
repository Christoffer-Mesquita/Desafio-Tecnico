using System.ComponentModel.DataAnnotations;

namespace Backend.Core.Entities;

public class Tarefa : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Pendente"; // Pendente, EmAndamento, Concluida, Cancelada

    [Required]
    [StringLength(100)]
    public string Responsavel { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataPrazo { get; set; }

    public DateTime? DataConclusao { get; set; }

    public int Prioridade { get; set; } = 1; // 1-Baixa, 2-Média, 3-Alta, 4-Crítica

    // Relacionamento com Projeto
    public int ProjetoId { get; set; }
    public virtual Projeto Projeto { get; set; } = null!;
}
