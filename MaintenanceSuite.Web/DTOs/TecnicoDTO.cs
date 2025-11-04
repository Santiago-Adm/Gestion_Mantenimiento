using System.ComponentModel.DataAnnotations;

namespace MaintenanceSuite.Web.DTOs;

public class TecnicoDTO
{
    public int Id { get; set; }

    [Display(Name = "DNI")]
    public string DNI { get; set; } = null!;

    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = null!;

    [Display(Name = "Especialidad")]
    public string Especialidad { get; set; } = null!;

    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = null!;

    [Display(Name = "Disponible")]
    public bool Disponible { get; set; }

    [Display(Name = "Mantenimientos Asignados")]
    public int MantenimientosCount { get; set; }

    [Display(Name = "Reportes Asignados")]
    public int ReportesCount { get; set; }
}