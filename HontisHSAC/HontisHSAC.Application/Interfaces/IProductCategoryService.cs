using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IProductCategoryService
{
    Task<PagedResult<ProductCategoryListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams);
    Task<ProductCategoryDetailResponse?> GetByIdAsync(long categoryId);
    Task<ProductCategoryDetailResponse> CreateAsync(CreateProductCategoryRequest request, string createdBy);
    Task<ProductCategoryDetailResponse> UpdateAsync(long categoryId, UpdateProductCategoryRequest request, string updatedBy);
    Task<bool> UpdateStatusAsync(long categoryId, string status, string updatedBy);
    Task<bool> DeleteAsync(long categoryId, string updatedBy);
}
