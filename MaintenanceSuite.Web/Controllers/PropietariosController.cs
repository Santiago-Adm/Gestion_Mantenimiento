using AutoMapper;
using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Web.DTOs;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;

namespace MaintenanceSuite.Web.Controllers;

public class PropietariosController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private const int PageSize = 10;

    public PropietariosController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(string searchDNI, string searchNombre, int? page)
    {
        var propietariosData = await _unitOfWork.Propietarios.GetAllWithDetailsAsync();
        var query = propietariosData.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchDNI))
        {
            query = query.Where(p => p.DNI.Contains(searchDNI));
        }

        if (!string.IsNullOrWhiteSpace(searchNombre))
        {
            query = query.Where(p => p.NombreCompleto.Contains(searchNombre, StringComparison.OrdinalIgnoreCase));
        }

        var propietarios = query.OrderBy(p => p.NombreCompleto).ToList();
        var dtos = _mapper.Map<List<PropietarioDTO>>(propietarios);

        int pageNumber = page ?? 1;
        var pagedList = new PagedList<PropietarioDTO>(dtos, pageNumber, PageSize);

        ViewBag.SearchDNI = searchDNI;
        ViewBag.SearchNombre = searchNombre;

        return View(pagedList);
    }

    public async Task<IActionResult> Details(int id)
    {
        var propietario = await _unitOfWork.Propietarios.GetWithDetailsAsync(id);
        if (propietario == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<PropietarioDTO>(propietario);
        return View(dto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePropietarioDTO dto)
    {
        if (ModelState.IsValid)
        {
            var existingPropietario = await _unitOfWork.Propietarios.FirstOrDefaultAsync(p => p.DNI == dto.DNI);
            if (existingPropietario != null)
            {
                ModelState.AddModelError("DNI", "Ya existe un propietario con este DNI");
                return View(dto);
            }

            var propietario = _mapper.Map<Propietario>(dto);
            await _unitOfWork.Propietarios.AddAsync(propietario);
            await _unitOfWork.CommitAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(dto);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var propietario = await _unitOfWork.Propietarios.GetByIdAsync(id);
        if (propietario == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdatePropietarioDTO>(propietario);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdatePropietarioDTO dto)
    {
        if (id != dto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingPropietario = await _unitOfWork.Propietarios.FirstOrDefaultAsync(p => p.DNI == dto.DNI && p.Id != id);
            if (existingPropietario != null)
            {
                ModelState.AddModelError("DNI", "Ya existe un propietario con este DNI");
                return View(dto);
            }

            try
            {
                var propietario = await _unitOfWork.Propietarios.GetByIdAsync(id);
                if (propietario == null)
                {
                    return NotFound();
                }

                _mapper.Map(dto, propietario);
                _unitOfWork.Propietarios.Update(propietario);
                await _unitOfWork.CommitAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                if (!await PropietarioExists(id))
                {
                    return NotFound();
                }
                throw;
            }
        }

        return View(dto);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var propietario = await _unitOfWork.Propietarios.GetWithDetailsAsync(id);
        if (propietario == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<PropietarioDTO>(propietario);
        return View(dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var propietario = await _unitOfWork.Propietarios.GetWithDetailsAsync(id);
        if (propietario == null)
        {
            return NotFound();
        }

        if (propietario.Mototaxis.Any())
        {
            TempData["ErrorMessage"] = "No se puede eliminar el propietario porque tiene mototaxis registradas.";
            return RedirectToAction(nameof(Index));
        }

        _unitOfWork.Propietarios.Remove(propietario);
        await _unitOfWork.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> PropietarioExists(int id)
    {
        var propietario = await _unitOfWork.Propietarios.GetByIdAsync(id);
        return propietario != null;
    }
}