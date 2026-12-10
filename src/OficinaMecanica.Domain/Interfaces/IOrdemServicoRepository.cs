using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Domain.Interfaces;

public interface IOrdemServicoRepository : IRepository<OrdemServico>
{
    Task<IEnumerable<OrdemServico>> GetByClienteAsync(int clienteId);
}
