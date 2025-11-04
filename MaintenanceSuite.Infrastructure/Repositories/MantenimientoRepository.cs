using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MaintenanceSuite.Infrastructure.Repositories;

public class MantenimientoRepository : GenericRepository<Mantenimiento>, IMantenimientoRepository
{
    public MantenimientoRepository(MaintenanceDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Mantenimiento>> GetAllAsync()
    {
        return await _dbSet
            .Include(m => m.Mototaxi)
            .Include(m => m.Tecnico)
            .Include(m => m.Reporte)
            .ToListAsync();
    }

    public async Task<IEnumerable<Mantenimiento>> GetAllWithDetailsAsync(Expression<Func<Mantenimiento, bool>>? predicate = null)
    {
        IQueryable<Mantenimiento> query = _dbSet
            .Include(m => m.Mototaxi)
            .Include(m => m.Tecnico)
            .Include(m => m.Reporte);

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        return await query.ToListAsync();
    }

    public async Task<Mantenimiento?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Mototaxi)
            .Include(m => m.Tecnico)
            .Include(m => m.Reporte)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public override async Task<Mantenimiento?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Mototaxi)
            .Include(m => m.Tecnico)
            .Include(m => m.Reporte)
            .FirstOrDefaultAsync(m => m.Id == id);
    }
}