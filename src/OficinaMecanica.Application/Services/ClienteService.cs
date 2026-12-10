using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Domain.Interfaces;

namespace OficinaMecanica.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Cliente>> ListarAsync() => _repository.GetAllAsync();

    public async Task<Cliente> ObterPorIdAsync(int id) =>
        await _repository.GetByIdAsync(id)
        ?? throw new NotFoundException($"Cliente com Id {id} não encontrado.");

    public async Task<Cliente> CadastrarAsync(Cliente cliente)
    {
        cliente.DataCadastro = DateOnly.FromDateTime(DateTime.Today);
        await ValidarAsync(cliente, null);

        await _repository.AddAsync(cliente);
        return cliente;
    }

    public async Task<Cliente> AtualizarAsync(int id, Cliente cliente)
    {
        var existente = await ObterPorIdAsync(id);
        await ValidarAsync(cliente, id);

        existente.Nome = cliente.Nome.Trim();
        existente.Telefone = cliente.Telefone.Trim();
        existente.Email = cliente.Email.Trim();

        await _repository.UpdateAsync(existente);
        return existente;
    }

    public async Task ExcluirAsync(int id)
    {
        var cliente = await ObterPorIdAsync(id);

        // Regra de negócio 1: não permite excluir cliente com ordens de serviço vinculadas
        if (await _repository.PossuiOrdensServicoAsync(id))
            throw new BusinessException(
                "Não é possível excluir o cliente, pois existem ordens de serviço vinculadas a ele.");

        await _repository.DeleteAsync(cliente);
    }

    private async Task ValidarAsync(Cliente cliente, int? id)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nome) || cliente.Nome.Trim().Length < 3)
            throw new BusinessException("O nome do cliente deve ter pelo menos 3 caracteres.");

        if (string.IsNullOrWhiteSpace(cliente.Telefone))
            throw new BusinessException("O telefone do cliente é obrigatório.");

        if (string.IsNullOrWhiteSpace(cliente.Email) || !cliente.Email.Contains('@'))
            throw new BusinessException("Informe um e-mail válido.");

        // Regra de negócio 2: e-mail não pode se repetir entre clientes
        if (await _repository.EmailEmUsoAsync(cliente.Email.Trim(), id))
            throw new BusinessException("Já existe um cliente cadastrado com este e-mail.");

        cliente.Nome = cliente.Nome.Trim();
        cliente.Telefone = cliente.Telefone.Trim();
        cliente.Email = cliente.Email.Trim();
    }
}
