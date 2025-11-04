using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.DTOs;

public class CreateMantenimientoDTO
{
    [Required(ErrorMessage = "El tipo de mantenimiento es obligatorio")]
    [Display(Name = "Tipo")]
    public TipoMantenimiento Tipo { get; set; }

    [Required(ErrorMessage = "La fecha programada es obligatoria")]
    [Display(Name = "Fecha Programada")]
    [DataType(DataType.Date)]
    public DateTime FechaProgramada { get; set; }

    [Required(ErrorMessage = "El costo es obligatorio")]
    [Range(0, 99999.99, ErrorMessage = "El costo debe estar entre {1} y {2}")]
    [Display(Name = "Costo")]
    [DataType(DataType.Currency)]
    public decimal Costo { get; set; }

    [Required(ErrorMessage = "Las observaciones son obligatorias")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Las observaciones deben tener entre {2} y {1} caracteres")]
    [Display(Name = "Observaciones")]
    public string Observaciones { get; set; } = null!;

    [Required(ErrorMessage = "Debe seleccionar una mototaxi")]
    [Display(Name = "Mototaxi")]
    public int MototaxiId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un técnico")]
    [Display(Name = "Técnico")]
    public int TecnicoId { get; set; }

    // Propiedades para el reporte (opcional)
    public CreateReporteDTO? Reporte { get; set; }
}