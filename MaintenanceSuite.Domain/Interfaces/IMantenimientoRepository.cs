using MaintenanceSuite.Domain.Entities;
using System.Linq.Expressions;

namespace MaintenanceSuite.Domain.Interfaces;

public interface IMantenimientoRepository : IGenericRepository<Mantenimiento>
{
    Task<IEnumerable<Mantenimiento>> GetAllWithDetailsAsync(Expression<Func<Mantenimiento, bool>>? predicate = null);
    Task<Mantenimiento?> GetWithDetailsAsync(int id);
}