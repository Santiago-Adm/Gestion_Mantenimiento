using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.DTOs;

public class UpdateMantenimientoDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El tipo de mantenimiento es requerido")]
    [Display(Name = "Tipo")]
    public TipoMantenimiento Tipo { get; set; }

    [Required(ErrorMessage = "La fecha programada es requerida")]
    [Display(Name = "Fecha Programada")]
    [DataType(DataType.Date)]
    public DateTime FechaProgramada { get; set; }

    [Display(Name = "Fecha Realizada")]
    [DataType(DataType.Date)]
    public DateTime? FechaRealizada { get; set; }

    [Required(ErrorMessage = "El costo es requerido")]
    [Range(0, double.MaxValue, ErrorMessage = "El costo debe ser mayor o igual a 0")]
    [Display(Name = "Costo (S/)")]
    public decimal Costo { get; set; }

    [Required(ErrorMessage = "Las observaciones son requeridas")]
    [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder los 500 caracteres")]
    [Display(Name = "Observaciones")]
    public string Observaciones { get; set; } = null!;

    [Required(ErrorMessage = "El estado es requerido")]
    [Display(Name = "Estado")]
    public EstadoMantenimiento Estado { get; set; }

    [Required(ErrorMessage = "La mototaxi es requerida")]
    [Display(Name = "Mototaxi")]
    public int MototaxiId { get; set; }

    [Required(ErrorMessage = "El técnico es requerido")]
    [Display(Name = "Técnico")]
    public int TecnicoId { get; set; }
}