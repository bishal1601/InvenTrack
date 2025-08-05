using InvenTrack.Dto;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;

namespace InvenTrack.Controllers;

[Authorize]
public class ProductController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IUnitService _unitService;
    private readonly IProductService _productServcice;
    private readonly IToastNotification _toastNotification;

    public ProductController(ICategoryService categoryService, IUnitService unitService, IProductService productServcice, IToastNotification toastNotification)
    {
        _categoryService = categoryService;
        _unitService = unitService;
        _productServcice = productServcice;
        _toastNotification = toastNotification;
    }

    public async Task<IActionResult> Index()
    {
        var products =await _productServcice.GetAllAsync(); // Consider using async/await in production code
        return View(products);
    }
    public async Task<IActionResult> Create()
    {
        try
        {
            var vm = new ProductVm
            {
                Categories = await _categoryService.GetCategorySelectListAsync(),
                Units = await _unitService.GetUnitSelectListAsync()
            };
            return PartialView("_AddProductPartial", vm);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return BadRequest(e.Message);
        }
        
    }
    [HttpPost]
    public async Task<IActionResult> Create(ProductVm model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _categoryService.GetCategorySelectListAsync();
            model.Units = await _unitService.GetUnitSelectListAsync();
            return PartialView("_AddProductPartial", model);
        }

        var dto = new ProductDto
        {
            Name = model.Name,
            Description = model.Description,
            CategoryId = model.CategoryId,
            CostPrice = model.CostPrice,
            UnitId = model.UnitId,
            Code = model.Code,
            
        };

        var product = await _productServcice.AddAsync(dto);
        if (product == null)
        {
            _toastNotification.AddErrorToastMessage("Failed to create product.");
        }
        else
        {
            _toastNotification.AddSuccessToastMessage("Product created successfully.");
        }
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
        var product = await _productServcice.GetByIdAsync(id);
        if (product == null)
        {
            _toastNotification.AddErrorToastMessage("Product not found.");
            return RedirectToAction("Index");
        }
        
        var vm = new ProductEditVm
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            CategoryId = product.CategoryId,
            CostPrice = product.CostPrice,
            UnitId = product.UnitId,
            Code = product.Code,
            IsActive = product.IsActive,
            Categories = await _categoryService.GetCategorySelectListAsync(),
            Units = await _unitService.GetUnitSelectListAsync()
        };
        
        return PartialView("_EditProductPartial", vm);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return BadRequest(e.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Edit(ProductEditVm model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _categoryService.GetCategorySelectListAsync();
            model.Units = await _unitService.GetUnitSelectListAsync();
            return PartialView("_EditProductPartial", model);
        }

        var dto = new ProductDto
        {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description,
            CostPrice = model.CostPrice,
            CategoryId = model.CategoryId,
            UnitId = model.UnitId,
            Code = model.Code,
            IsActive = model.IsActive
        };

        var product = await _productServcice.UpdateAsync(dto);
        if (product == null)
        {
            _toastNotification.AddErrorToastMessage("Failed to update product.");
        }
        else
        {
            _toastNotification.AddSuccessToastMessage("Product updated successfully.");
        }
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> ConfirmDelete(Guid id)
    {
        try
        {
            var product = await _productServcice.GetByIdAsync(id);
            if (product == null)
            {
                _toastNotification.AddErrorToastMessage("Product not found.");
                return RedirectToAction("Index");
            }
            
            return PartialView("_DeleteProductPartial", product);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return BadRequest(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var product = await _productServcice.GetByIdAsync(id);
            if (product == null)
            {
                _toastNotification.AddErrorToastMessage("Product not found.");
                return RedirectToAction("Index");
            }

            var result = await _productServcice.DeleteAsync(id);
            if (result)
            {
                _toastNotification.AddSuccessToastMessage("Product deleted successfully.");
            }
            else
            {
                _toastNotification.AddErrorToastMessage("Failed to delete product.");
            }

            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return BadRequest(e.Message);
        }
    }
}