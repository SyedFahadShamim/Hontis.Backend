namespace HontisHSAC.Core.Entities;

public class ProductMaster : TEntity
{
    public long ProductId { get; set; }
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
    public string? CurrentSkuPriceCode { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public DosageForm? DosageForm { get; set; }
    public ProductCategory? Category { get; set; }
    public Manufacturer? Manufacturer { get; set; }
    public Supplier? Supplier { get; set; }
    public Molecule? PrimaryMolecule { get; set; }
    public TaxType? SalesTaxType { get; set; }
    public TaxType? AdvIncomeTaxType { get; set; }
}


