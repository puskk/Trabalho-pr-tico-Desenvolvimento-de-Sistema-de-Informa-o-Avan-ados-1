using OficinaMecanica.Application.Interfaces;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Exceptions;
using OficinaMecanica.Domain.Interfaces;

namespace OficinaMecanica.Application.Services;

public class OrdemServicoService : IOrdemServicoService
{
    public const decimal ValorMaximo = 100_000m;

    private readonly IOrdemServicoRepository _repository;
    private readonly IClienteRepository _clienteRepository;

    public OrdemServicoService(IOrdemServicoRepository repository, IClienteRepository clienteRepository)
    {
        _repository = repository;
        _clienteRepository = clienteRepository;
    }

    public Task<IEnumerable<OrdemServico>> ListarAsync() => _repository.GetAllAsync();

    public async Task<OrdemServico> ObterPorIdAsync(int id) =>
        await _repository.GetByIdAsync(id)
        ?? throw new NotFoundException($"Ordem de serviço com Id {id} não encontrada.");

    public async Task<OrdemServico> CadastrarAsync(OrdemServico ordem)
    {
        await ValidarAsync(ordem);
        ValidarDataNaoRetroativa(ordem.DataEntrada);

        ordem.Cliente = null;
        await _repository.AddAsync(ordem);
        return await ObterPorIdAsync(ordem.Id);
    }

    public async Task<OrdemServico> AtualizarAsync(int id, OrdemServico ordem)
    {
        var existente = await ObterPorIdAsync(id);
        await ValidarAsync(ordem);

        // Na edição só valida a data se ela foi alterada (permite editar OS antigas)
        if (ordem.DataEntrada != existente.DataEntrada)
            ValidarDataNaoRetroativa(ordem.DataEntrada);

        existente.Descricao = ordem.Descricao.Trim();
        existente.Valor = ordem.Valor;
        existente.DataEntrada = ordem.DataEntrada;
        existente.ClienteId = ordem.ClienteId;

        await _repository.UpdateAsync(existente);
        return await ObterPorIdAsync(id);
    }

    public async Task ExcluirAsync(int id)
    {
        var ordem = await ObterPorIdAsync(id);
        await _repository.DeleteAsync(ordem);
    }

    private async Task ValidarAsync(OrdemServico ordem)
    {
        if (string.IsNullOrWhiteSpace(ordem.Descricao))
            throw new BusinessException("A descrição do serviço é obrigatória.");

        // Regra de negócio 3: valor deve ser positivo e dentro do limite
        if (ordem.Valor <= 0)
            throw new BusinessException("O valor da ordem de serviço deve ser maior que zero.");

        if (ordem.Valor > ValorMaximo)
            throw new BusinessException($"O valor da ordem de serviço não pode ultrapassar {ValorMaximo:C}.");

        // Regra de negócio 4: a OS deve estar vinculada a um cliente existente
        if (await _clienteRepository.GetByIdAsync(ordem.ClienteId) is null)
            throw new BusinessException($"Cliente com Id {ordem.ClienteId} não existe.");

        ordem.Descricao = ordem.Descricao.Trim();
    }

    // Regra de negócio 5: não permite cadastrar OS com data retroativa
    private static void ValidarDataNaoRetroativa(DateOnly data)
    {
        if (data < DateOnly.FromDateTime(DateTime.Today))
            throw new BusinessException("A data de entrada não pode ser anterior à data de hoje.");
    }
}
