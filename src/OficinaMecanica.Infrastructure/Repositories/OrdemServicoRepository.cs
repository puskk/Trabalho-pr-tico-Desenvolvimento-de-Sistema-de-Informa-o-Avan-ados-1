using Microsoft.EntityFrameworkCore;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Interfaces;
using OficinaMecanica.Infrastructure.Data;

namespace OficinaMecanica.Infrastructure.Repositories;

public class OrdemServicoRepository : Repository<OrdemServico>, IOrdemServicoRepository
{
    public OrdemServicoRepository(AppDbContext context) : base(context) { }

    public override async Task<IEnumerable<OrdemServico>> GetAllAsync() =>
        await _dbSet.AsNoTracking()
                    .Include(o => o.Cliente)
                    .OrderByDescending(o => o.DataEntrada)
                    .ThenByDescending(o => o.Id)
                    .ToListAsync();

    public override async Task<OrdemServico?> GetByIdAsync(int id) =>
        await _dbSet.Include(o => o.Cliente)
                    .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IEnumerable<OrdemServico>> GetByClienteAsync(int clienteId) =>
        await _dbSet.AsNoTracking()
                    .Include(o => o.Cliente)
                    .Where(o => o.ClienteId == clienteId)
                    .ToListAsync();
}
