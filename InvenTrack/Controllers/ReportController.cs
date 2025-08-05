using InvenTrack.Data;
using InvenTrack.Entity;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NToastNotify;

namespace InvenTrack.Controllers;
[Authorize]
public class ReportController : Controller
{
    // public readonly ApplicationDbContext _context;
    public readonly IStockMovementService _stockMovementService;
    public readonly IProductService _productService;
    public readonly IPurchaseService _purchaseService;
    public readonly ICategoryService _categoryService;
    public readonly ISaleService _saleService;
    public readonly IStakeHolderService _stakeHolderService;
    public readonly IToastNotification _toastNotification;
    public readonly IStockAdjustmentService _stockAdjustmentService;
    public readonly IDamageService _damageService;
    public readonly IOpeningService _openingService;
    public readonly ApplicationDbContext _context;

    public ReportController(IStockMovementService stockMovementService, IProductService productService, ICategoryService categoryService, ISaleService saleService, IPurchaseService purchaseService, IStakeHolderService stakeHolderService, IToastNotification toastNotification, IStockAdjustmentService stockAdjustmentService, IDamageService damageService, IOpeningService openingService, ApplicationDbContext context)
    {
        _stockMovementService = stockMovementService;
        _productService = productService;
        _categoryService = categoryService;
        _saleService = saleService;
        _purchaseService = purchaseService;
        _stakeHolderService = stakeHolderService;
        _toastNotification = toastNotification;
        _stockAdjustmentService = stockAdjustmentService;
        _damageService = damageService;
        _openingService = openingService;
        _context = context;
    }

    
    public async Task<IActionResult> StockReport(Guid? productId, Guid? categoryId)
    {
        var stockMovements = await _stockMovementService.CurrentStock();

        
        var reportItems = stockMovements
            .GroupBy(sm => sm.ProductId)
            .Select(group =>
            {
                var first = group.FirstOrDefault();
                var product = first?.Product;

                return new StockReportVm
                {
                    ProductId = group.Key,
                    ProductName = product?.Name ?? "N/A",
                    CategoryName = product?.Category?.Name ?? "N/A",
                    UnitName = product?.Unit?.Name ?? "N/A",
                    TotalIn = group.Where(sm => sm.Stock == Stock.In).Sum(sm => sm.Quantity),
                    TotalOut = group.Where(sm => sm.Stock == Stock.Out).Sum(sm => sm.Quantity),
                    Balance = group.Where(sm => sm.Stock == Stock.In).Sum(sm => sm.Quantity)
                              - group.Where(sm => sm.Stock == Stock.Out).Sum(sm => sm.Quantity),
                    CostPrice = product?.CostPrice ?? 0
                };
            })
            .OrderBy(x => x.ProductName)
            .ToList();

        var model = new StockReportFilterVm
        {
            SelectedProductId = productId,
            SelectedCategoryId = categoryId,
            ProductList = new SelectList(await _productService.GetProductSelectListAsync(), "Value", "Text", productId),
            CategoryList = new SelectList(await _categoryService.GetCategorySelectListAsync(), "Value", "Text", categoryId),
            ReportItems = reportItems
        };

        return View(model);
    }


