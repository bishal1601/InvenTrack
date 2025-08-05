using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NToastNotify;

namespace InvenTrack.Controllers;

public class PurchaseController : Controller
{
    private readonly IStockMovementService _movementService;
    private readonly IToastNotification _toastNotification;
    private readonly IProductService _productService;
    private readonly IUnitService _unitService;
    private readonly IPurchaseService _purchaseService;
    private readonly IStakeHolderService _stakeHolderService;

    public PurchaseController(
        IStockMovementService movementService,
        IToastNotification toastNotification, 
        IProductService productService,
        IUnitService unitService, IPurchaseService purchaseService, 
        IStakeHolderService stakeHolderService
        )
    {
        _movementService = movementService;
        _toastNotification = toastNotification;
        _productService = productService;
        _unitService = unitService;
        _purchaseService = purchaseService;
        _stakeHolderService = stakeHolderService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _purchaseService.GetAllAsync();
        return View(vm);
    }
    public async Task<IActionResult> Create()
    {
        try
        {
            var vm = new PurchaseVm()
            {
                Products = await _productService.GetProductSelectListAsync(),
                Units = await _unitService.GetUnitSelectListAsync(),
                StakeHolders = await _stakeHolderService.GetStakeholderSelectListAsync(),

                TransactionDate = DateOnly.FromDateTime(DateTime.Now)
            };
            
            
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
    public async Task<IActionResult> Create(PurchaseVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                vm.Products = await _productService.GetProductSelectListAsync();
                vm.Units = await _unitService.GetUnitSelectListAsync();
                vm.StakeHolders = await _stakeHolderService.GetStakeholderSelectListAsync();
                var products = await _productService.GetAllAsync(); // include Unit in this
                vm.ProductUnitMap = products.ToDictionary(
                    p => p.Id.ToString(),
                    p => p.Unit.Symbol // or p.Unit.FullName
                );
                vm.TransactionDate = DateOnly.FromDateTime(DateTime.Now);
                return View(vm);
            }
            
            var dto = new PurcahseDto()
            {
                InvoiceNumber = vm.InvoiceNumber,
                TransactionDate = vm.TransactionDate,
                Description = vm.Description,
                StakeholderId = vm.StakeholderId,
                TotalAmount = vm.TotalAmount,  
                TaxableAmount = vm.TaxableAmount,
                TaxAmount = vm.TaxAmount,
                DiscountAmount = vm.DiscountAmount,
            };
            var purchase = await _purchaseService.AddAsync(dto);
            foreach (var item in vm.StockMovements)
            {
                var stockmovement = new StockMovementDto()
                {
                    InvoiceNumber = purchase.InvoiceNumber.ToString(),
                    Date = purchase.TransactionDate,
                    MovementType = MovementType.Purchase,
                    Quantity = item.Quantity,
                    Rate = item.Rate,
                    ProductId = item.ProductId,
                    Stock = Stock.In,
                    TypeId = purchase.Id,
                    VatPercentage = item.VatPercentage,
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
            var vm = await _purchaseService.GetByIdAsync(id);
            if (vm==null)
            {
                _toastNotification.AddErrorToastMessage("Purchase not found.");
                return RedirectToAction("Index");
            }
            var stockMovements =
                await _movementService.GetByInvoiceNo(vm.Id, MovementType.Purchase);
            var stakeholders = await _stakeHolderService.GetStakeholderSelectListAsync();
            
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
            var purchase = new PurchaseEditVm()
            {
                Id = vm.Id,
                InvoiceNumber = vm.InvoiceNumber,
                TransactionDate = vm.TransactionDate,
                DiscountAmount = vm.DiscountAmount,
                StockMovements = stockMovements,
                ProductSelectLists = productSelectLists,
                Products = await _productService.GetProductSelectListAsync(),
                Description = vm.Description,
                StakeHolders = stakeholders,
                StakeholderId = vm.StakeholderId,
                TotalAmount = vm.TotalAmount,
                TaxableAmount = vm.TaxableAmount,
                TaxAmount = vm.TaxAmount,
                
            };
            purchase.ProductUnitMap = allProducts.ToDictionary(p => p.Id.ToString(), p => p.Unit.Symbol);
            return View(purchase);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(PurchaseEditVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                vm.Products = await _productService.GetProductSelectListAsync();
                vm.Units = await _unitService.GetUnitSelectListAsync();
                vm.StakeHolders = await _stakeHolderService.GetStakeholderSelectListAsync();
                var products = await _productService.GetAllAsync(); // include Unit in this
                vm.ProductUnitMap = products.ToDictionary(
                    p => p.Id.ToString(),
                    p => p.Unit.Symbol // or p.Unit.FullName
                );
                return View(vm);
            }

            if (vm.StockMovements.Count == 0)
            {
                _toastNotification.AddAlertToastMessage("Please add at least one item.");
                vm.Products = await _productService.GetProductSelectListAsync();
                vm.Units = await _unitService.GetUnitSelectListAsync();
                vm.StakeHolders = await _stakeHolderService.GetStakeholderSelectListAsync();
                var products = await _productService.GetAllAsync();
                vm.ProductUnitMap = products.ToDictionary(
                    p => p.Id.ToString(),
                    p => p.Unit.Symbol
                );
                return View(vm);
            }
            var purchase = await _purchaseService.GetByIdAsync(vm.Id);
            var purchaseDto = new PurcahseDto()
            {
                Id = vm.Id,
                InvoiceNumber = vm.InvoiceNumber,
                TransactionDate = vm.TransactionDate,
                Description = vm.Description,
                StakeholderId = vm.StakeholderId,
                TotalAmount = vm.TotalAmount,  
                TaxableAmount = vm.TaxableAmount,
                TaxAmount = vm.TaxAmount,
                DiscountAmount = vm.DiscountAmount,
            };
            
            var updatedPurchase = await _purchaseService.UpdateAsync(purchaseDto);
            if (updatedPurchase == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to update purchase.");
                return RedirectToAction("Index");
            }
            
            var existingMovements = await _movementService.GetByInvoiceNo(updatedPurchase.Id, MovementType.Purchase);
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
                        InvoiceNumber = vm.InvoiceNumber.ToString(),
                        Date = vm.TransactionDate,
                        MovementType = MovementType.Purchase,
                        Stock = Stock.In,
                        VatPercentage = sm.VatPercentage,
                        TypeId = updatedPurchase.Id,
                        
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
                        InvoiceNumber = updatedPurchase.InvoiceNumber.ToString(),
                        Date = vm.TransactionDate,
                        MovementType = MovementType.Purchase,
                        Stock = Stock.In,
                        VatPercentage = item.VatPercentage,
                        TypeId = updatedPurchase.Id
                    };
                    await _movementService.AddAsync(stockMovementDto);
                }
            }
            _toastNotification.AddSuccessToastMessage("Purchase updated successfully.");
            return RedirectToAction("Index");
            
            
        }
        catch(Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }
    
