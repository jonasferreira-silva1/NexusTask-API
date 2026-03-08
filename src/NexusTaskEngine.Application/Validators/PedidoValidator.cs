using FluentValidation;
using NexusTaskEngine.Application.DTOs;

namespace NexusTaskEngine.Application.Validators;

/// <summary>
/// Validador FluentValidation para criação de pedido.
/// Garante que os dados enviados sejam válidos antes de persistir no banco.
/// </summary>
public class PedidoCreateValidator : AbstractValidator<PedidoCreateDto>
{
    /// <summary>
    /// Construtor que define as regras de validação.
    /// </summary>
    public PedidoCreateValidator()
    {
        RuleFor(x => x.ClienteId)
            .GreaterThan(0).WithMessage("O cliente é obrigatório.");

        RuleFor(x => x.Itens)
            .NotEmpty().WithMessage("O pedido deve ter pelo menos um item.")
            .Must(items => items.Count > 0).WithMessage("O pedido deve ter pelo menos um item.");

        RuleForEach(x => x.Itens).ChildRules(item =>
        {
            item.RuleFor(x => x.ProdutoId)
                .GreaterThan(0).WithMessage("O produto é obrigatório em cada item.");
            item.RuleFor(x => x.Quantidade)
                .GreaterThan(0).WithMessage("A quantidade deve ser maior que zero.");
        });
    }
}
