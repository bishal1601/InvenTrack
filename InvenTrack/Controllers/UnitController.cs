using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;

namespace InvenTrack.Controllers;
[Authorize]
public class UnitController : Controller
{
    private readonly IUnitService _unitService;
    private readonly IToastNotification _toastNotification;

    public UnitController(IUnitService unitService, IToastNotification toastNotification)
    {
        _unitService = unitService;
        _toastNotification = toastNotification;
    }

    // GET
    public async Task<IActionResult> Index()
    {
        var units = await _unitService.GetAllAsync(); 
        // Consider using async/await in production code
        return View(units);
    }
    
    public IActionResult Create()
    {
        return PartialView("_AddUnitPartial", new UnitVm());
    }
    [HttpPost]
    public async Task<IActionResult> Create(UnitVm model)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("_AddUnitPartial", model);
        }

        var dto = new UnitDto
        {
            Name = model.Name,
            Symbol = model.Symbol,
            Description = model.Description
        };

        var unit = await _unitService.AddAsync(dto);
        if (unit == null)
        {
            _toastNotification.AddErrorToastMessage("Failed to create unit.");
        }
        else
        {
            _toastNotification.AddSuccessToastMessage("Unit created successfully.");
        }
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Edit(Guid id)
    {
        var unit = await _unitService.GetByIdAsync(id);
        if (unit == null)
        {
            _toastNotification.AddErrorToastMessage("Unit not found.");
            return RedirectToAction("Index");
        }

        var vm = new UnitEditVm()
        {
            Id = unit.Id,
            Name = unit.Name,
            Symbol = unit.Symbol,
            Description = unit.Description,
            IsActive = unit.IsActive
            
        };

        return PartialView("_EditUnitPartial", vm);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(UnitEditVm model)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("_EditUnitPartial", model);
        }
        var dto = new UnitDto
        {
            Id = model.Id,
            Name = model.Name,
            Symbol = model.Symbol,
            Description = model.Description,
            IsActive = model.IsActive
        };

        // Assuming you have a method to update the unit in your service
        var unit= await _unitService.UpdateAsync(dto);
        _toastNotification.AddSuccessToastMessage("Unit updated successfully.");
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> ConfirmDelete(Guid id)
    {
        var unit = await _unitService.GetByIdAsync(id);
        if (unit == null)
        {
            _toastNotification.AddErrorToastMessage("Unit not found.");
            return RedirectToAction("Index");
        }
        
        return PartialView("_ConfirmDeletePartial", unit);
    }
    [HttpPost]
    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var unit = await _unitService.GetByIdAsync(id);
            if (unit == null)
            {
                _toastNotification.AddErrorToastMessage("Unit not found.");
                return RedirectToAction("Index");
            }

            var result = await _unitService.DeleteAsync(id);
            if (result)
            {
                _toastNotification.AddSuccessToastMessage("Unit deleted successfully.");
            }
            else
            {
                _toastNotification.AddErrorToastMessage("Failed to delete unit.");
            }

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _toastNotification.AddErrorToastMessage($"An error occurred while deleting the unit: {ex.Message}");
            return RedirectToAction("Index");
        }
    }
}