    public async Task<IActionResult> Return(Guid id)
    {
        try
        {
            var vm = await _purchaseService.GetByIdAsync(id);
            if (vm==null)
            {
                _toastNotification.AddErrorToastMessage("Purchase not found.");
                return RedirectToAction("Index");
            }
            var stockMovements =
                await _movementService.GetByInvoiceNo(vm.Id, MovementType.Purchase);
            var stakeholders = await _stakeHolderService.GetStakeholderSelectListAsync();
            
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
            var purchase = new PurchaseEditVm()
            {
                Id = vm.Id,
                InvoiceNumber = vm.InvoiceNumber,
                TransactionDate = vm.TransactionDate,
                DiscountAmount = vm.DiscountAmount,
                StockMovements = stockMovements,
                ProductSelectLists = productSelectLists,
                Products = await _productService.GetProductSelectListAsync(),
                Description = vm.Description,
                StakeHolders = stakeholders,
                StakeholderId = vm.StakeholderId,
                StackHolderName = vm.Stakeholder.Name,
                TotalAmount = vm.TotalAmount,
                TaxableAmount = vm.TaxableAmount,
                TaxAmount = vm.TaxAmount,
                
            };
            purchase.ProductUnitMap = allProducts.ToDictionary(p => p.Id.ToString(), p => p.Unit.Symbol);
            return View(purchase);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
        
    }

    [HttpPost]
    public async Task<IActionResult> Return(PurchaseEditVm vm)
    {
        try
        {
            var purchase = await _purchaseService.GetByIdAsync(vm.Id);
            if (purchase == null)
            {
                _toastNotification.AddErrorToastMessage("Purchase not found.");
                return RedirectToAction("Index");
            }
            
            var newPurchase = await _purchaseService.ReturnPurcahse(vm.Id);
            var existingMovements = await _movementService.GetByInvoiceNo(purchase.Id, MovementType.Purchase);
            foreach (var item in existingMovements)
            {
                var stockmovementDto = new StockMovementDto()
                {
                    InvoiceNumber = purchase.InvoiceNumber.ToString(),
                    Date = item.Date,
                    MovementType = MovementType.PurcahseReturn,
                    Quantity = item.Quantity,
                    Rate = item.Rate,
                    ProductId = item.ProductId,
                    Stock = Stock.Out,
                    TypeId = newPurchase.Id,
                    VatPercentage = item.VatPercentage,
                };
                await _movementService.AddAsync(stockmovementDto);
            }

            return RedirectToAction("Index");
        }
        catch(Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }
    
    
    
}