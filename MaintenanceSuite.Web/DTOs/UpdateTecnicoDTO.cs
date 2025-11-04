using System.ComponentModel.DataAnnotations;

namespace MaintenanceSuite.Web.DTOs;

public class UpdateTecnicoDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El DNI es obligatorio")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "El DNI debe tener exactamente 8 dígitos")]
    [RegularExpression("^[0-9]*$", ErrorMessage = "El DNI debe contener solo números")]
    [Display(Name = "DNI")]
    public string DNI { get; set; } = null!;

    [Required(ErrorMessage = "El nombre completo es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre {2} y {1} caracteres")]
    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = null!;

    [Required(ErrorMessage = "La especialidad es obligatoria")]
    [Display(Name = "Especialidad")]
    public string Especialidad { get; set; } = null!;

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [RegularExpression(@"^\d{9}$", ErrorMessage = "El teléfono debe tener 9 dígitos")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = null!;

    [Display(Name = "Disponible")]
    public bool Disponible { get; set; }
}