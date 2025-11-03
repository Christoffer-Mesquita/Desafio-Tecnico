using Backend.Application.DTOs;
using FluentValidation;

namespace Backend.Application.Validators;

public class CreateProjetoDtoValidator : AbstractValidator<CreateProjetoDto>
{
    public CreateProjetoDtoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres");

        RuleFor(x => x.Descricao)
            .MaximumLength(1000).WithMessage("Descrição deve ter no máximo 1000 caracteres");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status é obrigatório")
            .Must(BeValidStatus).WithMessage("Status deve ser: Ativo, Concluído ou Cancelado");

        RuleFor(x => x.Responsavel)
            .MaximumLength(100).WithMessage("Responsável deve ter no máximo 100 caracteres");

        RuleFor(x => x.DataFim)
            .GreaterThan(x => x.DataInicio).WithMessage("Data de fim deve ser posterior à data de início")
            .When(x => x.DataFim.HasValue);
    }

    private static bool BeValidStatus(string status)
    {
        var validStatuses = new[] { "Ativo", "Concluído", "Cancelado" };
        return validStatuses.Contains(status);
    }
}

public class UpdateProjetoDtoValidator : AbstractValidator<UpdateProjetoDto>
{
    public UpdateProjetoDtoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres");

        RuleFor(x => x.Descricao)
            .MaximumLength(1000).WithMessage("Descrição deve ter no máximo 1000 caracteres");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status é obrigatório")
            .Must(BeValidStatus).WithMessage("Status deve ser: Ativo, Concluído ou Cancelado");

        RuleFor(x => x.Responsavel)
            .MaximumLength(100).WithMessage("Responsável deve ter no máximo 100 caracteres");

        RuleFor(x => x.DataFim)
            .GreaterThan(x => x.DataInicio).WithMessage("Data de fim deve ser posterior à data de início")
            .When(x => x.DataFim.HasValue);
    }

    private static bool BeValidStatus(string status)
    {
        var validStatuses = new[] { "Ativo", "Concluído", "Cancelado" };
        return validStatuses.Contains(status);
    }
}
