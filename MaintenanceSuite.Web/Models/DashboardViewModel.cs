namespace MaintenanceSuite.Web.Models;

public class DashboardViewModel
{
    public int TotalMototaxis { get; set; }
    public int MantenimientosMesActual { get; set; }
    public int ReportesPendientes { get; set; }
    public int TecnicosDisponibles { get; set; }
    public List<ChartDataItem> MantenimientosPorTipo { get; set; } = new();
    public List<ChartDataItem> ReportesPorGravedad { get; set; } = new();
}

public class ChartDataItem
{
    public string Label { get; set; } = null!;
    public int Value { get; set; }
    public string Color { get; set; } = null!;
}