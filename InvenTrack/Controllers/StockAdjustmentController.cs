using InvenTrack.Dto;
using InvenTrack.Entity;

using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NToastNotify;

namespace InvenTrack.Controllers;

[Authorize]
public class StockAdjustmentController : Controller
{
    private readonly IStockMovementService _movementService;
    private readonly IToastNotification _toastNotification;
    private readonly IProductService _productService;
    private readonly IUnitService _unitService;
    private readonly IStockAdjustmentService _stockAdjustmentService;

    public StockAdjustmentController(IStockMovementService movementService, IToastNotification toastNotification, IUnitService unitService, IProductService productService, IStockAdjustmentService stockAdjustmentService)
    {
        _movementService = movementService;
        _toastNotification = toastNotification;
        _unitService = unitService;
        _productService = productService;
        _stockAdjustmentService = stockAdjustmentService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _stockAdjustmentService.GetAllAsync();
        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        try
        {
            var vm = new StockAdjustmentVm()
            {
                Products = await _productService.GetProductSelectListAsync(),
                Units = await _unitService.GetUnitSelectListAsync(),

                Date = DateOnly.FromDateTime(DateTime.Now)
            };
            var invoiceNumber = await _stockAdjustmentService.GetInvoiceNumberAsync();
            vm.InvoiceNumber = invoiceNumber;
            var products = await _productService.GetAllAsync(); // include Unit in this
            vm.ProductUnitMap = products.ToDictionary(
                p => p.Id.ToString(),
                p => p.Unit.Symbol // or p.Unit.FullName
            );
            
            return View(vm);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(StockAdjustmentVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var invoiceNumber = await _stockAdjustmentService.GetInvoiceNumberAsync();
                vm.InvoiceNumber = invoiceNumber;
                vm.Products = await _productService.GetProductSelectListAsync();
                vm.Units = await _unitService.GetUnitSelectListAsync();
                var products = await _productService.GetAllAsync(); // include Unit in this
                vm.ProductUnitMap = products.ToDictionary(
                    p => p.Id.ToString(),
                    p => p.Unit.Symbol // or p.Unit.FullName
                );
                vm.Date = DateOnly.FromDateTime(DateTime.Now);
                return View(vm);
            }
            
            var dto = new StockAdjustmentDto()
            {
                InvoiceNumber = vm.InvoiceNumber,
                Date = vm.Date,
                Amount = vm.Amount,
                Description = vm.Description,
                
            };
            var adjustment = await _stockAdjustmentService.AddAsync(dto);
            foreach (var item in vm.StockMovements)
            {
                var stockmovement = new StockMovementDto()
                {
                    InvoiceNumber = adjustment.InvoiceNumber.ToString(),
                    Date = adjustment.Date,
                    MovementType = MovementType.Adjustment,
                    Quantity = item.Quantity,
                    Rate = item.Rate,
                    ProductId = item.ProductId,
                    Stock = item.Stock,
                    TypeId = adjustment.Id,
                    
                    
                };
                await _movementService.AddAsync(stockmovement);
            }
            _toastNotification.AddSuccessToastMessage("Stock adjustment created successfully.");
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var vm = await _stockAdjustmentService.GetByIdAsync(id);
            if (vm==null)
            {
                _toastNotification.AddErrorToastMessage("Stock adjustment not found.");
                return RedirectToAction("Index");
            }
            var stockMovements =
                await _movementService.GetByInvoiceNo(vm.InvoiceNumber.ToString(), MovementType.Adjustment);

            var allProducts = await _productService.GetAllAsync();
            var productSelectLists = new List<SelectListItem[]>();
            foreach (var sm in stockMovements)
            {
                var list = allProducts.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name,
                    Selected = p.Id == sm.ProductId
                }).ToArray();

                productSelectLists.Add(list);
            }
            var stockAdjustmentEdit = new StockAdjustmentEditVm()
            {
                Id = vm.Id,
                InvoiceNumber = vm.InvoiceNumber.ToString(),
                Date = vm.Date,
                Amount = vm.Amount,
                StockMovements = stockMovements,
                ProductSelectLists = productSelectLists,
                Products = await _productService.GetProductSelectListAsync(),
                Description = vm.Description,
                
            };
            stockAdjustmentEdit.ProductUnitMap = allProducts.ToDictionary(p => p.Id.ToString(), p => p.Unit.Symbol);
            return View(stockAdjustmentEdit);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(StockAdjustmentEditVm vm)
    {
        try
        {
            if (!ModelState.IsValid) return View(vm);
            if (vm.StockMovements.Count==0)
            {
                _toastNotification.AddErrorToastMessage("At least one stock is required.");
                return View(vm);
            } 
            var adjustment = await _stockAdjustmentService.GetByIdAsync(vm.Id.Value);
            if (adjustment == null)
            {
                _toastNotification.AddErrorToastMessage("Adjustment stock not found.");
                return RedirectToAction("Index");
            }
            var dto = new StockAdjustmentDto()
            {
                Id = adjustment.Id,
                Date = vm.Date,
                Amount = vm.Amount,
                Description = vm.Description
            };
            
            var updatedAdjustment = await _stockAdjustmentService.UpdateAsync(dto);
            if (updatedAdjustment == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to update adjustment stock.");
                return RedirectToAction("Index");
            }
            var existingMovements =
                await _movementService.GetByInvoiceNo(updatedAdjustment.InvoiceNumber.ToString(), MovementType.Adjustment);
            foreach (var item in existingMovements)
            {
                if (vm.StockMovements.All(x => x.Id != item.Id))
                {
                    await _movementService.DeleteAsync(item.Id);
                }
                if( vm.StockMovements.Any(x => x.Id == item.Id))
                {
                    var sm = vm.StockMovements.First(x => x.Id == item.Id);
                    var stockMovementDto = new StockMovementDto
                    {
                        Id = item.Id,
                        ProductId = sm.ProductId,
                        Quantity = sm.Quantity,
                        Rate = sm.Rate,
                        InvoiceNumber = vm.InvoiceNumber,
                        Date = vm.Date,
                        MovementType = MovementType.Adjustment,
                        Stock = item.Stock,
                        TypeId = updatedAdjustment.Id
                    };
                    await _movementService.UpdateAsync(stockMovementDto);
                }
            }
            
            foreach (var item in vm.StockMovements)
            {
                if (existingMovements.All(x => x.Id != vm.Id) && item.Id == Guid.Empty) // New movement
                {
                    var stockMovementDto = new StockMovementDto
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Rate = item.Rate,
                        InvoiceNumber = vm.InvoiceNumber,
                        Date = vm.Date,
                        MovementType = MovementType.Adjustment,
                        Stock = item.Stock,
                        TypeId = updatedAdjustment.Id
                    };
                    await _movementService.AddAsync(stockMovementDto);
                }
               
            }
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }
    
    
    public async Task<IActionResult> ConfirmDelete(Guid id)
    {
        try
        {
            var adjustment = await _stockAdjustmentService.GetByIdAsync(id);
            if (adjustment == null)
            {
                _toastNotification.AddErrorToastMessage("adjustment stock not found.");
                return RedirectToAction("Index");
            }

            var stockMovements = await _movementService.GetByInvoiceNo
                (adjustment.InvoiceNumber.ToString(), MovementType.Adjustment);
            var vm = new StockAdjustmentVm()
            {
                Id = adjustment.Id,
                InvoiceNumber = adjustment.InvoiceNumber,
                Date = adjustment.Date,
                Amount = adjustment.Amount,
                StockMovementDtos = stockMovements,
            };
            return PartialView("_ConfirmDeletePartial", vm);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }

    }
    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var adjustment = await _stockAdjustmentService.GetByIdAsync(id);
            if (adjustment == null)
            {
                _toastNotification.AddErrorToastMessage("Adjustment stock not found.");
                return RedirectToAction("Index");
            }

            await _stockAdjustmentService.DeleteAsync(id);
            var stockMovements = await _movementService.GetByInvoiceNo(adjustment.InvoiceNumber.ToString(), MovementType.Adjustment);
            foreach (var item in stockMovements)
            {
                await _movementService.DeleteAsync(item.Id);
            }
            _toastNotification.AddSuccessToastMessage("Stock adjustment deleted successfully.");
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

}