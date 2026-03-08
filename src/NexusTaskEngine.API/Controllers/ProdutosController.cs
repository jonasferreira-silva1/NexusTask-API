using Microsoft.AspNetCore.Mvc;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Application.Services;

namespace NexusTaskEngine.API.Controllers;

/// <summary>
/// Controller responsável pelas operações de produtos (semijoias).
/// Permite listar, criar, atualizar e remover produtos da loja.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _produtoService;

    /// <summary>
    /// Construtor que recebe o serviço de produtos por injeção de dependência.
    /// </summary>
    public ProdutosController(ProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    /// <summary>
    /// Retorna todos os produtos cadastrados.
    /// </summary>
    /// <param name="categoriaId">Filtra por ID da categoria (opcional).</param>
    /// <param name="apenasAtivos">Se true, retorna apenas produtos ativos (opcional).</param>
    /// <returns>Lista de produtos.</returns>
    /// <response code="200">Lista de produtos retornada com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProdutoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProdutoDto>>> ObterTodos(
        [FromQuery] int? categoriaId = null,
        [FromQuery] bool? apenasAtivos = null)
    {
        var produtos = await _produtoService.ObterTodosAsync(categoriaId, apenasAtivos);
        return Ok(produtos);
    }

    /// <summary>
    /// Busca um produto pelo ID.
    /// </summary>
    /// <param name="id">ID do produto.</param>
    /// <returns>Produto encontrado ou 404 se não existir.</returns>
    /// <response code="200">Produto encontrado.</response>
    /// <response code="404">Produto não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoDto>> ObterPorId(int id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null) return NotFound();
        return Ok(produto);
    }

    /// <summary>
    /// Cria um novo produto (semijoia).
    /// </summary>
    /// <param name="dto">Dados do produto a criar.</param>
    /// <returns>Produto criado.</returns>
    /// <response code="201">Produto criado com sucesso.</response>
    /// <response code="400">Dados inválidos (validação falhou).</response>
    [HttpPost]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProdutoDto>> Criar([FromBody] ProdutoCreateDto dto)
    {
        var produto = await _produtoService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = produto.Id }, produto);
    }

    /// <summary>
    /// Atualiza um produto existente.
    /// </summary>
    /// <param name="id">ID do produto.</param>
    /// <param name="dto">Novos dados do produto.</param>
    /// <returns>Produto atualizado ou 404 se não existir.</returns>
    /// <response code="200">Produto atualizado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="404">Produto não encontrado.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoDto>> Atualizar(int id, [FromBody] ProdutoUpdateDto dto)
    {
        var produto = await _produtoService.AtualizarAsync(id, dto);
        if (produto == null) return NotFound();
        return Ok(produto);
    }

    /// <summary>
    /// Remove um produto pelo ID.
    /// </summary>
    /// <param name="id">ID do produto.</param>
    /// <returns>204 No Content se removido.</returns>
    /// <response code="204">Produto removido.</response>
    /// <response code="404">Produto não encontrado.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        var removido = await _produtoService.RemoverAsync(id);
        if (!removido) return NotFound();
        return NoContent();
    }
}
