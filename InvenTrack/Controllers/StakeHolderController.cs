using InvenTrack.Dto;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;

namespace InvenTrack.Controllers;

[Authorize]
public class StakeHolderController : Controller
{
    private readonly IStakeHolderService _stakeHolderService;
    private readonly IToastNotification _toastNotification;

    public StakeHolderController(IStakeHolderService stakeHolderService, IToastNotification toastNotification)
    {
        _stakeHolderService = stakeHolderService;
        _toastNotification = toastNotification;
    }

    public async Task<IActionResult> Index()
    {
        var stakeholders = await _stakeHolderService.GetAllAsync(); // Consider using async/await in production code
        return View(stakeholders);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return PartialView("_AddStakeHolderPartial");
    }

    [HttpPost]
    public async Task<IActionResult> Create(StakeHolderVm model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _toastNotification.AddErrorToastMessage("Please correct the errors in the form.");
                return PartialView("_AddStakeHolderPartial", model);
            }

            var dto = new StakeHolderDto
            {
                Name = model.Name,
                VatNo = model.VatNo,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Type = model.Type,
                IsActive = model.IsActive
            };
            var stakeholder = await _stakeHolderService.AddAsync(dto);
            if (stakeholder == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to create stakeholder.");
            }
            else
            {
                _toastNotification.AddSuccessToastMessage("Stakeholder created successfully.");
            }

            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var stakeholder = await _stakeHolderService.GetByIdAsync(id);
            if (stakeholder == null)
            {
                _toastNotification.AddErrorToastMessage("Stakeholder not found.");
                return RedirectToAction("Index");
            }

            var vm = new StakeHolderEditVm
            {
                Id = stakeholder.Id,
                Name = stakeholder.Name,
                VatNo = stakeholder.VatNo,
                Address = stakeholder.Address,
                PhoneNumber = stakeholder.PhoneNumber,
                Email = stakeholder.Email,
                Type = stakeholder.Type,
                IsActive = stakeholder.IsActive
            };
            return PartialView("_EditStakeHolderPartial", vm);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(StakeHolderEditVm model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _toastNotification.AddErrorToastMessage("Please correct the errors in the form.");
                return PartialView("_EditStakeHolderPartial", model);
            }

            var dto = new StakeHolderDto
            {
                Id = model.Id,
                Name = model.Name,
                VatNo = model.VatNo,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Type = model.Type,
                IsActive = model.IsActive
            };
            var stakeholder = await _stakeHolderService.UpdateAsync(dto);
            if (stakeholder == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to update stakeholder.");
            }
            else
            {
                _toastNotification.AddSuccessToastMessage("Stakeholder updated successfully.");
            }
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }
}