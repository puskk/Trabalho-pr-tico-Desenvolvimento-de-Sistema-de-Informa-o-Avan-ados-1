using Microsoft.EntityFrameworkCore;
using OficinaMecanica.Domain.Entities;
using OficinaMecanica.Domain.Interfaces;
using OficinaMecanica.Infrastructure.Data;

namespace OficinaMecanica.Infrastructure.Repositories;

public class ClienteRepository : Repository<Cliente>, IClienteRepository
{
    public ClienteRepository(AppDbContext context) : base(context) { }

    public override async Task<IEnumerable<Cliente>> GetAllAsync() =>
        await _dbSet.AsNoTracking()
                    .Include(c => c.OrdensServico)
                    .OrderBy(c => c.Nome)
                    .ToListAsync();

    public override async Task<Cliente?> GetByIdAsync(int id) =>
        await _dbSet.Include(c => c.OrdensServico)
                    .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> PossuiOrdensServicoAsync(int clienteId) =>
        await _context.OrdensServico.AnyAsync(o => o.ClienteId == clienteId);

    public async Task<bool> EmailEmUsoAsync(string email, int? ignorarId = null) =>
        await _dbSet.AnyAsync(c => c.Email.ToLower() == email.ToLower()
                                   && (ignorarId == null || c.Id != ignorarId));
}
