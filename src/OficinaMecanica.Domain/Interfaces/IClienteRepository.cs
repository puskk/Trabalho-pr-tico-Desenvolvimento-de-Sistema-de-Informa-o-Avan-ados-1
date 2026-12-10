using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Domain.Interfaces;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<bool> PossuiOrdensServicoAsync(int clienteId);
    Task<bool> EmailEmUsoAsync(string email, int? ignorarId = null);
}
