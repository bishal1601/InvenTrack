using System.Security.Claims;
using InvenTrack.Data;
using InvenTrack.Dto;
using InvenTrack.Entity;
using InvenTrack.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvenTrack.Services;

public class StockMovementService : IStockMovementService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StockMovementService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public async Task<StockMovement> AddAsync(StockMovementDto stockMovement)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var newStockMovement = new StockMovement()
        {
            Id = Guid.NewGuid(),
            ProductId = stockMovement.ProductId,
            Quantity = stockMovement.Quantity,
            MovementType = stockMovement.MovementType,
            CreatedBy = userId,
            InvoiceNumber = stockMovement.InvoiceNumber,
            Stock = stockMovement.Stock,
            TypeId = stockMovement.TypeId,
            Rate = stockMovement.Rate,
            Date = stockMovement.Date,
            vatPercentage = stockMovement.VatPercentage,
            
        };

        _context.StockMovements.Add(newStockMovement);
        await _context.SaveChangesAsync();
        return newStockMovement;
    }

    public async Task<List<StockMovementDto>> GetByInvoiceNo(string invoiceNo, MovementType type)
    {
        
            return await _context.StockMovements
                .Where(x => x.InvoiceNumber == invoiceNo && x.MovementType == type && !x.IsDeleted) 
                .Include(x => x.Product).ThenInclude(p => p.Unit)
                .Select(x => new StockMovementDto()
                {
                    Id = x.Id,
                    ProductName = x.Product.Name,
                    Quantity = x.Quantity,
                    Rate = x.Rate,
                    ProductId = x.ProductId,
                    UnitName = x.Product.Unit.Symbol,
                    Stock = x.Stock,
                    Total = x.Quantity * x.Rate,
                })
                .ToListAsync();
        


    }

    public async Task<List<StockMovementDto>> GetByInvoiceNo(Guid id, MovementType type)
    {
        return await _context.StockMovements
            .Where(x => x.TypeId == id && x.MovementType == type && !x.IsDeleted) 
            .Include(x => x.Product).ThenInclude(p => p.Unit)
            .Select(x => new StockMovementDto()
            {
                Id = x.Id,
                ProductName = x.Product.Name,
                Quantity = x.Quantity,
                Rate = x.Rate,
                ProductId = x.ProductId,
                UnitName = x.Product.Unit.Symbol,
                
                Stock = x.Stock,
                Total = x.Quantity * x.Rate,
                Amount = x.Quantity * x.Rate,
                VatPercentage = x.vatPercentage
                
            })
            .ToListAsync();
    }


    public async Task<decimal> GetCurrentStockAsync(Guid productId, Guid unitId)
    {
        var transactions = await _context.StockMovements
            .Where(st => st.ProductId == productId && !st.IsDeleted)
            .OrderBy(st => st.Date)
            .ToListAsync();

        decimal currentStock = 0;
        foreach (var transaction in transactions)
        {
            switch (transaction.MovementType)
            {
                case MovementType.Opening:
                case MovementType.Purchase:
                case MovementType.SaleReturn:
                case MovementType.Adjustment when transaction.Stock==Stock.In:
                    currentStock += transaction.Quantity;
                    break;
                case MovementType.Adjustment when transaction.Stock==Stock.Out:
                    currentStock -= transaction.Quantity;
                    break;
                case MovementType.Sale:
                case MovementType.PurcahseReturn:
                case MovementType.Damage:
                case MovementType.Adjustment when transaction.Quantity < 0:
                    currentStock -= Math.Abs(transaction.Quantity);
                    break;
            }
        }

        return currentStock;
    }

    public async Task<bool> DeleteAsync(long id, MovementType type)
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");

        var stockMovements = await _context.StockMovements
            .Where(x => x.InvoiceNumber == id.ToString() && x.MovementType == type && !x.IsDeleted)
            .ToListAsync();

        if (!stockMovements.Any())
            throw new KeyNotFoundException("No stock movements found for the given invoice.");

        foreach (var stockMovement in stockMovements)
        {
            stockMovement.IsDeleted = true;
            stockMovement.DeletedBy = userId;
            stockMovement.DeletedAt = DateTime.UtcNow;
        }

        _context.StockMovements.UpdateRange(stockMovements);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userid = GetCurrentUserId();
        var stockMovement = await _context.StockMovements
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (stockMovement == null)
        {
            throw new KeyNotFoundException("Stock movement not found.");
        }
        stockMovement.IsDeleted = true;
        stockMovement.DeletedBy = userid;
        stockMovement.DeletedAt = DateTime.UtcNow;
        _context.StockMovements.Update(stockMovement);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<StockMovement>> CurrentStock()
    {
        return await _context.StockMovements
            .Include(sm => sm.Product)
            .ThenInclude(p => p.Category)
            .Include(sm => sm.Product)
            .ThenInclude(p => p.Unit).Where(sm => !sm.IsDeleted)
            .ToListAsync();
    }

    public async Task<bool> ItemReturn(Guid id, MovementType type, Stock stock)
    {
        var userId = GetCurrentUserId();
        var stockMovements = await _context.StockMovements
            .Where(x => x.TypeId == id && !x.IsDeleted)
            .ToListAsync();

        if (!stockMovements.Any())
            throw new KeyNotFoundException("No stock movements found for the given invoice.");

        foreach (var stockMovement in stockMovements)
        {
            stockMovement.MovementType = type;
            stockMovement.Stock = stock;
            stockMovement.UpdatedBy = userId;
            stockMovement.UpdatedAt = DateTime.UtcNow;
        }

        _context.StockMovements.UpdateRange(stockMovements);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<StockMovement> UpdateAsync(StockMovementDto stockMovement)
    {
        var userId = GetCurrentUserId();
        var existingStockMovement = await _context.StockMovements
            .FirstOrDefaultAsync(x => x.Id == stockMovement.Id && !x.IsDeleted);
        if (existingStockMovement == null)
        {
            throw new KeyNotFoundException("Stock movement not found.");
        }
        existingStockMovement.Date = stockMovement.Date;
        existingStockMovement.ProductId = stockMovement.ProductId;
        existingStockMovement.Quantity = stockMovement.Quantity;
        existingStockMovement.Rate = stockMovement.Rate;
        existingStockMovement.UpdatedAt = DateTime.UtcNow;
        existingStockMovement.UpdatedBy = userId;
        
        _context.StockMovements.Update(existingStockMovement);
        await _context.SaveChangesAsync();
        return existingStockMovement;
    }

  

    public Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            throw new UnauthorizedAccessException("User is not authenticated.");
        return userId;
    }
}