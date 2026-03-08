namespace NexusTaskEngine.Domain.Entities;

/// <summary>
/// Entidade que representa uma categoria de produtos na loja de semijoias.
/// Exemplos: Colares, Brincos, Pulseiras, Anéis.
/// </summary>
public class Categoria
{
    /// <summary>
    /// Identificador único da categoria.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome da categoria (ex: Colares, Brincos).
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Descrição opcional da categoria.
    /// </summary>
    public string? Descricao { get; set; }

    /// <summary>
    /// Indica se a categoria está ativa para exibição.
    /// </summary>
    public bool Ativo { get; set; } = true;

    /// <summary>
    /// Data de criação do registro.
    /// </summary>
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última atualização do registro.
    /// </summary>
    public DateTime? DataAtualizacao { get; set; }

    /// <summary>
    /// Navegação: lista de produtos nesta categoria.
    /// </summary>
    public virtual ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}
