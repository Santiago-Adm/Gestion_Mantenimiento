using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Domain.Entities;

public class Mantenimiento
{
    public int Id { get; set; }
    public TipoMantenimiento Tipo { get; set; }
    public DateTime FechaProgramada { get; set; }
    public DateTime? FechaRealizada { get; set; }
    public decimal Costo { get; set; }
    public string Observaciones { get; set; } = null!;
    public EstadoMantenimiento Estado { get; set; }
    public int MototaxiId { get; set; }
    public int TecnicoId { get; set; }

    // Navigation properties
    public Mototaxi Mototaxi { get; set; } = null!;
    public Tecnico Tecnico { get; set; } = null!;
    public Reporte? Reporte { get; set; }
}