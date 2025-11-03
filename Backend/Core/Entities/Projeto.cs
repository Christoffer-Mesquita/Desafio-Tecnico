using System.ComponentModel.DataAnnotations;

namespace Backend.Core.Entities;

public class Projeto : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime? DataFim { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Ativo"; // Ativo, Concluído, Cancelado

    [StringLength(100)]
    public string? Responsavel { get; set; }

    // Relacionamento com Tarefas
    public virtual ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
}
