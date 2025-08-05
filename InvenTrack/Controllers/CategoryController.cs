using InvenTrack.Dto;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;

namespace InvenTrack.Controllers;

[Authorize]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IToastNotification _toastNotification;

    public CategoryController(ICategoryService categoryService, IToastNotification toastNotification)
    {
        _categoryService = categoryService;
        _toastNotification = toastNotification;
    }

    // GET
    public async Task<IActionResult> Index()
    {
        var category = await _categoryService.GetAllAsync(); 
        // Consider using async/await in production code
        return View(category);
    }
    public IActionResult Create()
    {
        return PartialView("_AddCategoryPartial", new CategoryVm());
    }
    [HttpPost]
    public async Task<IActionResult> Create(CategoryVm model)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("_AddCategoryPartial", model);
        }

        var dto = new CategoryDto
        {
            Name = model.Name,
            Description = model.Description
        };

        var category = await _categoryService.AddAsync(dto);
        if (category == null)
        {
            _toastNotification.AddErrorToastMessage("Failed to create category.");
        }
        else
        {
            _toastNotification.AddSuccessToastMessage("Category created successfully.");
        }
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> Edit(Guid id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
        {
            _toastNotification.AddErrorToastMessage("Category not found.");
            return RedirectToAction("Index");
        }
        var vm = new CategoryEditVm
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
            
        };
        return PartialView("_EditCategoryPartial", vm);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(CategoryEditVm model)
    {
        if (!ModelState.IsValid)
        {
            return PartialView("_EditCategoryPartial", model);
        }

        var dto = new CategoryDto
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            IsActive = model.IsActive
        };

        var category = await _categoryService.UpdateAsync(dto);
        if (category == null)
        {
            _toastNotification.AddErrorToastMessage("Failed to update category.");
        }
        else
        {
            _toastNotification.AddSuccessToastMessage("Category updated successfully.");
        }
        return RedirectToAction("Index");
    }
    
    public async Task<IActionResult> ConfirmDelete(Guid id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
        {
            _toastNotification.AddErrorToastMessage("Category not found.");
            return RedirectToAction("Index");
        }
        
        return PartialView("_ConfirmDeletePartial", category);
    }
    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
            {
                _toastNotification.AddErrorToastMessage("Category not found.");
                return RedirectToAction("Index");
            }

            var result = await _categoryService.DeleteAsync(id);
            if (result)
            {
                _toastNotification.AddSuccessToastMessage("Category deleted successfully.");
            }
            else
            {
                _toastNotification.AddErrorToastMessage("Failed to delete category.");
            }

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _toastNotification.AddErrorToastMessage($"An error occurred while deleting the category: {ex.Message}");
            return RedirectToAction("Index");
        }
    }
    
    
    
    
    
}