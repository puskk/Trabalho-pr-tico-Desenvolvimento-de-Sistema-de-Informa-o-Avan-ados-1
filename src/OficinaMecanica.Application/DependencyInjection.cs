using Microsoft.Extensions.DependencyInjection;
using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Application.Services;

namespace OficinaMecanica.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IOrdemServicoService, OrdemServicoService>();
        return services;
    }
}
