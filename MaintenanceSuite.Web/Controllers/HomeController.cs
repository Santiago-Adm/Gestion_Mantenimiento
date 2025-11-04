using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Web.Models;
using MaintenanceSuite.Domain.Enums;

namespace MaintenanceSuite.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var kpis = new DashboardViewModel
        {
            TotalMototaxis = await _unitOfWork.Mototaxis.CountAsync(),
            MantenimientosMesActual = await _unitOfWork.Mantenimientos.CountAsync(m => 
                m.FechaProgramada.Month == DateTime.Now.Month && 
                m.FechaProgramada.Year == DateTime.Now.Year),
            ReportesPendientes = await _unitOfWork.Reportes.CountAsync(r => 
                r.Estado == EstadoReporte.Abierto ||
                r.Estado == EstadoReporte.EnProceso),
            TecnicosDisponibles = await _unitOfWork.Tecnicos.CountAsync(t => t.Disponible)
        };

        // Datos para gráfico de mantenimientos por tipo
        var mantenimientos = await _unitOfWork.Mantenimientos.GetAllAsync();
        var mantenimientosPorTipo = mantenimientos
            .GroupBy(m => m.Tipo)
            .Select(g => new ChartDataItem
            {
                Label = g.Key == TipoMantenimiento.Preventivo ? "Preventivo" : "Correctivo",
                Value = g.Count(),
                Color = g.Key == TipoMantenimiento.Preventivo ? 
                    "rgba(45, 206, 137, 0.8)" : // Verde para preventivo
                    "rgba(251, 99, 64, 0.8)"    // Naranja para correctivo
            })
            .ToList();

        // Si no hay datos, agregar valores por defecto
        if (!mantenimientosPorTipo.Any(m => m.Label == "Preventivo"))
        {
            mantenimientosPorTipo.Add(new ChartDataItem
            {
                Label = "Preventivo",
                Value = 0,
                Color = "rgba(45, 206, 137, 0.8)"
            });
        }
        if (!mantenimientosPorTipo.Any(m => m.Label == "Correctivo"))
        {
            mantenimientosPorTipo.Add(new ChartDataItem
            {
                Label = "Correctivo",
                Value = 0,
                Color = "rgba(251, 99, 64, 0.8)"
            });
        }

        kpis.MantenimientosPorTipo = mantenimientosPorTipo;

        // Datos para gráfico de reportes por gravedad
        var reportes = await _unitOfWork.Reportes.GetAllAsync();
        var reportesPorGravedad = Enum.GetValues<GravedadReporte>()
            .Select(g => new ChartDataItem
            {
                Label = g.ToString(),
                Value = reportes.Count(r => r.Gravedad == g),
                Color = g switch
                {
                    GravedadReporte.Baja => "rgba(45, 206, 137, 0.8)",     // Verde
                    GravedadReporte.Media => "rgba(251, 177, 64, 0.8)",    // Amarillo
                    GravedadReporte.Alta => "rgba(251, 99, 64, 0.8)",      // Naranja
                    GravedadReporte.Critica => "rgba(94, 114, 228, 0.8)",  // Azul
                    _ => "rgba(130, 94, 228, 0.8)"                         // Morado
                }
            })
            .OrderBy(r => (int)(GravedadReporte)Enum.Parse(typeof(GravedadReporte), r.Label))
            .ToList();

        kpis.ReportesPorGravedad = reportesPorGravedad;

        return View(kpis);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}