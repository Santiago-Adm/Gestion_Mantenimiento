using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Domain.Entities;

public class Mototaxi
{
    public int Id { get; set; }
    public string Placa { get; set; } = null!;
    public string Marca { get; set; } = null!;
    public string Modelo { get; set; } = null!;
    public int Año { get; set; }
    public decimal Kilometraje { get; set; }
    public EstadoMototaxi Estado { get; set; }
    public DateTime FechaRegistro { get; set; }
    public int PropietarioId { get; set; }

    // Navigation properties
    public Propietario Propietario { get; set; } = null!;
    public ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();
    public ICollection<Reporte> Reportes { get; set; } = new List<Reporte>();
}