using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Domain.Entities;

public class Reporte
{
    public int Id { get; set; }
    public string Titulo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public DateTime FechaReporte { get; set; }
    public GravedadReporte Gravedad { get; set; }
    public List<string> Fotos { get; set; } = new List<string>();
    public EstadoReporte Estado { get; set; }
    public int MototaxiId { get; set; }
    public int? TecnicoAsignadoId { get; set; }
    public int? MantenimientoId { get; set; }

    // Navigation properties
    public Mototaxi Mototaxi { get; set; } = null!;
    public Tecnico? TecnicoAsignado { get; set; }
    public Mantenimiento? Mantenimiento { get; set; }
}