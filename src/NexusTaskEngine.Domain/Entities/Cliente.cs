namespace NexusTaskEngine.Domain.Entities;

/// <summary>
/// Entidade que representa um cliente da loja de semijoias.
/// Armazena dados de cadastro e contato do cliente.
/// </summary>
public class Cliente
{
    /// <summary>
    /// Identificador único do cliente.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome completo do cliente.
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// E-mail único do cliente para contato e login.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Telefone de contato do cliente.
    /// </summary>
    public string? Telefone { get; set; }

    /// <summary>
    /// CPF do cliente para documentação fiscal.
    /// </summary>
    public string? Cpf { get; set; }

    /// <summary>
    /// Endereço completo de entrega/cobrança.
    /// </summary>
    public string? Endereco { get; set; }

    /// <summary>
    /// Cidade do endereço do cliente.
    /// </summary>
    public string? Cidade { get; set; }

    /// <summary>
    /// Estado (UF) do endereço do cliente.
    /// </summary>
    public string? Estado { get; set; }

    /// <summary>
    /// CEP do endereço do cliente.
    /// </summary>
    public string? Cep { get; set; }

    /// <summary>
    /// Indica se o cliente está ativo no sistema.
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
    /// Navegação: pedidos realizados pelo cliente.
    /// </summary>
    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
