using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Application.Interfaces;

public interface IClienteService
{
    Task<IEnumerable<Cliente>> ListarAsync();
    Task<Cliente> ObterPorIdAsync(int id);
    Task<Cliente> CadastrarAsync(Cliente cliente);
    Task<Cliente> AtualizarAsync(int id, Cliente cliente);
    Task ExcluirAsync(int id);
}
