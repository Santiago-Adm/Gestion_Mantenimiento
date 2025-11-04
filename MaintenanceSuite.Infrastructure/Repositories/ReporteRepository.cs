using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSuite.Infrastructure.Repositories;

public class ReporteRepository : GenericRepository<Reporte>, IReporteRepository
{
    public ReporteRepository(MaintenanceDbContext context) : base(context)
    {
    }

    public async Task<Reporte?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(r => r.Mototaxi)
            .Include(r => r.TecnicoAsignado)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Reporte>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(r => r.Mototaxi)
            .Include(r => r.TecnicoAsignado)
            .ToListAsync();
    }
}