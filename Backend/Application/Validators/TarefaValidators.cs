using Backend.Application.DTOs;
using FluentValidation;

namespace Backend.Application.Validators;

public class CreateTarefaDtoValidator : AbstractValidator<CreateTarefaDto>
{
    public CreateTarefaDtoValidator()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("Título é obrigatório")
            .MaximumLength(200).WithMessage("Título deve ter no máximo 200 caracteres");

        RuleFor(x => x.Descricao)
            .MaximumLength(1000).WithMessage("Descrição deve ter no máximo 1000 caracteres");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status é obrigatório")
            .Must(BeValidStatus).WithMessage("Status deve ser: Pendente, EmAndamento, Concluida ou Cancelada");

        RuleFor(x => x.Responsavel)
            .NotEmpty().WithMessage("Responsável é obrigatório")
            .MaximumLength(100).WithMessage("Responsável deve ter no máximo 100 caracteres");

        RuleFor(x => x.Prioridade)
            .InclusiveBetween(1, 4).WithMessage("Prioridade deve ser entre 1 (Baixa) e 4 (Crítica)");

        RuleFor(x => x.ProjetoId)
            .GreaterThan(0).WithMessage("ID do projeto deve ser maior que zero");
    }

    private static bool BeValidStatus(string status)
    {
        var validStatuses = new[] { "Pendente", "EmAndamento", "Concluida", "Cancelada" };
        return validStatuses.Contains(status);
    }
}

public class UpdateTarefaDtoValidator : AbstractValidator<UpdateTarefaDto>
{
    public UpdateTarefaDtoValidator()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("Título é obrigatório")
            .MaximumLength(200).WithMessage("Título deve ter no máximo 200 caracteres");

        RuleFor(x => x.Descricao)
            .MaximumLength(1000).WithMessage("Descrição deve ter no máximo 1000 caracteres");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status é obrigatório")
            .Must(BeValidStatus).WithMessage("Status deve ser: Pendente, EmAndamento, Concluida ou Cancelada");

        RuleFor(x => x.Responsavel)
            .NotEmpty().WithMessage("Responsável é obrigatório")
            .MaximumLength(100).WithMessage("Responsável deve ter no máximo 100 caracteres");

        RuleFor(x => x.Prioridade)
            .InclusiveBetween(1, 4).WithMessage("Prioridade deve ser entre 1 (Baixa) e 4 (Crítica)");

        RuleFor(x => x.ProjetoId)
            .GreaterThan(0).WithMessage("ID do projeto deve ser maior que zero");
    }

    private static bool BeValidStatus(string status)
    {
        var validStatuses = new[] { "Pendente", "EmAndamento", "Concluida", "Cancelada" };
        return validStatuses.Contains(status);
    }
}

public class UpdateTarefaStatusDtoValidator : AbstractValidator<UpdateTarefaStatusDto>
{
    public UpdateTarefaStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status é obrigatório")
            .Must(BeValidStatus).WithMessage("Status deve ser: Pendente, EmAndamento, Concluida ou Cancelada");
    }

    private static bool BeValidStatus(string status)
    {
        var validStatuses = new[] { "Pendente", "EmAndamento", "Concluida", "Cancelada" };
        return validStatuses.Contains(status);
    }
}
