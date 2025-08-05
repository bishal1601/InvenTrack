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
public class DamageController : Controller
{
    private readonly IStockMovementService _movementService;
    private readonly IToastNotification _toastNotification;
    private readonly IProductService _productService;
    private readonly IUnitService _unitService;
    private readonly IDamageService _damageService;

    public DamageController(IStockMovementService movementService, IToastNotification toastNotification, IProductService productService, IUnitService unitService, IDamageService damageService)
    {
        _movementService = movementService;
        _toastNotification = toastNotification;
        _productService = productService;
        _unitService = unitService;
        _damageService = damageService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _damageService.GetAllAsync();
        return View(vm);
    }
    
    public async Task<IActionResult> Create()
    {
        try
        {
            var vm = new DamageVm()
            {
                Products = await _productService.GetProductSelectListAsync(),
                Units = await _unitService.GetUnitSelectListAsync(),

                Date = DateOnly.FromDateTime(DateTime.Now)
            };
            var invoiceNumber = await _damageService.GetInvoiceNumberAsync();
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
    public async Task<IActionResult> Create(DamageVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var invoiceNumber = await _damageService.GetInvoiceNumberAsync();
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
            
            var dto = new DamageDto()
            {
                InvoiceNumber = vm.InvoiceNumber,
                Date = vm.Date,
                Amount = vm.Amount,
                Description = vm.Description,
                
            };
            var damage = await _damageService.AddAsync(dto);
            foreach (var item in vm.StockMovements)
            {
                var stockmovement = new StockMovementDto()
                {
                    InvoiceNumber = damage.InvoiceNumber.ToString(),
                    Date = damage.Date,
                    MovementType = MovementType.Damage,
                    Quantity = item.Quantity,
                    Rate = item.Rate,
                    ProductId = item.ProductId,
                    Stock = Stock.Out,
                    TypeId = damage.Id,
                };
                await _movementService.AddAsync(stockmovement);
            }
            _toastNotification.AddSuccessToastMessage("Stock damage created successfully.");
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
            var vm = await _damageService.GetByIdAsync(id);
            if (vm==null)
            {
                _toastNotification.AddErrorToastMessage("Damage Stock not found.");
                return RedirectToAction("Index");
            }
            var stockMovements =
                await _movementService.GetByInvoiceNo(vm.InvoiceNumber.ToString(), MovementType.Damage);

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
            var damageEdit = new DamageEditVm()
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
            damageEdit.ProductUnitMap = allProducts.ToDictionary(p => p.Id.ToString(), p => p.Unit.Symbol);
            return View(damageEdit);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(DamageEditVm vm)
    {
        try
        {
            if (!ModelState.IsValid) return View(vm);
            if (vm.StockMovements.Count==0)
            {
                _toastNotification.AddErrorToastMessage("At least one stock is required.");
                return View(vm);
            } 
            var damage = await _damageService.GetByIdAsync(vm.Id.Value);
            if (damage == null)
            {
                _toastNotification.AddErrorToastMessage("Damage stock not found.");
                return RedirectToAction("Index");
            }
            var dto = new DamageDto()
            {
                Id = damage.Id,
                Date = vm.Date,
                Amount = vm.Amount,
                Description = vm.Description
            };
            
            var updatedDamage = await _damageService.UpdateAsync(dto);
            if (updatedDamage == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to update Damage stock.");
                return RedirectToAction("Index");
            }
            var existingMovements =
                await _movementService.GetByInvoiceNo(updatedDamage.InvoiceNumber.ToString(), MovementType.Damage);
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
                        MovementType = MovementType.Damage,
                        Stock = Stock.Out,
                        TypeId = updatedDamage.Id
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
                        MovementType = MovementType.Damage,
                        Stock = item.Stock,
                        TypeId = updatedDamage.Id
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
            var damage = await _damageService.GetByIdAsync(id);
            if (damage == null)
            {
                _toastNotification.AddErrorToastMessage("Damage stock not found.");
                return RedirectToAction("Index");
            }

            var stockMovements = await _movementService.GetByInvoiceNo
                (damage.InvoiceNumber.ToString(), MovementType.Damage);
            var vm = new DamageEditVm()
            {
                Id = damage.Id,
                InvoiceNumber = damage.InvoiceNumber.ToString(),
                Date = damage.Date,
                Amount = damage.Amount,
                Description = damage.Description,
                StockMovements = stockMovements,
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
            var damage = await _damageService.GetByIdAsync(id);
            if (damage == null)
            {
                _toastNotification.AddErrorToastMessage("Damage stock not found.");
                return RedirectToAction("Index");
            }

            await _damageService.DeleteAsync(id);
            var stockMovements = await _movementService.GetByInvoiceNo(damage.InvoiceNumber.ToString(), MovementType.Damage);
            foreach (var item in stockMovements)
            {
                await _movementService.DeleteAsync(item.Id);
            }
            _toastNotification.AddSuccessToastMessage("Stock Damage deleted successfully.");
            return RedirectToAction("Index");
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }
    
    
}