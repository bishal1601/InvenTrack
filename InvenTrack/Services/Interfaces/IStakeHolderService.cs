using InvenTrack.Dto;
using InvenTrack.Entity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InvenTrack.Services.Interfaces;

public interface IStakeHolderService
{
    Task<List<StakeHolder>> GetAllAsync();
    Task<StakeHolder?> GetByIdAsync(Guid id);
    Task<StakeHolder?> AddAsync(StakeHolderDto stakeHolder);
    Task<StakeHolder> UpdateAsync(StakeHolderDto stakeHolder);

    Task<List<SelectListItem>> GetStakeholderSelectListAsync();
}