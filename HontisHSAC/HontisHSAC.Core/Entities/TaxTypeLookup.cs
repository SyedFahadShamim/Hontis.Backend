namespace HontisHSAC.Core.Entities;

public class TaxTypeLookup
{
    public string TaxTypeCode { get; set; } = string.Empty;
    public string TaxTypeName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int? SortOrder { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

