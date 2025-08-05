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
public class OpeningController : Controller
{
    private readonly IProductService _productService;
    private readonly IUnitService _unitService;
    private readonly IToastNotification _toastNotification;
    private readonly IOpeningService _openingService;

    private readonly IStockMovementService _stockMovementService;

    // GET
    public OpeningController(IProductService productService, IUnitService unitService,
        IToastNotification toastNotification, IOpeningService openingService,
        IStockMovementService stockMovementService)
    {
        _productService = productService;
        _unitService = unitService;
        _toastNotification = toastNotification;
        _openingService = openingService;
        _stockMovementService = stockMovementService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _openingService.GetAllAsync();
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        try
        {
            var vm = new OpeningVm
            {
                Products = await _productService.GetProductSelectListAsync(),
                Units = await _unitService.GetUnitSelectListAsync(),

                Date = DateOnly.FromDateTime(DateTime.Now)
            };
            var invoiceNumber = await _openingService.GetInvoiceNumberAsync();
            vm.InvoiceNumber = invoiceNumber.ToString();

            // Optional: build a dictionary of ProductId to UnitText (e.g., "kg", "pcs")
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
    public async Task<IActionResult> Create(OpeningVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var invoiceNumber = await _openingService.GetInvoiceNumberAsync();
                vm.InvoiceNumber = invoiceNumber.ToString();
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

            var dto = new OpeningDto
            {
                InvoiceNumber = vm.InvoiceNumber,
                Date = vm.Date,
                Amount = vm.Amount
            };
            var opening = await _openingService.AddAsync(dto);
            foreach (var item in vm.StockMovements)
            {
                var stockMovementDto = new StockMovementDto
                {
                    
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Rate = item.Rate,
                    InvoiceNumber = vm.InvoiceNumber,
                    Date = vm.Date,

                    MovementType = MovementType.Opening,
                    Stock = Stock.In,
                    TypeId = opening.Id,

                };
                var stockMovement = await _stockMovementService.AddAsync(stockMovementDto);
            }

            if (opening == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to create opening stock.");
            }
            else
            {
                _toastNotification.AddSuccessToastMessage("Opening stock created successfully.");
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
            var opening = await _openingService.GetByIdAsync(id);
            if (opening == null)
            {
                _toastNotification.AddErrorToastMessage("Opening stock not found.");
                return RedirectToAction("Index");
            }

            var stockMovements =
                await _stockMovementService.GetByInvoiceNo(opening.InvoiceNumber.ToString(), MovementType.Opening);

            var allProducts = await _productService.GetAllAsync();

            // Prepare a list of SelectLists — one per stock movement row,
            // each SelectList has the selected product marked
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

            var vm = new OpeningViewVm
            {
                Id = opening.Id,
                InvoiceNumber = opening.InvoiceNumber.ToString(),
                Date = opening.Date,
                Amount = opening.Amount,
                StockMovements = stockMovements,
                ProductSelectLists = productSelectLists,
                Products = await _productService.GetProductSelectListAsync()
                // other properties as needed
            };

            // Also build ProductUnitMap as before if needed for JS
            vm.ProductUnitMap = allProducts.ToDictionary(p => p.Id.ToString(), p => p.Unit.Symbol);
            return View(vm);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(OpeningViewVm vm)
    {
        try
        {
            if (!ModelState.IsValid) return View(vm);
            if (vm.StockMovements.Count==0)
            {
                _toastNotification.AddErrorToastMessage("At least one stock movement is required.");
                return View(vm);
            }
            var opening = await _openingService.GetByIdAsync(vm.Id.Value);
            if (opening == null)
            {
                _toastNotification.AddErrorToastMessage("Opening stock not found.");
                return RedirectToAction("Index");
            }
            var dto = new OpeningDto
            {
                Id = opening.Id,
                InvoiceNumber = vm.InvoiceNumber,
                Date = vm.Date,
                Amount = vm.Amount
            };
            var updatedOpening = await _openingService.UpdateAsync(dto);
            if (updatedOpening == null)
            {
                _toastNotification.AddErrorToastMessage("Failed to update opening stock.");
                return RedirectToAction("Index");
            }
             //await _stockMovementService.UpdateAsync(vm.StockMovements, updatedOpening.InvoiceNumber.ToString(), MovementType.Opening);
            var existingMovements =
                await _stockMovementService.GetByInvoiceNo(opening.InvoiceNumber.ToString(), MovementType.Opening);
            foreach (var item in existingMovements)
            {
                if (vm.StockMovements.All(x => x.Id != item.Id))
                {
                    await _stockMovementService.DeleteAsync(item.Id);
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
                        MovementType = MovementType.Opening,
                        Stock = Stock.In,
                        TypeId = updatedOpening.Id
                    };
                    await _stockMovementService.UpdateAsync(stockMovementDto);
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
                        MovementType = MovementType.Opening,
                        Stock = Stock.In,
                        TypeId = updatedOpening.Id
                    };
                    await _stockMovementService.AddAsync(stockMovementDto);
                }
               
            }
            _toastNotification.AddSuccessToastMessage("Opening stock updated successfully.");
            return RedirectToAction("Index");
        }
        catch(Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }

    }
    
    
    
    public async Task<IActionResult> ConfirmDelete(Guid id)
    {
        try
        {
            var opening = await _openingService.GetByIdAsync(id);
            if (opening == null)
            {
                _toastNotification.AddErrorToastMessage("Opening stock not found.");
                return RedirectToAction("Index");
            }

            var stockMovements = await _stockMovementService.GetByInvoiceNo
                (opening.InvoiceNumber.ToString(), MovementType.Opening);
            var vm = new OpeningViewVm()
            {
                Id = opening.Id,
                InvoiceNumber = opening.InvoiceNumber.ToString(),
                Date = opening.Date,
                Amount = opening.Amount,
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
            var opening = await _openingService.GetByIdAsync(id);
            if (opening == null)
            {
                _toastNotification.AddErrorToastMessage("Opening stock not found.");
                return RedirectToAction("Index");
            }
            var success = await _openingService.DeleteAsync(id);
            await _stockMovementService.DeleteAsync(opening.InvoiceNumber, MovementType.Opening);
            if (success)
            {
                _toastNotification.AddSuccessToastMessage("Opening stock deleted successfully.");
            }
            else
            {
                _toastNotification.AddErrorToastMessage("Failed to delete opening stock.");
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

