using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.DTOs;

public class MototaxiDTO
{
    public int Id { get; set; }

    [Display(Name = "Placa")]
    public string Placa { get; set; } = null!;

    [Display(Name = "Marca")]
    public string Marca { get; set; } = null!;

    [Display(Name = "Modelo")]
    public string Modelo { get; set; } = null!;

    [Display(Name = "Año")]
    public int Año { get; set; }

    [Display(Name = "Kilometraje")]
    public decimal Kilometraje { get; set; }

    [Display(Name = "Estado")]
    public EstadoMototaxi Estado { get; set; }

    [Display(Name = "Fecha de Registro")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime FechaRegistro { get; set; }

    [Display(Name = "Propietario")]
    public string NombrePropietario { get; set; } = null!;

    public int PropietarioId { get; set; }
}