using Microsoft.EntityFrameworkCore;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Domain.Entities;
using NexusTaskEngine.Infrastructure.Data;

namespace NexusTaskEngine.Application.Services;

/// <summary>
/// Serviço responsável pela lógica de negócio de pedidos.
/// Realiza operações CRUD, cálculo de totais e controle de estoque.
/// </summary>
public class PedidoService
{
    private readonly LojaDbContext _context;

    /// <summary>
    /// Construtor que recebe o contexto do banco de dados.
    /// </summary>
    public PedidoService(LojaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retorna todos os pedidos, com opção de filtrar por cliente e status.
    /// </summary>
    public async Task<IEnumerable<PedidoDto>> ObterTodosAsync(int? clienteId = null, StatusPedido? status = null)
    {
        var query = _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .AsQueryable();

        if (clienteId.HasValue) query = query.Where(p => p.ClienteId == clienteId.Value);
        if (status.HasValue) query = query.Where(p => p.Status == status.Value);

        var pedidos = await query.OrderByDescending(p => p.DataPedido).ToListAsync();
        return pedidos.Select(ParaDto);
    }

    /// <summary>
    /// Busca um pedido pelo ID.
    /// </summary>
    public async Task<PedidoDto?> ObterPorIdAsync(int id)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == id);
        return pedido == null ? null : ParaDto(pedido);
    }

    /// <summary>
    /// Cria um novo pedido, calculando totais e atualizando estoque.
    /// </summary>
    public async Task<PedidoDto> CriarAsync(PedidoCreateDto dto)
    {
        var cliente = await _context.Clientes.FindAsync(dto.ClienteId)
            ?? throw new ArgumentException("Cliente não encontrado.");

        var numeroPedido = $"PED-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        var pedido = new Pedido
        {
            NumeroPedido = numeroPedido,
            ClienteId = dto.ClienteId,
            Status = StatusPedido.Pendente,
            Observacoes = dto.Observacoes
        };

        decimal valorTotal = 0;
        foreach (var itemDto in dto.Itens)
        {
            var produto = await _context.Produtos.FindAsync(itemDto.ProdutoId)
                ?? throw new ArgumentException($"Produto {itemDto.ProdutoId} não encontrado.");

            if (produto.Estoque < itemDto.Quantidade)
                throw new InvalidOperationException($"Estoque insuficiente para o produto {produto.Nome}.");

            var precoUnitario = produto.Preco;
            var valorItem = precoUnitario * itemDto.Quantidade;
            valorTotal += valorItem;

            pedido.Itens.Add(new ItemPedido
            {
                ProdutoId = produto.Id,
                Quantidade = itemDto.Quantidade,
                PrecoUnitario = precoUnitario,
                ValorTotal = valorItem
            });

            produto.Estoque -= itemDto.Quantidade;
        }

        pedido.ValorTotal = valorTotal;
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        await _context.Entry(pedido)
            .Collection(p => p.Itens)
            .Query()
            .Include(i => i.Produto)
            .LoadAsync();

        return ParaDto(pedido);
    }

    /// <summary>
    /// Atualiza o status de um pedido.
    /// </summary>
    public async Task<PedidoDto?> AtualizarStatusAsync(int id, StatusPedido novoStatus)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pedido == null) return null;

        pedido.Status = novoStatus;
        pedido.DataAtualizacao = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return ParaDto(pedido);
    }

    private static string StatusDescricao(StatusPedido s) => s switch
    {
        StatusPedido.Pendente => "Pendente",
        StatusPedido.Confirmado => "Confirmado",
        StatusPedido.Enviado => "Enviado",
        StatusPedido.Entregue => "Entregue",
        StatusPedido.Cancelado => "Cancelado",
        _ => "Desconhecido"
    };

    private static PedidoDto ParaDto(Pedido p) =>
        new(
            p.Id, p.NumeroPedido, p.ClienteId, p.Cliente.Nome,
            (int)p.Status, StatusDescricao(p.Status), p.ValorTotal, p.Observacoes, p.DataPedido,
            p.Itens.Select(i => new ItemPedidoDto(
                i.Id, i.ProdutoId, i.Produto.Nome, i.Quantidade, i.PrecoUnitario, i.ValorTotal)).ToList()
        );
}
