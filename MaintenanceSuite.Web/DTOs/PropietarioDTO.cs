using System.ComponentModel.DataAnnotations;

namespace MaintenanceSuite.Web.DTOs;

public class PropietarioDTO
{
    public int Id { get; set; }

    [Display(Name = "DNI")]
    public string DNI { get; set; } = null!;

    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = null!;

    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = null!;

    [Display(Name = "Correo Electrónico")]
    public string Email { get; set; } = null!;

    [Display(Name = "Dirección")]
    public string Direccion { get; set; } = null!;

    [Display(Name = "Cantidad de Mototaxis")]
    public int CantidadMototaxis { get; set; }
}