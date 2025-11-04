using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.DTOs;

public class MantenimientoDTO
{
    public int Id { get; set; }

    [Display(Name = "Tipo")]
    public TipoMantenimiento Tipo { get; set; }

    [Display(Name = "Fecha Programada")]
    public DateTime FechaProgramada { get; set; }

    [Display(Name = "Fecha Realizada")]
    public DateTime? FechaRealizada { get; set; }

    [Display(Name = "Costo")]
    [DataType(DataType.Currency)]
    public decimal Costo { get; set; }

    [Display(Name = "Observaciones")]
    public string Observaciones { get; set; } = null!;

    [Display(Name = "Estado")]
    public EstadoMantenimiento Estado { get; set; }

    [Display(Name = "Mototaxi")]
    public string MototaxiPlaca { get; set; } = null!;

    [Display(Name = "Técnico")]
    public string TecnicoNombre { get; set; } = null!;

    public int MototaxiId { get; set; }
    public int TecnicoId { get; set; }

    public ReporteDTO? Reporte { get; set; }
}