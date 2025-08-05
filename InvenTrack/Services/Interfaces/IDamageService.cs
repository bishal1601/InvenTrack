using InvenTrack.Dto;
using InvenTrack.Entity;

namespace InvenTrack.Services.Interfaces;

public interface IDamageService
{
    Task<long> GetInvoiceNumberAsync();
    Task<Damage> AddAsync(DamageDto dto);
    Task<List<Damage>> GetAllAsync();
    Task<Damage?> GetByIdAsync(Guid id);
    Task<Damage?> UpdateAsync(DamageDto dto);
    Task<bool> DeleteAsync(Guid id);
}