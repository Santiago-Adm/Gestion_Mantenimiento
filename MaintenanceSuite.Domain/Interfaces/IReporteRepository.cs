using MaintenanceSuite.Domain.Entities;

namespace MaintenanceSuite.Domain.Interfaces;

public interface IReporteRepository : IGenericRepository<Reporte>
{
    Task<Reporte?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Reporte>> GetAllWithDetailsAsync();
}