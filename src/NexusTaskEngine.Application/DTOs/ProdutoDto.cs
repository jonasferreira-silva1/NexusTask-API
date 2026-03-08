namespace NexusTaskEngine.Application.DTOs;

/// <summary>
/// DTO para transferência de dados de produto.
/// Usado na resposta da API.
/// </summary>
public record ProdutoDto(
    int Id,
    string Nome,
    string? Descricao,
    string Sku,
    decimal Preco,
    int Estoque,
    bool Ativo,
    string? ImagemUrl,
    int CategoriaId,
    string? CategoriaNome,
    DateTime DataCriacao
);

/// <summary>
/// DTO para criação de um novo produto.
/// Usado na requisição POST.
/// </summary>
public record ProdutoCreateDto(
    string Nome,
    string? Descricao,
    string Sku,
    decimal Preco,
    int Estoque,
    int CategoriaId,
    bool Ativo = true,
    string? ImagemUrl = null
);

/// <summary>
/// DTO para atualização de um produto existente.
/// Usado na requisição PUT.
/// </summary>
public record ProdutoUpdateDto(
    string Nome,
    string? Descricao,
    string Sku,
    decimal Preco,
    int Estoque,
    bool Ativo,
    string? ImagemUrl,
    int CategoriaId
);
