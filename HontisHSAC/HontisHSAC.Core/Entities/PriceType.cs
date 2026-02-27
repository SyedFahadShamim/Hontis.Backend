namespace HontisHSAC.Core.Entities;

public class PriceType
{
    public string PriceTypeCode { get; set; } = string.Empty;
    public string PriceTypeName { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string Status { get; set; } = "Active";
    public int? SortOrder { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

