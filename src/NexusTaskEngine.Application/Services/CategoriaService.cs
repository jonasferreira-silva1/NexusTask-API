using Microsoft.EntityFrameworkCore;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Domain.Entities;
using NexusTaskEngine.Infrastructure.Data;

namespace NexusTaskEngine.Application.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio de categorias.
/// Realiza operações CRUD e conversão entre entidades e DTOs.
/// </summary>
public class CategoriaService
{
    private readonly LojaDbContext _context;

    /// <summary>
    /// Construtor que recebe o contexto do banco de dados.
    /// </summary>
    public CategoriaService(LojaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retorna todas as categorias cadastradas.
    /// </summary>
    /// <param name="apenasAtivas">Se true, retorna apenas categorias ativas.</param>
    /// <returns>Lista de categorias.</returns>
    public async Task<IEnumerable<CategoriaDto>> ObterTodasAsync(bool apenasAtivas = false)
    {
        var query = _context.Categorias.AsQueryable();
        if (apenasAtivas) query = query.Where(c => c.Ativo);

        return await query
            .OrderBy(c => c.Nome)
            .Select(c => new CategoriaDto(c.Id, c.Nome, c.Descricao, c.Ativo, c.DataCriacao))
            .ToListAsync();
    }

    /// <summary>
    /// Busca uma categoria pelo ID.
    /// </summary>
    /// <param name="id">ID da categoria.</param>
    /// <returns>DTO da categoria ou null se não encontrada.</returns>
    public async Task<CategoriaDto?> ObterPorIdAsync(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        return categoria == null ? null : ParaDto(categoria);
    }

    /// <summary>
    /// Cria uma nova categoria no banco.
    /// </summary>
    /// <param name="dto">Dados da categoria a criar.</param>
    /// <returns>DTO da categoria criada.</returns>
    public async Task<CategoriaDto> CriarAsync(CategoriaCreateDto dto)
    {
        var categoria = new Categoria
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Ativo = dto.Ativo
        };
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return ParaDto(categoria);
    }

    /// <summary>
    /// Atualiza uma categoria existente.
    /// </summary>
    /// <param name="id">ID da categoria.</param>
    /// <param name="dto">Novos dados da categoria.</param>
    /// <returns>DTO atualizado ou null se não encontrada.</returns>
    public async Task<CategoriaDto?> AtualizarAsync(int id, CategoriaUpdateDto dto)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null) return null;

        categoria.Nome = dto.Nome;
        categoria.Descricao = dto.Descricao;
        categoria.Ativo = dto.Ativo;
        categoria.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ParaDto(categoria);
    }

    /// <summary>
    /// Remove uma categoria pelo ID.
    /// </summary>
    /// <param name="id">ID da categoria.</param>
    /// <returns>True se removida, false se não encontrada.</returns>
    public async Task<bool> RemoverAsync(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null) return false;

        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();
        return true;
    }

    private static CategoriaDto ParaDto(Categoria c) =>
        new(c.Id, c.Nome, c.Descricao, c.Ativo, c.DataCriacao);
}
