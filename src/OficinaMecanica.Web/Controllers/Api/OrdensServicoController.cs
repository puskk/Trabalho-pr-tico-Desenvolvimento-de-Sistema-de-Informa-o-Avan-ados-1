using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Web.Models;

namespace OficinaMecanica.Web.Controllers.Api;

/// <summary>
/// API REST da entidade filha (Ordem de Serviço).
/// </summary>
[ApiController]
[Area("Api")] // separa da geração de links do MVC (controllers MVC têm o mesmo nome)
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdensServicoController : ControllerBase
{
    private readonly IOrdemServicoService _service;

    public OrdensServicoController(IOrdemServicoService service)
    {
        _service = service;
    }

    /// <summary>GET /api/ordensservico — lista todas as ordens de serviço.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrdemServicoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrdemServicoResponse>>> GetAll()
    {
        var ordens = await _service.ListarAsync();
        return Ok(ordens.Select(OrdemServicoResponse.FromEntity));
    }

    /// <summary>GET /api/ordensservico/{id} — busca uma ordem de serviço pelo Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrdemServicoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdemServicoResponse>> GetById(int id)
    {
        try
        {
            return Ok(OrdemServicoResponse.FromEntity(await _service.ObterPorIdAsync(id)));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    /// <summary>POST /api/ordensservico — cria uma nova ordem de serviço.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrdemServicoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrdemServicoResponse>> Create([FromBody] OrdemServicoRequest request)
    {
        try
        {
            var criada = await _service.CadastrarAsync(request.ToEntity());
            var response = OrdemServicoResponse.FromEntity(criada);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>PUT /api/ordensservico/{id} — atualiza uma ordem de serviço existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(OrdemServicoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdemServicoResponse>> Update(int id, [FromBody] OrdemServicoRequest request)
    {
        try
        {
            var atualizada = await _service.AtualizarAsync(id, request.ToEntity());
            return Ok(OrdemServicoResponse.FromEntity(atualizada));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>DELETE /api/ordensservico/{id} — remove uma ordem de serviço.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }
}
