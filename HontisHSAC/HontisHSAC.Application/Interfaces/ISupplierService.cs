using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface ISupplierService
{
    Task<PagedResult<SupplierListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams);
    Task<SupplierDetailResponse?> GetByIdAsync(long supplierId);
    Task<SupplierDetailResponse> CreateAsync(CreateSupplierRequest request, string createdBy);
    Task<SupplierDetailResponse> UpdateAsync(long supplierId, UpdateSupplierRequest request, string updatedBy);
    Task<bool> UpdateStatusAsync(long supplierId, string status, string updatedBy);
    Task<bool> DeleteAsync(long supplierId, string updatedBy);
}
