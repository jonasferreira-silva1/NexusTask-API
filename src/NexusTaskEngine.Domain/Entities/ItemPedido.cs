namespace NexusTaskEngine.Domain.Entities;

/// <summary>
/// Entidade que representa um item individual dentro de um pedido.
/// Relaciona produto, quantidade e preço no momento da compra.
/// </summary>
public class ItemPedido
{
    /// <summary>
    /// Identificador único do item do pedido.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador do pedido ao qual o item pertence.
    /// </summary>
    public int PedidoId { get; set; }

    /// <summary>
    /// Identificador do produto comprado.
    /// </summary>
    public int ProdutoId { get; set; }

    /// <summary>
    /// Quantidade do produto no pedido.
    /// </summary>
    public int Quantidade { get; set; }

    /// <summary>
    /// Preço unitário do produto no momento da compra.
    /// Armazenado para histórico, pois o preço do produto pode mudar.
    /// </summary>
    public decimal PrecoUnitario { get; set; }

    /// <summary>
    /// Valor total do item (Quantidade × PrecoUnitario).
    /// </summary>
    public decimal ValorTotal { get; set; }

    /// <summary>
    /// Navegação: pedido ao qual o item pertence.
    /// </summary>
    public virtual Pedido Pedido { get; set; } = null!;

    /// <summary>
    /// Navegação: produto comprado.
    /// </summary>
    public virtual Produto Produto { get; set; } = null!;
}
