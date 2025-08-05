using System.Diagnostics;
using InvenTrack.Data;
using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc;
using InvenTrack.Models;
using InvenTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IStockMovementService _stockMovementService;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, IStockMovementService stockMovementService)
    {
        _logger = logger;
        _context = context;
        _stockMovementService = stockMovementService;
    }

    public async Task<IActionResult> Index()
    {
        var dashboard = new DashboardVm();
        var vm = await GetCurrentStockValuation();

        // Get basic statistics
        dashboard.TotalProducts = await _context.Products.CountAsync(p => p.IsActive && !p.IsDeleted);
        dashboard.TotalVendors = await _context.StakeHolders.CountAsync(v => v.IsActive && !v.IsDeleted);
        dashboard.TotalUnits = await _context.Units.CountAsync(u => u.IsActive && !u.IsDeleted);

        // Get today's sales
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        var todaySales = await _context.Sales.Where(s => s.TransactionDate == today && !s.IsDeleted).ToListAsync();
        dashboard.TotalSalesToday = todaySales.Sum(s => s.TotalAmount);

        // Get today's purchases
         var todayPurchases = await _context.Purchases
             .Where(p => p.TransactionDate == today && !p.IsDeleted)
            .ToListAsync();
         dashboard.TotalPurchasesToday = todayPurchases.Sum(p => p.TotalAmount);

        // Get low stock and out of stock products
        dashboard.LowStockProducts = vm.CountLowStockItem;
        dashboard.OutOfStockProducts = vm.CountOutofstockItem;

        // Calculate total stock value
        var products = await _context.Products
            .Include(p => p.Unit)
            .Where(p => p.IsActive && !p.IsDeleted)
            .ToListAsync();


        dashboard.TotalStockValue = vm.StockValuation;

        // Generate chart data
        await GenerateChartData(dashboard);

        return View(dashboard);
    }
    private async Task GenerateChartData(DashboardVm dashboard)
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


    public async Task<StockItemandValue> GetCurrentStockValuation()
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
            var vm = new StockItemandValue()
            {
                CountOutofstockItem = reportItems.Count(x => x.Balance <= 0),
                StockValuation =reportItems.Sum(x => x.Balance * x.CostPrice),
                CountLowStockItem = reportItems.Count(x => x.Balance <= 50),
            };




            return vm;
        }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class StockItemandValue
{
    public int CountOutofstockItem { get; set; }
    public int CountLowStockItem { get; set; }

    public decimal StockValuation { get; set; }
}