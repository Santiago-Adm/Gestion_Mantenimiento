using AutoMapper;
using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Web.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using X.PagedList;

namespace MaintenanceSuite.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class TecnicosController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private const int PageSize = 10;

    private static readonly List<string> Especialidades = new()
    {
        "Mecánica",
        "Electricidad",
        "General"
    };

    public TecnicosController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(string especialidad, bool? disponible, int? page)
    {
        var tecnicosData = await _unitOfWork.Tecnicos.GetAllWithDetailsAsync();
        var query = tecnicosData.AsQueryable();

        if (!string.IsNullOrWhiteSpace(especialidad))
        {
            query = query.Where(t => t.Especialidad == especialidad);
        }

        if (disponible.HasValue)
        {
            query = query.Where(t => t.Disponible == disponible.Value);
        }

        var tecnicos = query.OrderBy(t => t.NombreCompleto).ToList();
        var dtos = _mapper.Map<List<TecnicoDTO>>(tecnicos);

        int pageNumber = page ?? 1;
        var pagedList = new PagedList<TecnicoDTO>(dtos, pageNumber, PageSize);

        ViewBag.Especialidades = new SelectList(Especialidades);
        ViewBag.SelectedEspecialidad = especialidad;
        ViewBag.SelectedDisponible = disponible;

        return View(pagedList);
    }

    public async Task<IActionResult> Details(int id)
    {
        var tecnico = await _unitOfWork.Tecnicos.GetWithDetailsAsync(id);
        if (tecnico == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<TecnicoDTO>(tecnico);
        return View(dto);
    }

    public IActionResult Create()
    {
        ViewBag.Especialidades = new SelectList(Especialidades);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTecnicoDTO dto)
    {
        if (ModelState.IsValid)
        {
            var existingTecnico = await _unitOfWork.Tecnicos.FirstOrDefaultAsync(t => t.DNI == dto.DNI);
            if (existingTecnico != null)
            {
                ModelState.AddModelError("DNI", "Ya existe un técnico con este DNI");
                ViewBag.Especialidades = new SelectList(Especialidades);
                return View(dto);
            }

            var tecnico = _mapper.Map<Tecnico>(dto);
            await _unitOfWork.Tecnicos.AddAsync(tecnico);
            await _unitOfWork.CommitAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Especialidades = new SelectList(Especialidades);
        return View(dto);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var tecnico = await _unitOfWork.Tecnicos.GetByIdAsync(id);
        if (tecnico == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateTecnicoDTO>(tecnico);
        ViewBag.Especialidades = new SelectList(Especialidades);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateTecnicoDTO dto)
    {
        if (id != dto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingTecnico = await _unitOfWork.Tecnicos.FirstOrDefaultAsync(t => t.DNI == dto.DNI && t.Id != id);
            if (existingTecnico != null)
            {
                ModelState.AddModelError("DNI", "Ya existe un técnico con este DNI");
                ViewBag.Especialidades = new SelectList(Especialidades);
                return View(dto);
            }

            try
            {
                var tecnico = await _unitOfWork.Tecnicos.GetByIdAsync(id);
                if (tecnico == null)
                {
                    return NotFound();
                }

                _mapper.Map(dto, tecnico);
                _unitOfWork.Tecnicos.Update(tecnico);
                await _unitOfWork.CommitAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                if (!await TecnicoExists(id))
                {
                    return NotFound();
                }
                throw;
            }
        }

        ViewBag.Especialidades = new SelectList(Especialidades);
        return View(dto);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var tecnico = await _unitOfWork.Tecnicos.GetWithDetailsAsync(id);
        if (tecnico == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<TecnicoDTO>(tecnico);
        return View(dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tecnico = await _unitOfWork.Tecnicos.GetWithDetailsAsync(id);
        if (tecnico == null)
        {
            return NotFound();
        }

        if (tecnico.Mantenimientos.Any() || tecnico.ReportesAsignados.Any())
        {
            TempData["ErrorMessage"] = "No se puede eliminar el técnico porque tiene mantenimientos o reportes asignados.";
            return RedirectToAction(nameof(Index));
        }

        _unitOfWork.Tecnicos.Remove(tecnico);
        await _unitOfWork.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> TecnicoExists(int id)
    {
        var tecnico = await _unitOfWork.Tecnicos.GetByIdAsync(id);
        return tecnico != null;
    }
}