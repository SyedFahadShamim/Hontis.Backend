namespace HontisHSAC.Application.DTOs;

public class ProductListResponse
{
    public long ProductId { get; set; }
    public string HontisProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? CategoryCode { get; set; }
    public string? CategoryName { get; set; }
    public string? ManufacturerCode { get; set; }
    public string? ManufacturerName { get; set; }
    public string? DosageFormName { get; set; }
    public decimal MrpCurrent { get; set; }
    public string LifecycleStatus { get; set; } = string.Empty;
    public string? CurrentSkuPriceCode { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public class ProductDetailResponse
{
    public long ProductId { get; set; }
    public string HontisProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? BrandName { get; set; }

    public string? DosageFormCode { get; set; }
    public string? DosageFormName { get; set; }
    public string? CategoryCode { get; set; }
    public string? CategoryName { get; set; }
    public string? ManufacturerCode { get; set; }
    public string? ManufacturerName { get; set; }
    public string? SupplierCode { get; set; }
    public string? SupplierName { get; set; }
    public string? PrimaryMoleculeCode { get; set; }
    public string? PrimaryMoleculeName { get; set; }

    public string? SalesTaxTypeCode { get; set; }
    public decimal SalesTaxValue { get; set; }
    public string? AdvIncomeTaxTypeCode { get; set; }
    public decimal AdvIncomeTaxValue { get; set; }

    public decimal MrpCurrent { get; set; }
    public decimal TradePriceCurrent { get; set; }
    public decimal DistributionPriceCurrent { get; set; }
    public decimal ProductPriceCurrent { get; set; }
    public DateTime? PriceEffectiveFrom { get; set; }

    public string LifecycleStatus { get; set; } = string.Empty;
    public string? CurrentSkuPriceCode { get; set; }

    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateProductRequest
{
    public string HontisProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? DosageFormCode { get; set; }
    public string? CategoryCode { get; set; }
    public string? ManufacturerCode { get; set; }
    public string? SupplierCode { get; set; }
    public string? PrimaryMoleculeCode { get; set; }
    public string? SalesTaxTypeCode { get; set; }
    public decimal SalesTaxValue { get; set; }
    public string? AdvIncomeTaxTypeCode { get; set; }
    public decimal AdvIncomeTaxValue { get; set; }
    public decimal MrpCurrent { get; set; }
    public decimal TradePriceCurrent { get; set; }
    public decimal DistributionPriceCurrent { get; set; }
    public decimal ProductPriceCurrent { get; set; }
    public DateTime? PriceEffectiveFrom { get; set; }
    public string LifecycleStatus { get; set; } = "Draft";
    public string? SkuPriceCode { get; set; }
}

public class UpdateProductRequest
{
    public string HontisProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? DosageFormCode { get; set; }
    public string? CategoryCode { get; set; }
    public string? ManufacturerCode { get; set; }
    public string? SupplierCode { get; set; }
    public string? PrimaryMoleculeCode { get; set; }
    public string? SalesTaxTypeCode { get; set; }
    public decimal SalesTaxValue { get; set; }
    public string? AdvIncomeTaxTypeCode { get; set; }
    public decimal AdvIncomeTaxValue { get; set; }
    public decimal MrpCurrent { get; set; }
    public decimal TradePriceCurrent { get; set; }
    public decimal DistributionPriceCurrent { get; set; }
    public decimal ProductPriceCurrent { get; set; }
    public DateTime? PriceEffectiveFrom { get; set; }
    public string LifecycleStatus { get; set; } = "Draft";
}

public class UpdateProductLifecycleRequest
{
    public string LifecycleStatus { get; set; } = string.Empty;
}

public class ChangePricesRequest
{
    public DateTime EffectiveFrom { get; set; }
    public string SkuPriceCode { get; set; } = string.Empty;
    public decimal Mrp { get; set; }
    public decimal TradePrice { get; set; }
    public decimal DistributionPrice { get; set; }
    public decimal ProductPrice { get; set; }
    public string Currency { get; set; } = "PKR";
    public string? Source { get; set; }
    public string? Notes { get; set; }
}

public class ChangePricesResponse
{
    public string HontisProductCode { get; set; } = string.Empty;
    public string SkuPriceCode { get; set; } = string.Empty;
    public decimal MrpCurrent { get; set; }
    public decimal TradePriceCurrent { get; set; }
    public decimal DistributionPriceCurrent { get; set; }
    public decimal ProductPriceCurrent { get; set; }
    public DateTime PriceEffectiveFrom { get; set; }
    public string? CurrentSkuPriceCode { get; set; }
}

public class CurrentPricesResponse
{
    public string HontisProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal MrpCurrent { get; set; }
    public decimal TradePriceCurrent { get; set; }
    public decimal DistributionPriceCurrent { get; set; }
    public decimal ProductPriceCurrent { get; set; }
    public DateTime? PriceEffectiveFrom { get; set; }
    public string? CurrentSkuPriceCode { get; set; }
}

public class PriceHistoryResponse
{
    public long PriceHistoryId { get; set; }
    public string HontisProductCode { get; set; } = string.Empty;
    public string PriceTypeCode { get; set; } = string.Empty;
    public decimal PriceValue { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public string SkuPriceCode { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
}

public class ProductQueryParams
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public string? LifecycleStatus { get; set; }
    public string? CategoryCode { get; set; }
    public string? ManufacturerCode { get; set; }
    public string? SupplierCode { get; set; }
    public string? DosageFormCode { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string? SortBy { get; set; }
    public string SortDir { get; set; } = "asc";
}

public class MoleculeListResponse
{
    public long MoleculeId { get; set; }
    public string MoleculeCode { get; set; } = string.Empty;
    public string MoleculeName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class TaxTypeListResponse
{
    public long TaxTypeId { get; set; }
    public string TaxTypeCode { get; set; } = string.Empty;
    public string TaxTypeName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

