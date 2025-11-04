using MaintenanceSuite.Domain.Interfaces;

namespace MaintenanceSuite.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly MaintenanceDbContext _context;
    private IMototaxiRepository? _mototaxis;
    private IMantenimientoRepository? _mantenimientos;
    private IReporteRepository? _reportes;
    private ITecnicoRepository? _tecnicos;
    private IPropietarioRepository? _propietarios;

    public UnitOfWork(MaintenanceDbContext context)
    {
        _context = context;
    }

    public IMototaxiRepository Mototaxis => _mototaxis ??= new Repositories.MototaxiRepository(_context);
    public IMantenimientoRepository Mantenimientos => _mantenimientos ??= new Repositories.MantenimientoRepository(_context);
    public IReporteRepository Reportes => _reportes ??= new Repositories.ReporteRepository(_context);
    public ITecnicoRepository Tecnicos => _tecnicos ??= new Repositories.TecnicoRepository(_context);
    public IPropietarioRepository Propietarios => _propietarios ??= new Repositories.PropietarioRepository(_context);

    public async Task<int> CommitAsync()
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var result = await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}