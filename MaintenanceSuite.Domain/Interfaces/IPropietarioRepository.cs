using MaintenanceSuite.Domain.Entities;

namespace MaintenanceSuite.Domain.Interfaces;

public interface IPropietarioRepository : IGenericRepository<Propietario>
{
    Task<Propietario?> GetWithDetailsAsync(int id);
    Task<IEnumerable<Propietario>> GetAllWithDetailsAsync();
}