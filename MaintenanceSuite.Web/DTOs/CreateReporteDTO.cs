using System.ComponentModel.DataAnnotations;
using MaintenanceSuite.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace MaintenanceSuite.Web.DTOs;

public class CreateReporteDTO
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "El título debe tener entre {2} y {1} caracteres")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = null!;

    [Required(ErrorMessage = "La descripción es obligatoria")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre {2} y {1} caracteres")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "La gravedad es obligatoria")]
    [Display(Name = "Gravedad")]
    public GravedadReporte Gravedad { get; set; }

    [Display(Name = "Fotos")]
    public IFormFileCollection? Fotos { get; set; }
}