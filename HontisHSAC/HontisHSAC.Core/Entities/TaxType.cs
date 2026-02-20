namespace HontisHSAC.Core.Entities;

public class TaxType : TEntity
{
    public long TaxTypeId { get; set; }
    public string TaxTypeCode { get; set; } = string.Empty;
    public string TaxTypeName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}


