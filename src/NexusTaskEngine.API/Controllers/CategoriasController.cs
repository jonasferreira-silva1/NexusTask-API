using Microsoft.AspNetCore.Mvc;
using NexusTaskEngine.Application.DTOs;
using NexusTaskEngine.Application.Services;

namespace NexusTaskEngine.API.Controllers;

/// <summary>
/// Controller responsável pelas operações de categorias de produtos.
/// Permite listar, criar, atualizar e remover categorias da loja de semijoias.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaService _categoriaService;

    /// <summary>
    /// Construtor que recebe o serviço de categorias por injeção de dependência.
    /// </summary>
    public CategoriasController(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    /// <summary>
    /// Retorna todas as categorias cadastradas.
    /// </summary>
    /// <param name="apenasAtivas">Se true, retorna apenas categorias ativas (default: false).</param>
    /// <returns>Lista de categorias.</returns>
    /// <response code="200">Lista de categorias retornada com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> ObterTodas([FromQuery] bool apenasAtivas = false)
    {
        var categorias = await _categoriaService.ObterTodasAsync(apenasAtivas);
        return Ok(categorias);
    }

    /// <summary>
    /// Busca uma categoria pelo ID.
    /// </summary>
    /// <param name="id">ID da categoria.</param>
    /// <returns>Categoria encontrada ou 404 se não existir.</returns>
    /// <response code="200">Categoria encontrada.</response>
    /// <response code="404">Categoria não encontrada.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> ObterPorId(int id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        if (categoria == null) return NotFound();
        return Ok(categoria);
    }

    /// <summary>
    /// Cria uma nova categoria.
    /// </summary>
    /// <param name="dto">Dados da categoria a criar.</param>
    /// <returns>Categoria criada.</returns>
    /// <response code="201">Categoria criada com sucesso.</response>
    /// <response code="400">Dados inválidos (validação falhou).</response>
    [HttpPost]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoriaDto>> Criar([FromBody] CategoriaCreateDto dto)
    {
        var categoria = await _categoriaService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = categoria.Id }, categoria);
    }

    /// <summary>
    /// Atualiza uma categoria existente.
    /// </summary>
    /// <param name="id">ID da categoria.</param>
    /// <param name="dto">Novos dados da categoria.</param>
    /// <returns>Categoria atualizada ou 404 se não existir.</returns>
    /// <response code="200">Categoria atualizada.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="404">Categoria não encontrada.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> Atualizar(int id, [FromBody] CategoriaUpdateDto dto)
    {
        var categoria = await _categoriaService.AtualizarAsync(id, dto);
        if (categoria == null) return NotFound();
        return Ok(categoria);
    }

    /// <summary>
    /// Remove uma categoria pelo ID.
    /// </summary>
    /// <param name="id">ID da categoria.</param>
    /// <returns>204 No Content se removida.</returns>
    /// <response code="204">Categoria removida.</response>
    /// <response code="404">Categoria não encontrada.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        var removido = await _categoriaService.RemoverAsync(id);
        if (!removido) return NotFound();
        return NoContent();
    }
}
