using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.Models;

public class AlertaMantenimientoViewModel
{
    public int Id { get; set; }
    public string MototaxiPlaca { get; set; } = null!;
    public DateTime FechaProgramada { get; set; }
    public int DiasRestantes { get; set; }
    public TipoMantenimiento Tipo { get; set; }
}