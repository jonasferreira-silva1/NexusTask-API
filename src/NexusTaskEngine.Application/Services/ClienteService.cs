using Microsoft.EntityFrameworkCore;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Domain.Entities;
using NexusTaskEngine.Infrastructure.Data;

namespace NexusTaskEngine.Application.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio de clientes.
/// Realiza operações CRUD e conversão entre entidades e DTOs.
/// </summary>
public class ClienteService
{
    private readonly LojaDbContext _context;

    /// <summary>
    /// Construtor que recebe o contexto do banco de dados.
    /// </summary>
    public ClienteService(LojaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retorna todos os clientes cadastrados.
    /// </summary>
    public async Task<IEnumerable<ClienteDto>> ObterTodosAsync(bool? apenasAtivos = null)
    {
        var query = _context.Clientes.AsQueryable();
        if (apenasAtivos == true) query = query.Where(c => c.Ativo);

        return await query
            .OrderBy(c => c.Nome)
            .Select(c => new ClienteDto(c.Id, c.Nome, c.Email, c.Telefone, c.Cpf, c.Endereco, c.Cidade, c.Estado, c.Cep, c.Ativo, c.DataCriacao))
            .ToListAsync();
    }

    /// <summary>
    /// Busca um cliente pelo ID.
    /// </summary>
    public async Task<ClienteDto?> ObterPorIdAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        return cliente == null ? null : ParaDto(cliente);
    }

    /// <summary>
    /// Cria um novo cliente no banco.
    /// </summary>
    public async Task<ClienteDto> CriarAsync(ClienteCreateDto dto)
    {
        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Telefone = dto.Telefone,
            Cpf = dto.Cpf,
            Endereco = dto.Endereco,
            Cidade = dto.Cidade,
            Estado = dto.Estado,
            Cep = dto.Cep,
            Ativo = dto.Ativo
        };
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return ParaDto(cliente);
    }

    /// <summary>
    /// Atualiza um cliente existente.
    /// </summary>
    public async Task<ClienteDto?> AtualizarAsync(int id, ClienteUpdateDto dto)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null) return null;

        cliente.Nome = dto.Nome;
        cliente.Email = dto.Email;
        cliente.Telefone = dto.Telefone;
        cliente.Cpf = dto.Cpf;
        cliente.Endereco = dto.Endereco;
        cliente.Cidade = dto.Cidade;
        cliente.Estado = dto.Estado;
        cliente.Cep = dto.Cep;
        cliente.Ativo = dto.Ativo;
        cliente.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ParaDto(cliente);
    }

    /// <summary>
    /// Remove um cliente pelo ID.
    /// </summary>
    public async Task<bool> RemoverAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null) return false;

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
        return true;
    }

    private static ClienteDto ParaDto(Cliente c) =>
        new(c.Id, c.Nome, c.Email, c.Telefone, c.Cpf, c.Endereco, c.Cidade, c.Estado, c.Cep, c.Ativo, c.DataCriacao);
}
