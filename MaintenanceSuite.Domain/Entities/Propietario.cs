namespace MaintenanceSuite.Domain.Entities;

public class Propietario
{
    public int Id { get; set; }
    public string DNI { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Direccion { get; set; } = null!;

    // Navigation property
    public ICollection<Mototaxi> Mototaxis { get; set; } = new List<Mototaxi>();
}