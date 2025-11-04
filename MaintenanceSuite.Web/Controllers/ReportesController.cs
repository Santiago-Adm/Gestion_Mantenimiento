using AutoMapper;
using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Enums;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Web.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using X.PagedList;

namespace MaintenanceSuite.Web.Controllers;

[Authorize(Roles = "Administrador,Supervisor")]
public class ReportesController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private const int PageSize = 9; // Para mostrar 3x3 cards

    public ReportesController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(List<GravedadReporte>? gravedades, List<EstadoReporte>? estados, int? page)
    {
        var reportesData = await _unitOfWork.Reportes.GetAllWithDetailsAsync();
        var query = reportesData.AsQueryable();

        if (gravedades != null && gravedades.Any())
        {
            query = query.Where(r => gravedades.Contains(r.Gravedad));
        }

        if (estados != null && estados.Any())
        {
            query = query.Where(r => estados.Contains(r.Estado));
        }

        var reportes = query.OrderByDescending(r => r.FechaReporte).ToList();
        var dtos = _mapper.Map<List<ReporteDTO>>(reportes);

        int pageNumber = page ?? 1;
        var pagedList = new PagedList<ReporteDTO>(dtos, pageNumber, PageSize);

        ViewBag.SelectedGravedades = gravedades ?? new List<GravedadReporte>();
        ViewBag.SelectedEstados = estados ?? new List<EstadoReporte>();
        ViewBag.Gravedades = new MultiSelectList(Enum.GetValues<GravedadReporte>());
        ViewBag.Estados = new MultiSelectList(Enum.GetValues<EstadoReporte>());

        return View(pagedList);
    }

    public async Task<IActionResult> Details(int id)
    {
        var reporte = await _unitOfWork.Reportes.GetWithDetailsAsync(id);
        if (reporte == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<ReporteDTO>(reporte);
        return View(dto);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var reporte = await _unitOfWork.Reportes.GetWithDetailsAsync(id);
        if (reporte == null)
        {
            return NotFound();
        }

        var dto = new UpdateReporteDTO
        {
            Id = reporte.Id,
            Estado = reporte.Estado,
            TecnicoAsignadoId = reporte.TecnicoAsignadoId
        };

        await LoadTecnicosDisponibles();
        ViewBag.Estados = new SelectList(Enum.GetValues<EstadoReporte>());
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateReporteDTO dto)
    {
        if (id != dto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var reporte = await _unitOfWork.Reportes.GetWithDetailsAsync(id);
            if (reporte == null)
            {
                return NotFound();
            }

            // Si se está asignando un técnico, verificar que esté disponible
            if (dto.TecnicoAsignadoId.HasValue && dto.TecnicoAsignadoId != reporte.TecnicoAsignadoId)
            {
                var tecnico = await _unitOfWork.Tecnicos.GetByIdAsync(dto.TecnicoAsignadoId.Value);
                if (tecnico == null || !tecnico.Disponible)
                {
                    ModelState.AddModelError("TecnicoAsignadoId", "El técnico seleccionado no está disponible");
                    await LoadTecnicosDisponibles();
                    ViewBag.Estados = new SelectList(Enum.GetValues<EstadoReporte>());
                    return View(dto);
                }
            }

            _mapper.Map(dto, reporte);
            _unitOfWork.Reportes.Update(reporte);
            await _unitOfWork.CommitAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadTecnicosDisponibles();
        ViewBag.Estados = new SelectList(Enum.GetValues<EstadoReporte>());
        return View(dto);
    }

    [HttpGet]
    public async Task<IActionResult> GetTecnicosDisponibles()
    {
        var tecnicos = await _unitOfWork.Tecnicos.FindAsync(t => t.Disponible);
        return Json(new SelectList(tecnicos, "Id", "NombreCompleto"));
    }

    private async Task LoadTecnicosDisponibles()
    {
        var tecnicos = await _unitOfWork.Tecnicos.FindAsync(t => t.Disponible);
        ViewBag.Tecnicos = new SelectList(tecnicos, "Id", "NombreCompleto");
    }
}