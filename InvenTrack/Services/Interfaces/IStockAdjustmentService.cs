using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Services.Interfaces;

public interface IStockAdjustmentService
{
    Task<long> GetInvoiceNumberAsync();
    Task<StockAdjustment> AddAsync(StockAdjustmentDto dto);
    Task<List<StockAdjustment>> GetAllAsync();
    Task<StockAdjustment?> GetByIdAsync(Guid id);
    Task<StockAdjustment?> UpdateAsync(StockAdjustmentDto dto);
    Task<bool> DeleteAsync(Guid id);
}