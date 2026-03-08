namespace NexusTaskEngine.Application.DTOs;

/// <summary>
/// DTO para transferência de dados de categoria.
/// Usado na resposta da API.
/// </summary>
public record CategoriaDto(
    int Id,
    string Nome,
    string? Descricao,
    bool Ativo,
    DateTime DataCriacao
);

/// <summary>
/// DTO para criação de uma nova categoria.
/// Usado na requisição POST.
/// </summary>
public record CategoriaCreateDto(
    string Nome,
    string? Descricao,
    bool Ativo = true
);

/// <summary>
/// DTO para atualização de uma categoria existente.
/// Usado na requisição PUT.
/// </summary>
public record CategoriaUpdateDto(
    string Nome,
    string? Descricao,
    bool Ativo
);
