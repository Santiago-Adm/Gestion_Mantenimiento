namespace MaintenanceSuite.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IMototaxiRepository Mototaxis { get; }
    IMantenimientoRepository Mantenimientos { get; }
    IReporteRepository Reportes { get; }
    ITecnicoRepository Tecnicos { get; }
    IPropietarioRepository Propietarios { get; }
    
    Task<int> CommitAsync();
}