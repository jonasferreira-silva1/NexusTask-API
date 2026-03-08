namespace NexusTaskEngine.Domain.Entities;

/// <summary>
/// Enum que representa os possíveis status de um pedido na loja.
/// </summary>
public enum StatusPedido
{
    /// <summary>Pedido recebido, aguardando processamento.</summary>
    Pendente = 0,

    /// <summary>Pedido confirmado e em preparação.</summary>
    Confirmado = 1,

    /// <summary>Pedido enviado para o cliente.</summary>
    Enviado = 2,

    /// <summary>Pedido entregue com sucesso.</summary>
    Entregue = 3,

    /// <summary>Pedido cancelado.</summary>
    Cancelado = 4
}

/// <summary>
/// Entidade que representa um pedido realizado por um cliente.
/// Contém informações do pedido e referência aos itens comprados.
/// </summary>
public class Pedido
{
    /// <summary>
    /// Identificador único do pedido.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Número do pedido para identificação (ex: PED-00001).
    /// </summary>
    public string NumeroPedido { get; set; } = string.Empty;

    /// <summary>
    /// Identificador do cliente que realizou o pedido.
    /// </summary>
    public int ClienteId { get; set; }

    /// <summary>
    /// Status atual do pedido no fluxo de entrega.
    /// </summary>
    public StatusPedido Status { get; set; } = StatusPedido.Pendente;

    /// <summary>
    /// Valor total do pedido em reais.
    /// </summary>
    public decimal ValorTotal { get; set; }

    /// <summary>
    /// Observações ou notas adicionais do pedido.
    /// </summary>
    public string? Observacoes { get; set; }

    /// <summary>
    /// Data em que o pedido foi realizado.
    /// </summary>
    public DateTime DataPedido { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data de criação do registro.
    /// </summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última atualização do registro.
    /// </summary>
    public DateTime? DataAtualizacao { get; set; }

    /// <summary>
    /// Navegação: cliente que realizou o pedido.
    /// </summary>
    public virtual Cliente Cliente { get; set; } = null!;

    /// <summary>
    /// Navegação: itens (produtos) do pedido.
    /// </summary>
    public virtual ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
}
