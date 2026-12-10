using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Application.Interfaces;

public interface IOrdemServicoService
{
    Task<IEnumerable<OrdemServico>> ListarAsync();
    Task<OrdemServico> ObterPorIdAsync(int id);
    Task<OrdemServico> CadastrarAsync(OrdemServico ordem);
    Task<OrdemServico> AtualizarAsync(int id, OrdemServico ordem);
    Task ExcluirAsync(int id);
}
