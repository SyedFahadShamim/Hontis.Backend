namespace HontisHSAC.Core.Entities;

public class Supplier : TEntity
{
    public long SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}
