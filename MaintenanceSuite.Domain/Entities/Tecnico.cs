namespace MaintenanceSuite.Domain.Entities;

public class Tecnico
{
    public int Id { get; set; }
    public string DNI { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string Especialidad { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public bool Disponible { get; set; }

    // Navigation properties
    public ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();
    public ICollection<Reporte> ReportesAsignados { get; set; } = new List<Reporte>();
}