using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IDosageFormService
{
    Task<PagedResult<DosageFormListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams);
    Task<DosageFormDetailResponse?> GetByIdAsync(long dosageFormId);
    Task<DosageFormDetailResponse> CreateAsync(CreateDosageFormRequest request, string createdBy);
    Task<DosageFormDetailResponse> UpdateAsync(long dosageFormId, UpdateDosageFormRequest request, string updatedBy);
    Task<bool> UpdateStatusAsync(long dosageFormId, string status, string updatedBy);
    Task<bool> DeleteAsync(long dosageFormId, string updatedBy);
}
