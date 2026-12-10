using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Web.Models;

namespace OficinaMecanica.Web.Controllers.Api;

/// <summary>
/// API REST da entidade pai (Cliente) — opcional no enunciado.
/// </summary>
[ApiController]
[Area("Api")] // separa da geração de links do MVC (controllers MVC têm o mesmo nome)
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClienteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClienteResponse>>> GetAll()
    {
        var clientes = await _service.ListarAsync();
        return Ok(clientes.Select(ClienteResponse.FromEntity));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponse>> GetById(int id)
    {
        try
        {
            return Ok(ClienteResponse.FromEntity(await _service.ObterPorIdAsync(id)));
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteResponse>> Create([FromBody] ClienteRequest request)
    {
        try
        {
            var criado = await _service.CadastrarAsync(request.ToEntity());
            var response = ClienteResponse.FromEntity(criado);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponse>> Update(int id, [FromBody] ClienteRequest request)
    {
        try
        {
            return Ok(ClienteResponse.FromEntity(await _service.AtualizarAsync(id, request.ToEntity())));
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

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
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
        catch (BusinessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
