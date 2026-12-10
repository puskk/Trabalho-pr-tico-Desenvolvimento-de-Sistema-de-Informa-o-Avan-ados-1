using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Web.Models;

namespace OficinaMecanica.Web.Controllers;

public class ClientesController : Controller
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    // GET: Clientes
    public async Task<IActionResult> Index()
    {
        var clientes = await _service.ListarAsync();
        return View(clientes.Select(ClienteViewModel.FromEntity));
    }

    // GET: Clientes/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            return View(ClienteViewModel.FromEntity(await _service.ObterPorIdAsync(id)));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // GET: Clientes/Create
    public IActionResult Create() => View(new ClienteViewModel());

    // POST: Clientes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _service.CadastrarAsync(model.ToEntity());
            TempData["Sucesso"] = "Cliente cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: Clientes/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            return View(ClienteViewModel.FromEntity(await _service.ObterPorIdAsync(id)));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST: Clientes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClienteViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _service.AtualizarAsync(id, model.ToEntity());
            TempData["Sucesso"] = "Cliente atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BusinessException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: Clientes/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return View(ClienteViewModel.FromEntity(await _service.ObterPorIdAsync(id)));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST: Clientes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            TempData["Sucesso"] = "Cliente excluído com sucesso.";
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
}