    public IActionResult Index()
    {
        return View();
    }
    
    
    public async Task<IActionResult> Purchase( Guid? stakeholderId,Status? status,DateOnly? fromDate=null, DateOnly? toDate = null)
    {
        try
        {
            var vm = new PurchaseFilterView();
            var query = await _purchaseService.GetAllAsync();
            if (fromDate.HasValue)
            {
                vm.FromDate = fromDate;
                query = query.Where(p => p.TransactionDate >= vm.FromDate).ToList();
            }
            if (toDate.HasValue)
            {
                vm.ToDate = toDate;
                query = query.Where(p => p.TransactionDate <= vm.ToDate.Value).ToList();
            }
            if (stakeholderId.HasValue)
            {
                vm.StakeholderId = stakeholderId;
                query = query.Where(p => p.StakeholderId == vm.StakeholderId).ToList();
            }
            if (status.HasValue)
            {
                vm.Status = (Status)status;
                query = query.Where(P => P.Status == vm.Status).ToList();
            }
            vm.Purchase = query.OrderByDescending(p => p.TransactionDate).ToList();
            vm.StakeHolder = await _stakeHolderService.GetStakeholderSelectListAsync();
            return View(vm);
        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    public async Task<IActionResult> PurchaseWithItemView(Guid id)
    {
        try
        {
            var vm = new PurchaseWithItemViewVm();
            vm.Purchases = await _purchaseService.GetByIdAsync(id);
            vm.StockMovements = await _stockMovementService.GetByInvoiceNo(vm.Purchases.Id, MovementType.Purchase);
            return PartialView("_purchaseWithEditItemView", vm);

        }
        catch (Exception e)
        {
            _toastNotification.AddErrorToastMessage(e.Message);
            return RedirectToAction("Index");
        }
    }

    public async Task<IActionResult> Sales( Guid? stakeholderId,Status? status,DateOnly? fromDate=null, DateOnly? toDate = null)
        {
            try
            {
                var vm = new SalesFilterView();
                var query = await _saleService.GetAllAsync();
                if (fromDate.HasValue)
                {
                    vm.FromDate = fromDate;
                    query = query.Where(p => p.TransactionDate >= vm.FromDate).ToList();
                }
                if (toDate.HasValue)
                {
                    vm.ToDate = toDate;
                    query = query.Where(p => p.TransactionDate <= vm.ToDate.Value).ToList();
                }
                if (stakeholderId.HasValue)
                {
                    vm.StakeholderId = stakeholderId;
                    query = query.Where(p => p.StakeholderId == vm.StakeholderId).ToList();
                }
                if (status.HasValue)
                {
                    vm.Status = (Status)status;
                    query = query.Where(P => P.Status == vm.Status).ToList();
                }
                vm.Sales = query.OrderByDescending(p => p.TransactionDate).ToList();
                vm.StakeHolder = await _stakeHolderService.GetStakeholderSelectListAsync();
                return View(vm);
            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Index");
            }
        }
        public async Task<IActionResult> SalesWithItemView(Guid id)
        {
            try
            {
                var vm = new SalesWithItemViewVm();
                vm.Sale = await _saleService.GetByIdAsync(id);
                vm.StockMovements = await _stockMovementService.GetByInvoiceNo(vm.Sale.Id, MovementType.Sale);
                return PartialView("_salesWithEditItemView", vm);

            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Index");
            }
        }


        public async Task<IActionResult> Adjustments(DateOnly? fromDate=null, DateOnly? toDate = null)
        {
            try
            {
                var adjustment = await _stockAdjustmentService.GetAllAsync();
                var vm = new StockAdjustmentFilterView();
                if (fromDate.HasValue)
                {
                    vm.FromDate = fromDate;
                    adjustment = adjustment.Where(a => a.Date >= vm.FromDate).ToList();
                }
                if (toDate.HasValue)
                {
                    vm.ToDate = toDate;
                    adjustment = adjustment.Where(a => a.Date <= vm.ToDate).ToList();
                }

                vm.StockAdjustment = adjustment;
                return View(vm);


            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> AdjustmentWithItemView(Guid id)
        {
            try
            {
                var adjustment = await _stockAdjustmentService.GetByIdAsync(id);
                if (adjustment == null)
                {
                    _toastNotification.AddErrorToastMessage("adjustment stock not found.");
                    return RedirectToAction("Index");
                }

                var stockMovements = await _stockMovementService.GetByInvoiceNo
                    (adjustment.InvoiceNumber.ToString(), MovementType.Adjustment);
                var vm = new StockAdjustmentVm()
                {
                    Id = adjustment.Id,
                    InvoiceNumber = adjustment.InvoiceNumber,
                    Date = adjustment.Date,
                    Amount = adjustment.Amount,
                    StockMovementDtos = stockMovements,
                };
                return PartialView("_adjustmentDetailPartial", vm);
            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Adjustments");
            }
        }
        public async Task<IActionResult> Damage(DateOnly? fromDate=null, DateOnly? toDate = null)
        {
            try
            {
                var damage = await _damageService.GetAllAsync();
                var vm = new DamageFilterView();
                if (fromDate.HasValue)
                {
                    vm.FromDate = fromDate;
                    damage = damage.Where(a => a.Date >= vm.FromDate).ToList();
                }
                if (toDate.HasValue)
                {
                    vm.ToDate = toDate;
                    damage = damage.Where(a => a.Date <= vm.ToDate).ToList();
                }
                vm.Damage = damage;
                return View(vm);
            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> DamageWithItemView(Guid id)
        {
            try
            {
                var damage = await _damageService.GetByIdAsync(id);
                if (damage == null)
                {
                    _toastNotification.AddErrorToastMessage("Damage stock not found.");
                    return RedirectToAction("Index");
                }

                var stockMovements = await _stockMovementService.GetByInvoiceNo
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
                return PartialView("_damageDetailPartial", vm);
            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Damage");
            }
        }
        public async Task<IActionResult> Opening(DateOnly? fromDate=null, DateOnly? toDate = null)
        {
            try
            {
                var opening = await _openingService.GetAllAsync();
                var vm = new OpeningFilterView();
                if (fromDate.HasValue)
                {
                    vm.FromDate = fromDate;
                    opening = opening.Where(a => a.Date >= vm.FromDate).ToList();
                }
                if (toDate.HasValue)
                {
                    vm.ToDate = toDate;
                    opening = opening.Where(a => a.Date <= vm.ToDate).ToList();
                }
                vm.Opening = opening;
                return View(vm);
            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> OpeningWithItemView(Guid id)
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
                return PartialView("_openingDetailPartial", vm);
            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Opening");
            }
        }

        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var dashboard = new DashboardViewModel();

                // Get basic statistics
                dashboard.TotalProducts = await _context.Products.CountAsync(p => p.IsActive && !p.IsDeleted);
                dashboard.TotalVendors = await _context.StakeHolders.CountAsync(v => v.IsActive && !v.IsDeleted);
                dashboard.TotalUnits = await _context.Units.CountAsync(u => u.IsActive && !u.IsDeleted);

                // Get today's sales
                var today = DateTime.UtcNow.Date;
                var todaySales = await _context.Sales
                    .Where(s => s.TransactionDate== DateOnly.FromDateTime(today) && !s.IsDeleted)
                    .ToListAsync();
                dashboard.TotalSalesToday = todaySales.Sum(s => s.TotalAmount);

                // Get today's purchases
                var todayPurchases = await _context.Purchases
                    .Where(p => p.TransactionDate== DateOnly.FromDateTime(today)&& !p.IsDeleted)
                    .ToListAsync();
                dashboard.TotalPurchasesToday = todayPurchases.Sum(p => p.TotalAmount);

                // Get low stock and out of stock products
                // dashboard.LowStockProducts = (await _stockService.GetLowStockProductsAsync()).Count;
                // dashboard.OutOfStockProducts = (await _stockService.GetOutOfStockProductsAsync()).Count;

                // Calculate total stock value
                var products = await _context.Products
                    .Include(p => p.Unit)
                    .Where(p => p.IsActive && !p.IsDeleted)
                    .ToListAsync();

                
                dashboard.TotalStockValue = await GetCurrentStockValuation();

                // Generate chart data
                await GenerateChartData(dashboard);

                return View(dashboard);
            }
            catch (Exception e)
            {
                _toastNotification.AddErrorToastMessage(e.Message);
                return RedirectToAction("Index");
            }
        }

        private async Task GenerateChartData(DashboardViewModel dashboard)
        {
            // Monthly sales data for last 6 months
            var sixMonthsAgo = DateTime.UtcNow.Date.AddMonths(-6);
            var salesData = await _context.Sales
                .Where(s => s.TransactionDate >= DateOnly.FromDateTime(sixMonthsAgo) && !s.IsDeleted)
                .ToListAsync();

            var monthlySales = salesData
                .GroupBy(s => new { s.TransactionDate.Year, s.TransactionDate.Month })
                .Select(g => new { Month = g.Key, Total = g.Sum(s => s.TotalAmount) })
                .OrderBy(x => x.Month.Year).ThenBy(x => x.Month.Month)
                .ToList();

            foreach (var sale in monthlySales)
            {
                dashboard.MonthlySalesData.Add(new ChartData
                {
                    Label = $"{sale.Month.Year}-{sale.Month.Month:D2}",
                    Value = sale.Total,
                    Color = "#28a745"
                });
            }


            // Monthly purchase data for last 6 months
            var purchaseData = await _context.Purchases
                .Where(p => p.TransactionDate >= DateOnly.FromDateTime(sixMonthsAgo)  && !p.IsDeleted)
                .ToListAsync();

            var monthlyPurchases = purchaseData
                .GroupBy(p => new { p.TransactionDate.Year, p.TransactionDate.Month })
                .Select(g => new { Month = g.Key, Total = g.Sum(p => p.TotalAmount) })
                .OrderBy(x => x.Month.Year).ThenBy(x => x.Month.Month)
                .ToList();

            foreach (var purchase in monthlyPurchases)
            {
                dashboard.MonthlyPurchaseData.Add(new ChartData
                {
                    Label = $"{purchase.Month.Year}-{purchase.Month.Month:D2}",
                    Value = purchase.Total,
                    Color = "#007bff"
                });
            }

            // Stock levels for top 10 products
            var products = await _context.Products
                .Include(p => p.Unit)
                .Where(p => p.IsActive && !p.IsDeleted)
                .Take(10)
                .ToListAsync();

            foreach (var product in products)
            {
                var currentStock = await _stockMovementService.GetCurrentStockAsync(product.Id, product.UnitId);
                dashboard.StockLevelsData.Add(new ChartData
                {
                    Label = product.Name,
                    Value = currentStock,
                    Color = currentStock > 0 ? "#28a745" : "#dc3545"
                });
            }
        }


        public async Task<decimal> GetCurrentStockValuation()
        {
            var stockMovements = await _stockMovementService.CurrentStock();

        
            var reportItems = stockMovements
                .GroupBy(sm => sm.ProductId)
                .Select(group =>
                {
                    var first = group.FirstOrDefault();
                    var product = first?.Product;

                    return new StockReportVm
                    {
                        ProductId = group.Key,
                        ProductName = product?.Name ?? "N/A",
                        CategoryName = product?.Category?.Name ?? "N/A",
                        UnitName = product?.Unit?.Name ?? "N/A",
                        TotalIn = group.Where(sm => sm.Stock == Stock.In).Sum(sm => sm.Quantity),
                        TotalOut = group.Where(sm => sm.Stock == Stock.Out).Sum(sm => sm.Quantity),
                        Balance = group.Where(sm => sm.Stock == Stock.In).Sum(sm => sm.Quantity)
                                  - group.Where(sm => sm.Stock == Stock.Out).Sum(sm => sm.Quantity),
                        CostPrice = product?.CostPrice ?? 0
                    };
                })
                .OrderBy(x => x.ProductName)
                .ToList();

            return  reportItems.Sum(x => x.Balance * x.CostPrice);
        }

}

