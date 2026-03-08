namespace NexusTaskEngine.Application.DTOs;

/// <summary>
/// DTO para transferência de dados de cliente.
/// Usado na resposta da API.
/// </summary>
public record ClienteDto(
    int Id,
    string Nome,
    string Email,
    string? Telefone,
    string? Cpf,
    string? Endereco,
    string? Cidade,
    string? Estado,
    string? Cep,
    bool Ativo,
    DateTime DataCriacao
);

/// <summary>
/// DTO para criação de um novo cliente.
/// Usado na requisição POST.
/// </summary>
public record ClienteCreateDto(
    string Nome,
    string Email,
    string? Telefone,
    string? Cpf,
    string? Endereco,
    string? Cidade,
    string? Estado,
    string? Cep,
    bool Ativo = true
);

/// <summary>
/// DTO para atualização de um cliente existente.
/// Usado na requisição PUT.
/// </summary>
public record ClienteUpdateDto(
    string Nome,
    string Email,
    string? Telefone,
    string? Cpf,
    string? Endereco,
    string? Cidade,
    string? Estado,
    string? Cep,
    bool Ativo
);
