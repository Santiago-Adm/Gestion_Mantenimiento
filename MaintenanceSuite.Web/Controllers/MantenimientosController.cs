using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Web.DTOs;
using MaintenanceSuite.Web.Models;
using AutoMapper;

namespace MaintenanceSuite.Web.Controllers;

[Authorize]
public class MantenimientosController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private const int PageSize = 10;

    public MantenimientosController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(int? page)
    {
        var mantenimientos = await _unitOfWork.Mantenimientos.GetAllWithDetailsAsync();
        var dtos = _mapper.Map<List<MantenimientoDTO>>(mantenimientos);
        
        int pageNumber = page ?? 1;
        var items = dtos
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        var viewModel = new PaginatedList<MantenimientoDTO>(
            items,
            dtos.Count,
            pageNumber,
            PageSize);

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var mantenimiento = await _unitOfWork.Mantenimientos.GetWithDetailsAsync(id);
        if (mantenimiento == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<MantenimientoDTO>(mantenimiento);
        return View(dto);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMantenimientoDTO dto)
    {
        if (ModelState.IsValid)
        {
            var mantenimiento = _mapper.Map<Domain.Entities.Mantenimiento>(dto);
            await _unitOfWork.Mantenimientos.AddAsync(mantenimiento);
            await _unitOfWork.CommitAsync();
            
            TempData["Success"] = "Mantenimiento creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        await LoadSelectLists();
        return View(dto);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var mantenimiento = await _unitOfWork.Mantenimientos.GetWithDetailsAsync(id);
        if (mantenimiento == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateMantenimientoDTO>(mantenimiento);
        await LoadSelectLists();
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateMantenimientoDTO dto)
    {
        if (id != dto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var mantenimiento = await _unitOfWork.Mantenimientos.GetByIdAsync(id);
                if (mantenimiento == null)
                {
                    return NotFound();
                }

                _mapper.Map(dto, mantenimiento);
                _unitOfWork.Mantenimientos.Update(mantenimiento);
                await _unitOfWork.CommitAsync();
                
                TempData["Success"] = "Mantenimiento actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                if (!await MantenimientoExists(id))
                {
                    return NotFound();
                }
                throw;
            }
        }

        await LoadSelectLists();
        return View(dto);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var mantenimiento = await _unitOfWork.Mantenimientos.GetWithDetailsAsync(id);
        if (mantenimiento == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<MantenimientoDTO>(mantenimiento);
        return View(dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var mantenimiento = await _unitOfWork.Mantenimientos.GetByIdAsync(id);
        if (mantenimiento == null)
        {
            return NotFound();
        }

        _unitOfWork.Mantenimientos.Remove(mantenimiento);
        await _unitOfWork.CommitAsync();
        
        TempData["Success"] = "Mantenimiento eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectLists()
    {
        var mototaxis = await _unitOfWork.Mototaxis.GetAllAsync();
        ViewBag.Mototaxis = new SelectList(mototaxis, "Id", "Placa");

        var tecnicos = await _unitOfWork.Tecnicos.GetAllAsync();
        ViewBag.Tecnicos = new SelectList(tecnicos, "Id", "NombreCompleto");

        var reportesPendientes = await _unitOfWork.Reportes.FindAsync(r => 
            r.Estado == Domain.Enums.EstadoReporte.Abierto || 
            r.Estado == Domain.Enums.EstadoReporte.EnProceso);
        ViewBag.Reportes = new SelectList(reportesPendientes, "Id", "Titulo");
    }

    private async Task<bool> MantenimientoExists(int id)
    {
        return await _unitOfWork.Mantenimientos.GetByIdAsync(id) != null;
    }
}