using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSuite.Infrastructure.Repositories;

public class TecnicoRepository : GenericRepository<Tecnico>, ITecnicoRepository
{
    public TecnicoRepository(MaintenanceDbContext context) : base(context)
    {
    }

    public async Task<Tecnico?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Mantenimientos)
            .Include(t => t.ReportesAsignados)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Tecnico>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(t => t.Mantenimientos)
            .Include(t => t.ReportesAsignados)
            .ToListAsync();
    }
}