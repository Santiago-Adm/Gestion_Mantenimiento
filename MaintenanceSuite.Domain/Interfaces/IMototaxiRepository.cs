using MaintenanceSuite.Domain.Entities;

namespace MaintenanceSuite.Domain.Interfaces;

public interface IMototaxiRepository : IGenericRepository<Mototaxi>
{
    Task<Mototaxi?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Mototaxi>> GetAllWithDetailsAsync();
}