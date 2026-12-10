using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Web.Models;

namespace OficinaMecanica.Web.Controllers;

public class HomeController : Controller
{
    private readonly IClienteService _clienteService;
    private readonly IOrdemServicoService _ordemService;

    public HomeController(IClienteService clienteService, IOrdemServicoService ordemService)
    {
        _clienteService = clienteService;
        _ordemService = ordemService;
    }

    public async Task<IActionResult> Index()
    {
        var ordens = (await _ordemService.ListarAsync()).ToList();
        ViewBag.TotalClientes = (await _clienteService.ListarAsync()).Count();
        ViewBag.TotalOrdens = ordens.Count;
        ViewBag.Faturamento = ordens.Sum(o => o.Valor);
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
