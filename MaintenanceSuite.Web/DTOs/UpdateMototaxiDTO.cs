using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.DTOs;

public class UpdateMototaxiDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [StringLength(10, MinimumLength = 6, ErrorMessage = "La {0} debe tener entre {2} y {1} caracteres")]
    [Display(Name = "Placa")]
    public string Placa { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [StringLength(50, ErrorMessage = "La {0} no puede tener más de {1} caracteres")]
    [Display(Name = "Marca")]
    public string Marca { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [StringLength(50, ErrorMessage = "El {0} no puede tener más de {1} caracteres")]
    [Display(Name = "Modelo")]
    public string Modelo { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [Range(2000, 2024, ErrorMessage = "El {0} debe estar entre {1} y {2}")]
    [Display(Name = "Año")]
    public int Año { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [Range(0, 999999.99, ErrorMessage = "El {0} debe estar entre {1} y {2}")]
    [Display(Name = "Kilometraje")]
    public decimal Kilometraje { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [Display(Name = "Estado")]
    public EstadoMototaxi Estado { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [Display(Name = "Propietario")]
    public int PropietarioId { get; set; }
}