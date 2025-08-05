using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Services.Interfaces;

public interface IStockMovementService
{
    Task<StockMovement> AddAsync(StockMovementDto stockMovement);
    Task<List<StockMovementDto>> GetByInvoiceNo(string invoicenNo, MovementType type);
    Task<List<StockMovementDto>> GetByInvoiceNo(Guid id, MovementType type);
    Task<StockMovement> UpdateAsync(StockMovementDto dto);

    Task<decimal> GetCurrentStockAsync(Guid productId, Guid unitId);
    Task<bool> DeleteAsync(long id, MovementType type);
    Task<bool> DeleteAsync(Guid id);
    Task<List<StockMovement>> CurrentStock();
    Task<bool> ItemReturn(Guid id, MovementType type, Stock stock);





}

