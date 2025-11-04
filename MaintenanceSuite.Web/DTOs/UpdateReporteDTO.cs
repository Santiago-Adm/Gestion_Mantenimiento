using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.DTOs;

public class UpdateReporteDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio")]
    [Display(Name = "Estado")]
    public EstadoReporte Estado { get; set; }

    [Display(Name = "Técnico Asignado")]
    public int? TecnicoAsignadoId { get; set; }
}