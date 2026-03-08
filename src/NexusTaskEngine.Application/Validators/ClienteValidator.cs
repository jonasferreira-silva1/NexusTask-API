using FluentValidation;
using NexusTaskEngine.Application.DTOs;

namespace NexusTaskEngine.Application.Validators;

/// <summary>
/// Validador FluentValidation para criação de cliente.
/// Garante que os dados enviados sejam válidos antes de persistir no banco.
/// </summary>
public class ClienteCreateValidator : AbstractValidator<ClienteCreateDto>
{
    /// <summary>
    /// Construtor que define as regras de validação.
    /// </summary>
    public ClienteCreateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do cliente é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("O e-mail informado não é válido.")
            .MaximumLength(150).WithMessage("O e-mail deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Telefone)
            .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Telefone));

        RuleFor(x => x.Cpf)
            .Length(11, 14).WithMessage("O CPF deve ter entre 11 e 14 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Cpf));

        RuleFor(x => x.Cep)
            .Length(8, 9).When(x => !string.IsNullOrEmpty(x.Cep));
    }
}

/// <summary>
/// Validador FluentValidation para atualização de cliente.
/// </summary>
public class ClienteUpdateValidator : AbstractValidator<ClienteUpdateDto>
{
    /// <summary>
    /// Construtor que define as regras de validação.
    /// </summary>
    public ClienteUpdateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do cliente é obrigatório.")
            .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("O e-mail informado não é válido.")
            .MaximumLength(150).WithMessage("O e-mail deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Telefone)
            .MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Telefone));

        RuleFor(x => x.Cpf)
            .Length(11, 14).When(x => !string.IsNullOrEmpty(x.Cpf));

        RuleFor(x => x.Cep)
            .Length(8, 9).When(x => !string.IsNullOrEmpty(x.Cep));
    }
}
