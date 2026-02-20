using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IManufacturerService
{
    Task<PagedResult<ManufacturerListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams);
    Task<ManufacturerDetailResponse?> GetByIdAsync(long manufacturerId);
    Task<ManufacturerDetailResponse> CreateAsync(CreateManufacturerRequest request, string createdBy);
    Task<ManufacturerDetailResponse> UpdateAsync(long manufacturerId, UpdateManufacturerRequest request, string updatedBy);
    Task<bool> UpdateStatusAsync(long manufacturerId, string status, string updatedBy);
    Task<bool> DeleteAsync(long manufacturerId, string updatedBy);
}
