using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSuite.Web.ViewComponents;

public class AlertasMantenimientoViewComponent : ViewComponent
{
    private readonly IUnitOfWork _unitOfWork;

    public AlertasMantenimientoViewComponent(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var mantenimientos = await _unitOfWork.Mantenimientos.GetAllWithDetailsAsync(
            m => m.Estado == Domain.Enums.EstadoMantenimiento.Programado &&
                 m.FechaProgramada.Date <= DateTime.Today.AddDays(7));

        var alertas = mantenimientos
            .Where(m => m.Mototaxi != null) // Asegurarse de que hay una mototaxi asociada
            .Select(m => new AlertaMantenimientoViewModel
            {
                Id = m.Id,
                MototaxiPlaca = m.Mototaxi?.Placa ?? "Sin Placa",
                FechaProgramada = m.FechaProgramada,
                DiasRestantes = (m.FechaProgramada.Date - DateTime.Today).Days,
                Tipo = m.Tipo
            })
            .OrderBy(a => a.FechaProgramada)
            .ToList();

        return View(alertas);
    }
}