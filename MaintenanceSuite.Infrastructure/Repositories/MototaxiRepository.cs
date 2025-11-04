using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSuite.Infrastructure.Repositories;

public class MototaxiRepository : GenericRepository<Mototaxi>, IMototaxiRepository
{
    public MototaxiRepository(MaintenanceDbContext context) : base(context)
    {
    }

    public async Task<Mototaxi?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Propietario)
            .Include(m => m.Mantenimientos)
            .Include(m => m.Reportes)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Mototaxi>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(m => m.Propietario)
            .Include(m => m.Mantenimientos)
            .Include(m => m.Reportes)
            .ToListAsync();
    }
}