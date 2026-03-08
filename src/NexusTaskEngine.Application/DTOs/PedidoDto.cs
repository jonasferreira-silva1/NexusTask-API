namespace NexusTaskEngine.Application.DTOs;

/// <summary>
/// DTO para item do pedido na resposta da API.
/// </summary>
public record ItemPedidoDto(
    int Id,
    int ProdutoId,
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario,
    decimal ValorTotal
);

/// <summary>
/// DTO para transferência de dados de pedido.
/// Usado na resposta da API.
/// </summary>
public record PedidoDto(
    int Id,
    string NumeroPedido,
    int ClienteId,
    string ClienteNome,
    int Status,
    string StatusDescricao,
    decimal ValorTotal,
    string? Observacoes,
    DateTime DataPedido,
    List<ItemPedidoDto> Itens
);

/// <summary>
/// DTO para criação de um novo pedido.
/// Usado na requisição POST.
/// </summary>
public record ItemPedidoCreateDto(
    int ProdutoId,
    int Quantidade
);

/// <summary>
/// DTO para criação de pedido completo.
/// </summary>
public record PedidoCreateDto(
    int ClienteId,
    string? Observacoes,
    List<ItemPedidoCreateDto> Itens
);
