using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Web.Models;

namespace OficinaMecanica.Web.Controllers;

public class OrdensServicoController : Controller
{
    private readonly IOrdemServicoService _service;
    private readonly IClienteService _clienteService;

    public OrdensServicoController(IOrdemServicoService service, IClienteService clienteService)
    {
        _service = service;
        _clienteService = clienteService;
    }

    // GET: OrdensServico
    public async Task<IActionResult> Index()
    {
        // O repositório utiliza .Include(o => o.Cliente) para trazer o nome do cliente
        var ordens = await _service.ListarAsync();
        return View(ordens.Select(OrdemServicoViewModel.FromEntity));
    }

    // GET: OrdensServico/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            return View(OrdemServicoViewModel.FromEntity(await _service.ObterPorIdAsync(id)));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // GET: OrdensServico/Create
    public async Task<IActionResult> Create()
    {
        var model = new OrdemServicoViewModel();
        await CarregarClientesAsync(model);
        return View(model);
    }

    // POST: OrdensServico/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdemServicoViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CadastrarAsync(model.ToEntity());
                TempData["Sucesso"] = "Ordem de serviço cadastrada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarClientesAsync(model);
        return View(model);
    }

    // GET: OrdensServico/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var model = OrdemServicoViewModel.FromEntity(await _service.ObterPorIdAsync(id));
            await CarregarClientesAsync(model);
            return View(model);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST: OrdensServico/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrdemServicoViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                await _service.AtualizarAsync(id, model.ToEntity());
                TempData["Sucesso"] = "Ordem de serviço atualizada com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarClientesAsync(model);
        return View(model);
    }

    // GET: OrdensServico/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return View(OrdemServicoViewModel.FromEntity(await _service.ObterPorIdAsync(id)));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST: OrdensServico/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Ordem de serviço excluída com sucesso.";
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BusinessException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarClientesAsync(OrdemServicoViewModel model)
    {
        var clientes = await _clienteService.ListarAsync();
        model.Clientes = new SelectList(clientes, "Id", "Nome", model.ClienteId);
    }
}
