using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NToastNotify;

namespace InvenTrack.Controllers;

public class SaleController : Controller
{
    private readonly IStockMovementService _movementService;
    private readonly IToastNotification _toastNotification;
    private readonly IProductService _productService;
    private readonly IUnitService _unitService;
    private readonly ISaleService _saleService;
    private readonly IStakeHolderService _stakeHolderService;
    // GET
    public SaleController(IStockMovementService movementService, IToastNotification toastNotification, IProductService productService, IUnitService unitService, ISaleService saleService, IStakeHolderService stakeHolderService)
    {
        _movementService = movementService;
        _toastNotification = toastNotification;
        _productService = productService;
        _unitService = unitService;
        _saleService = saleService;
        _stakeHolderService = stakeHolderService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _saleService.GetAllAsync();
        return View(vm);
    }
    public async Task<IActionResult> Create()
    {
        try
        {
            var vm = new SaleVm()
            {
                Products = await _productService.GetProductSelectListAsync(),
                Units = await _unitService.GetUnitSelectListAsync(),
                StakeHolders = await _stakeHolderService.GetStakeholderSelectListAsync(),
                InvoiceNumber = await _saleService.GetInvoiceNumberAsync(),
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
    public async Task<IActionResult> Create(SaleVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                vm.InvoiceNumber = await _saleService.GetInvoiceNumberAsync();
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
            
            var dto = new SaleDto()
            {
                InvoiceNumber = vm.InvoiceNumber,
                TransactionDate = vm.TransactionDate,
                Description = vm.Description,
                StakeholderId = vm.StakeholderId,
                TotalAmount = vm.TotalAmount,  
                TaxableAmount = vm.TaxableAmount,
                TaxAmount = vm.TaxAmount,
                DiscountAmount = vm.DiscountAmount,
                Status = Status.Completed
            };
            var sale = await _saleService.AddAsync(dto);
            foreach (var item in vm.StockMovements)
            {
                var stockmovement = new StockMovementDto()
                {
                    InvoiceNumber = sale.InvoiceNumber.ToString(),
                    Date = sale.TransactionDate,
                    MovementType = MovementType.Sale,
                    Quantity = item.Quantity,
                    Rate = item.Rate,
                    ProductId = item.ProductId,
                    Stock = Stock.Out,
                    TypeId = sale.Id,
                    VatPercentage = item.VatPercentage,
                };
                await _movementService.AddAsync(stockmovement);
            }
            _toastNotification.AddSuccessToastMessage("Sales created successfully.");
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
            var vm = await _saleService.GetByIdAsync(id);
            if (vm==null)
            {
                _toastNotification.AddErrorToastMessage("Sales not found.");
                return RedirectToAction("Index");
            }
            var stockMovements =
                await _movementService.GetByInvoiceNo(vm.Id, MovementType.Sale);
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
            var sale = new SaleEditVm()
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
            sale.ProductUnitMap = allProducts.ToDictionary(p => p.Id.ToString(), p => p.Unit.Symbol);
            return View(sale);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
     public async Task<IActionResult> Edit(SaleEditVm vm)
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
            var sale = await _saleService.GetByIdAsync(vm.Id);
            var SaleDto = new SaleDto()
            {
                Id = vm.Id,
                InvoiceNumber = sale.InvoiceNumber,
                TransactionDate = vm.TransactionDate,
                Description = vm.Description,
                StakeholderId = vm.StakeholderId,
                TotalAmount = vm.TotalAmount,  
                TaxableAmount = vm.TaxableAmount,
                TaxAmount = vm.TaxAmount,
                DiscountAmount = vm.DiscountAmount,
            };
            
            var updatedSale = await _saleService.UpdateAsync(SaleDto);
            if (updatedSale == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to update Sales.");
                return RedirectToAction("Index");
            }
            
            var existingMovements = await _movementService.GetByInvoiceNo(updatedSale.Id, MovementType.Sale);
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
                        MovementType = MovementType.Sale,
                        Stock = Stock.In,
                        VatPercentage = sm.VatPercentage,
                        TypeId = updatedSale.Id,
                        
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
                        InvoiceNumber = updatedSale.InvoiceNumber.ToString(),
                        Date = vm.TransactionDate,
                        MovementType = MovementType.Sale,
                        Stock = Stock.In,
                        VatPercentage = item.VatPercentage,
                        TypeId = updatedSale.Id
                    };
                    await _movementService.AddAsync(stockMovementDto);
                }
            }
            _toastNotification.AddSuccessToastMessage("Sales updated successfully.");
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
            var vm = await _saleService.GetByIdAsync(id);
            if (vm==null)
            {
                _toastNotification.AddErrorToastMessage("Sales not found.");
                return RedirectToAction("Index");
            }
            var stockMovements =
                await _movementService.GetByInvoiceNo(vm.Id, MovementType.Sale);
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
            var sales = new SaleEditVm()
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
            sales.ProductUnitMap = allProducts.ToDictionary(p => p.Id.ToString(), p => p.Unit.Symbol);
            return View(sales);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
        
    }
    [HttpPost]
    public async Task<IActionResult> Return(SaleEditVm vm)
    {
        try
        {
            var sale = await _saleService.GetByIdAsync(vm.Id);
            if (sale == null)
            {
                _toastNotification.AddErrorToastMessage("Sales not found.");
                return RedirectToAction("Index");
            }

            var newSale = await _saleService.ReturnSales(vm.Id);
            var existingMovements = await _movementService.GetByInvoiceNo(sale.Id, MovementType.Sale);
            foreach (var item in existingMovements)
            {
                var stockmovementDto = new StockMovementDto()
                {
                    InvoiceNumber = sale.InvoiceNumber.ToString(),
                    Date = item.Date,
                    MovementType = MovementType.SaleReturn,
                    Quantity = item.Quantity,
                    Rate = item.Rate,
                    ProductId = item.ProductId,
                    Stock = Stock.In,
                    TypeId = newSale.Id,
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