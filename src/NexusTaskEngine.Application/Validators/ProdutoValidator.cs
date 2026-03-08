using FluentValidation;
using NexusTaskEngine.Application.DTOs;

namespace NexusTaskEngine.Application.Validators;

/// <summary>
/// Validador FluentValidation para criação de produto.
/// Garante que os dados enviados sejam válidos antes de persistir no banco.
/// </summary>
public class ProdutoCreateValidator : AbstractValidator<ProdutoCreateDto>
{
    /// <summary>
    /// Construtor que define as regras de validação.
    /// </summary>
    public ProdutoCreateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do produto é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("O SKU do produto é obrigatório.")
            .MaximumLength(50).WithMessage("O SKU deve ter no máximo 50 caracteres.");

        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.");

        RuleFor(x => x.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");

        RuleFor(x => x.CategoriaId)
            .GreaterThan(0).WithMessage("A categoria é obrigatória.");

        RuleFor(x => x.Descricao)
            .MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Descricao));
    }
}

/// <summary>
/// Validador FluentValidation para atualização de produto.
/// </summary>
public class ProdutoUpdateValidator : AbstractValidator<ProdutoUpdateDto>
{
    /// <summary>
    /// Construtor que define as regras de validação.
    /// </summary>
    public ProdutoUpdateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do produto é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("O SKU do produto é obrigatório.")
            .MaximumLength(50).WithMessage("O SKU deve ter no máximo 50 caracteres.");

        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.");

        RuleFor(x => x.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");

        RuleFor(x => x.CategoriaId)
            .GreaterThan(0).WithMessage("A categoria é obrigatória.");
    }
}
