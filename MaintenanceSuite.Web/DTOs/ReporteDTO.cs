using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.DTOs;

public class ReporteDTO
{
    public int Id { get; set; }

    [Display(Name = "Título")]
    public string Titulo { get; set; } = null!;

    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = null!;

    [Display(Name = "Fecha de Reporte")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime FechaReporte { get; set; }

    [Display(Name = "Gravedad")]
    public GravedadReporte Gravedad { get; set; }

    [Display(Name = "Estado")]
    public EstadoReporte Estado { get; set; }

    public List<string> Fotos { get; set; } = new();

    public int MototaxiId { get; set; }
    public int? TecnicoAsignadoId { get; set; }

    // Datos adicionales
    [Display(Name = "Mototaxi")]
    public string MototaxiPlaca { get; set; } = null!;

    [Display(Name = "Propietario")]
    public string PropietarioNombre { get; set; } = null!;

    [Display(Name = "Técnico Asignado")]
    public string? TecnicoNombre { get; set; }

    [Display(Name = "Mantenimiento")]
    public int? MantenimientoId { get; set; }
}