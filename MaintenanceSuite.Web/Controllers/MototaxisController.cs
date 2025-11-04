using AutoMapper;
using MaintenanceSuite.Domain.Entities;
using MaintenanceSuite.Domain.Interfaces;
using MaintenanceSuite.Web.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using X.PagedList;

namespace MaintenanceSuite.Web.Controllers;

[Authorize]
public class MototaxisController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private const int PageSize = 10;

    public MototaxisController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(string searchPlaca, string searchMarca, int? page)
    {
        var mototaxisData = await _unitOfWork.Mototaxis.GetAllWithDetailsAsync();
        var query = mototaxisData.AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(searchPlaca))
        {
            query = query.Where(m => m.Placa.Contains(searchPlaca, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(searchMarca))
        {
            query = query.Where(m => m.Marca.Contains(searchMarca, StringComparison.OrdinalIgnoreCase));
        }

        var mototaxis = query.OrderByDescending(m => m.FechaRegistro).ToList();
        var dtos = _mapper.Map<List<MototaxiDTO>>(mototaxis);
        
        int pageNumber = page ?? 1;
        var pagedList = new PagedList<MototaxiDTO>(dtos, pageNumber, PageSize);

        ViewBag.SearchPlaca = searchPlaca;
        ViewBag.SearchMarca = searchMarca;
        
        return View(pagedList);
    }

    public async Task<IActionResult> Details(int id)
    {
        var mototaxi = await _unitOfWork.Mototaxis.GetWithDetailsAsync(id);
        if (mototaxi == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<MototaxiDTO>(mototaxi);
        return View(dto);
    }

    public async Task<IActionResult> Create()
    {
        await LoadPropietariosSelectList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMototaxiDTO dto)
    {
        if (ModelState.IsValid)
        {
            var existingMototaxi = await _unitOfWork.Mototaxis.FirstOrDefaultAsync(m => m.Placa == dto.Placa);
            if (existingMototaxi != null)
            {
                ModelState.AddModelError("Placa", "Ya existe una mototaxi con esta placa");
                await LoadPropietariosSelectList();
                return View(dto);
            }

            var mototaxi = _mapper.Map<Mototaxi>(dto);
            await _unitOfWork.Mototaxis.AddAsync(mototaxi);
            await _unitOfWork.CommitAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadPropietariosSelectList();
        return View(dto);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var mototaxi = await _unitOfWork.Mototaxis.GetByIdAsync(id);
        if (mototaxi == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateMototaxiDTO>(mototaxi);
        await LoadPropietariosSelectList();
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateMototaxiDTO dto)
    {
        if (id != dto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingMototaxi = await _unitOfWork.Mototaxis.FirstOrDefaultAsync(m => m.Placa == dto.Placa && m.Id != id);
            if (existingMototaxi != null)
            {
                ModelState.AddModelError("Placa", "Ya existe una mototaxi con esta placa");
                await LoadPropietariosSelectList();
                return View(dto);
            }

            try
            {
                var mototaxi = await _unitOfWork.Mototaxis.GetByIdAsync(id);
                if (mototaxi == null)
                {
                    return NotFound();
                }

                _mapper.Map(dto, mototaxi);
                _unitOfWork.Mototaxis.Update(mototaxi);
                await _unitOfWork.CommitAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                if (!await MototaxiExists(id))
                {
                    return NotFound();
                }
                throw;
            }
        }

        await LoadPropietariosSelectList();
        return View(dto);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var mototaxi = await _unitOfWork.Mototaxis.GetWithDetailsAsync(id);
        if (mototaxi == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<MototaxiDTO>(mototaxi);
        return View(dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var mototaxi = await _unitOfWork.Mototaxis.GetByIdAsync(id);
        if (mototaxi == null)
        {
            return NotFound();
        }

        _unitOfWork.Mototaxis.Remove(mototaxi);
        await _unitOfWork.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadPropietariosSelectList()
    {
        var propietarios = await _unitOfWork.Propietarios.GetAllAsync();
        ViewBag.Propietarios = new SelectList(propietarios, "Id", "NombreCompleto");
    }

    private async Task<bool> MototaxiExists(int id)
    {
        var mototaxi = await _unitOfWork.Mototaxis.GetByIdAsync(id);
        return mototaxi != null;
    }
}