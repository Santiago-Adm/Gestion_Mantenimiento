using MaintenanceSuite.Domain.Entities;

namespace MaintenanceSuite.Domain.Interfaces;

public interface ITecnicoRepository : IGenericRepository<Tecnico>
{
    Task<Tecnico?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Tecnico>> GetAllWithDetailsAsync();
}