using Microsoft.AspNetCore.Mvc;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Application.Services;

namespace NexusTaskEngine.API.Controllers;

/// <summary>
/// Controller responsável pelas operações de clientes.
/// Permite listar, criar, atualizar e remover clientes da loja de semijoias.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _clienteService;

    /// <summary>
    /// Construtor que recebe o serviço de clientes por injeção de dependência.
    /// </summary>
    public ClientesController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    /// <summary>
    /// Retorna todos os clientes cadastrados.
    /// </summary>
    /// <param name="apenasAtivos">Se true, retorna apenas clientes ativos (opcional).</param>
    /// <returns>Lista de clientes.</returns>
    /// <response code="200">Lista de clientes retornada com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClienteDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClienteDto>>> ObterTodos([FromQuery] bool? apenasAtivos = null)
    {
        var clientes = await _clienteService.ObterTodosAsync(apenasAtivos);
        return Ok(clientes);
    }

    /// <summary>
    /// Busca um cliente pelo ID.
    /// </summary>
    /// <param name="id">ID do cliente.</param>
    /// <returns>Cliente encontrado ou 404 se não existir.</returns>
    /// <response code="200">Cliente encontrado.</response>
    /// <response code="404">Cliente não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> ObterPorId(int id)
    {
        var cliente = await _clienteService.ObterPorIdAsync(id);
        if (cliente == null) return NotFound();
        return Ok(cliente);
    }

    /// <summary>
    /// Cria um novo cliente.
    /// </summary>
    /// <param name="dto">Dados do cliente a criar.</param>
    /// <returns>Cliente criado.</returns>
    /// <response code="201">Cliente criado com sucesso.</response>
    /// <response code="400">Dados inválidos (validação falhou).</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteDto>> Criar([FromBody] ClienteCreateDto dto)
    {
        var cliente = await _clienteService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = cliente.Id }, cliente);
    }

    /// <summary>
    /// Atualiza um cliente existente.
    /// </summary>
    /// <param name="id">ID do cliente.</param>
    /// <param name="dto">Novos dados do cliente.</param>
    /// <returns>Cliente atualizado ou 404 se não existir.</returns>
    /// <response code="200">Cliente atualizado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="404">Cliente não encontrado.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> Atualizar(int id, [FromBody] ClienteUpdateDto dto)
    {
        var cliente = await _clienteService.AtualizarAsync(id, dto);
        if (cliente == null) return NotFound();
        return Ok(cliente);
    }

    /// <summary>
    /// Remove um cliente pelo ID.
    /// </summary>
    /// <param name="id">ID do cliente.</param>
    /// <returns>204 No Content se removido.</returns>
    /// <response code="204">Cliente removido.</response>
    /// <response code="404">Cliente não encontrado.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        var removido = await _clienteService.RemoverAsync(id);
        if (!removido) return NotFound();
        return NoContent();
    }
}
