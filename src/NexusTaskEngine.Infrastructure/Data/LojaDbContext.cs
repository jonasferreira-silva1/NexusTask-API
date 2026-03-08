using Microsoft.EntityFrameworkCore;
using NexusTaskEngine.Domain.Entities;

namespace NexusTaskEngine.Infrastructure.Data;

/// <summary>
/// Contexto do Entity Framework para a loja de semijoias.
/// Gerencia o mapeamento das entidades e a conexão com o banco PostgreSQL.
/// </summary>
public class LojaDbContext : DbContext
{
    /// <summary>
    /// Construtor que recebe as opções de configuração do DbContext.
    /// </summary>
    /// <param name="options">Opções de configuração do Entity Framework.</param>
    public LojaDbContext(DbContextOptions<LojaDbContext> options) : base(options) { }

    /// <summary>
    /// Tabela de categorias de produtos.
    /// </summary>
    public DbSet<Categoria> Categorias => Set<Categoria>();

    /// <summary>
    /// Tabela de produtos (semijoias).
    /// </summary>
    public DbSet<Produto> Produtos => Set<Produto>();

    /// <summary>
    /// Tabela de clientes.
    /// </summary>
    public DbSet<Cliente> Clientes => Set<Cliente>();

    /// <summary>
    /// Tabela de pedidos.
    /// </summary>
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    /// <summary>
    /// Tabela de itens dos pedidos.
    /// </summary>
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

    /// <summary>
    /// Configura o modelo de dados e os relacionamentos entre entidades.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração da entidade Categoria
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Descricao).HasMaxLength(500);
        });

        // Configuração da entidade Produto
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Preco).HasPrecision(18, 2);
            entity.HasIndex(e => e.Sku).IsUnique();
            entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(e => e.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuração da entidade Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Telefone).HasMaxLength(20);
            entity.Property(e => e.Cpf).HasMaxLength(14);
        });

        // Configuração da entidade Pedido
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NumeroPedido).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ValorTotal).HasPrecision(18, 2);
            entity.HasIndex(e => e.NumeroPedido).IsUnique();
            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuração da entidade ItemPedido
        modelBuilder.Entity<ItemPedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PrecoUnitario).HasPrecision(18, 2);
            entity.Property(e => e.ValorTotal).HasPrecision(18, 2);
            entity.HasOne(e => e.Pedido)
                .WithMany(p => p.Itens)
                .HasForeignKey(e => e.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Produto)
                .WithMany(p => p.ItensPedido)
                .HasForeignKey(e => e.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
