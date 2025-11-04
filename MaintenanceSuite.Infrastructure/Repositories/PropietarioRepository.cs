using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSuite.Infrastructure.Repositories;

public class PropietarioRepository : GenericRepository<Propietario>, IPropietarioRepository
{
    public PropietarioRepository(MaintenanceDbContext context) : base(context)
    {
    }

    public async Task<Propietario?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Mototaxis)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Propietario>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(p => p.Mototaxis)
            .ToListAsync();
    }
}