namespace NexusTaskEngine.Domain.Entities;

/// <summary>
/// Entidade que representa um produto (semijoia) da loja.
/// Armazena informações como nome, preço, estoque e categoria.
/// </summary>
public class Produto
{
    /// <summary>
    /// Identificador único do produto.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome do produto/semijoia.
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Descrição detalhada do produto.
    /// </summary>
    public string? Descricao { get; set; }

    /// <summary>
    /// Código SKU único do produto para controle de estoque.
    /// </summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Preço de venda do produto em reais.
    /// </summary>
    public decimal Preco { get; set; }

    /// <summary>
    /// Quantidade em estoque disponível para venda.
    /// </summary>
    public int Estoque { get; set; }

    /// <summary>
    /// Indica se o produto está ativo e disponível para venda.
    /// </summary>
    public bool Ativo { get; set; } = true;

    /// <summary>
    /// URL da imagem principal do produto.
    /// </summary>
    public string? ImagemUrl { get; set; }

    /// <summary>
    /// Identificador da categoria à qual o produto pertence.
    /// </summary>
    public int CategoriaId { get; set; }

    /// <summary>
    /// Data de criação do registro.
    /// </summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última atualização do registro.
    /// </summary>
    public DateTime? DataAtualizacao { get; set; }

    /// <summary>
    /// Navegação: categoria do produto.
    /// </summary>
    public virtual Categoria Categoria { get; set; } = null!;

    /// <summary>
    /// Navegação: itens de pedido que contêm este produto.
    /// </summary>
    public virtual ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();
}
