using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductListResponse>> GetAllAsync(ProductQueryParams queryParams);
    Task<ProductDetailResponse?> GetByIdAsync(long productId);
    Task<ProductDetailResponse> CreateAsync(CreateProductRequest request, string createdBy);
    Task<ProductDetailResponse> UpdateAsync(long productId, UpdateProductRequest request, string updatedBy);
    Task<bool> UpdateLifecycleStatusAsync(long productId, string status, string updatedBy);
    Task<bool> DeleteAsync(long productId, string updatedBy);
    Task<List<MoleculeListResponse>> GetMoleculesAsync();
    Task<List<TaxTypeListResponse>> GetTaxTypesAsync();
    Task<ChangePricesResponse> ChangePricesAsync(string hontisProductCode, ChangePricesRequest request, string updatedBy);
    Task<List<PriceHistoryResponse>> GetPriceHistoryAsync(string hontisProductCode);
    Task<CurrentPricesResponse?> GetCurrentPricesAsync(string hontisProductCode);
}


