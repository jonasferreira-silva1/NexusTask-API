using Microsoft.AspNetCore.Mvc;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Application.Services;
using NexusTaskEngine.Domain.Entities;

namespace NexusTaskEngine.API.Controllers;

/// <summary>
/// Controller responsável pelas operações de pedidos.
/// Permite listar, criar e atualizar status dos pedidos da loja de semijoias.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _pedidoService;

    /// <summary>
    /// Construtor que recebe o serviço de pedidos por injeção de dependência.
    /// </summary>
    public PedidosController(PedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    /// <summary>
    /// Retorna todos os pedidos cadastrados.
    /// </summary>
    /// <param name="clienteId">Filtra por ID do cliente (opcional).</param>
    /// <param name="status">Filtra por status do pedido (opcional).</param>
    /// <returns>Lista de pedidos.</returns>
    /// <response code="200">Lista de pedidos retornada com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PedidoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> ObterTodos(
        [FromQuery] int? clienteId = null,
        [FromQuery] StatusPedido? status = null)
    {
        var pedidos = await _pedidoService.ObterTodosAsync(clienteId, status);
        return Ok(pedidos);
    }

    /// <summary>
    /// Busca um pedido pelo ID.
    /// </summary>
    /// <param name="id">ID do pedido.</param>
    /// <returns>Pedido encontrado ou 404 se não existir.</returns>
    /// <response code="200">Pedido encontrado.</response>
    /// <response code="404">Pedido não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> ObterPorId(int id)
    {
        var pedido = await _pedidoService.ObterPorIdAsync(id);
        if (pedido == null) return NotFound();
        return Ok(pedido);
    }

    /// <summary>
    /// Cria um novo pedido.
    /// Valida estoque disponível e atualiza automaticamente o saldo.
    /// </summary>
    /// <param name="dto">Dados do pedido a criar (cliente, itens com produto e quantidade).</param>
    /// <returns>Pedido criado com número e valor total calculados.</returns>
    /// <response code="201">Pedido criado com sucesso.</response>
    /// <response code="400">Dados inválidos ou estoque insuficiente.</response>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PedidoDto>> Criar([FromBody] PedidoCreateDto dto)
    {
        try
        {
            var pedido = await _pedidoService.CriarAsync(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, pedido);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Atualiza o status de um pedido.
    /// Valores: 0=Pendente, 1=Confirmado, 2=Enviado, 3=Entregue, 4=Cancelado.
    /// </summary>
    /// <param name="id">ID do pedido.</param>
    /// <param name="status">Novo status do pedido.</param>
    /// <returns>Pedido atualizado ou 404 se não existir.</returns>
    /// <response code="200">Status atualizado.</response>
    /// <response code="404">Pedido não encontrado.</response>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> AtualizarStatus(int id, [FromQuery] StatusPedido status)
    {
        var pedido = await _pedidoService.AtualizarStatusAsync(id, status);
        if (pedido == null) return NotFound();
        return Ok(pedido);
    }
}
