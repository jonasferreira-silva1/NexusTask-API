using Microsoft.EntityFrameworkCore;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Domain.Entities;
using NexusTaskEngine.Infrastructure.Data;

namespace NexusTaskEngine.Application.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio de produtos (semijoias).
/// Realiza operações CRUD e conversão entre entidades e DTOs.
/// </summary>
public class ProdutoService
{
    private readonly LojaDbContext _context;

    /// <summary>
    /// Construtor que recebe o contexto do banco de dados.
    /// </summary>
    public ProdutoService(LojaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retorna todos os produtos, com opção de filtrar por categoria e status ativo.
    /// </summary>
    public async Task<IEnumerable<ProdutoDto>> ObterTodosAsync(int? categoriaId = null, bool? apenasAtivos = null)
    {
        var query = _context.Produtos
            .Include(p => p.Categoria)
            .AsQueryable();

        if (categoriaId.HasValue) query = query.Where(p => p.CategoriaId == categoriaId.Value);
        if (apenasAtivos == true) query = query.Where(p => p.Ativo);

        return await query
            .OrderBy(p => p.Nome)
            .Select(p => new ProdutoDto(
                p.Id, p.Nome, p.Descricao, p.Sku, p.Preco, p.Estoque, p.Ativo, p.ImagemUrl,
                p.CategoriaId, p.Categoria.Nome, p.DataCriacao))
            .ToListAsync();
    }

    /// <summary>
    /// Busca um produto pelo ID.
    /// </summary>
    public async Task<ProdutoDto?> ObterPorIdAsync(int id)
    {
        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
        return produto == null ? null : ParaDto(produto);
    }

    /// <summary>
    /// Cria um novo produto no banco.
    /// </summary>
    public async Task<ProdutoDto> CriarAsync(ProdutoCreateDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Sku = dto.Sku,
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            Ativo = dto.Ativo,
            ImagemUrl = dto.ImagemUrl,
            CategoriaId = dto.CategoriaId
        };
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        await _context.Entry(produto).Reference(p => p.Categoria).LoadAsync();
        return ParaDto(produto);
    }

    /// <summary>
    /// Atualiza um produto existente.
    /// </summary>
    public async Task<ProdutoDto?> AtualizarAsync(int id, ProdutoUpdateDto dto)
    {
        var produto = await _context.Produtos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        if (produto == null) return null;

        produto.Nome = dto.Nome;
        produto.Descricao = dto.Descricao;
        produto.Sku = dto.Sku;
        produto.Preco = dto.Preco;
        produto.Estoque = dto.Estoque;
        produto.Ativo = dto.Ativo;
        produto.ImagemUrl = dto.ImagemUrl;
        produto.CategoriaId = dto.CategoriaId;
        produto.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ParaDto(produto);
    }

    /// <summary>
    /// Remove um produto pelo ID.
    /// </summary>
    public async Task<bool> RemoverAsync(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return false;

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
        return true;
    }

    private static ProdutoDto ParaDto(Produto p) =>
        new(p.Id, p.Nome, p.Descricao, p.Sku, p.Preco, p.Estoque, p.Ativo, p.ImagemUrl,
            p.CategoriaId, p.Categoria?.Nome ?? string.Empty, p.DataCriacao);
}
