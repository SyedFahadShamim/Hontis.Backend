namespace HontisHSAC.Core.Entities;

public class ProductPriceHistory : TEntity
{
    public long PriceHistoryId { get; set; }
    public string HontisProductCode { get; set; } = string.Empty;
    public string PriceTypeCode { get; set; } = string.Empty;
    public decimal PriceValue { get; set; }
    public string Currency { get; set; } = "PKR";
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public string SkuPriceCode { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    public ProductMaster? Product { get; set; }
}
