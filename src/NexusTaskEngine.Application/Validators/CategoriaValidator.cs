using FluentValidation;
using NexusTaskEngine.Application.DTOs;

namespace NexusTaskEngine.Application.Validators;

/// <summary>
/// Validador FluentValidation para criação de categoria.
/// Garante que os dados enviados sejam válidos antes de persistir no banco.
/// </summary>
public class CategoriaCreateValidator : AbstractValidator<CategoriaCreateDto>
{
    /// <summary>
    /// Construtor que define as regras de validação.
    /// </summary>
    public CategoriaCreateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome da categoria é obrigatório.")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Descricao)
            .MaximumLength(500).WithMessage("A descrição deve ter no máximo 500 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Descricao));
    }
}

/// <summary>
/// Validador FluentValidation para atualização de categoria.
/// </summary>
public class CategoriaUpdateValidator : AbstractValidator<CategoriaUpdateDto>
{
    /// <summary>
    /// Construtor que define as regras de validação.
    /// </summary>
    public CategoriaUpdateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome da categoria é obrigatório.")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Descricao)
            .MaximumLength(500).WithMessage("A descrição deve ter no máximo 500 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Descricao));
    }
}
