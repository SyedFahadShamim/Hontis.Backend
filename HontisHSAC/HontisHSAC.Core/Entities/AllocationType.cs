namespace HontisHSAC.Core.Entities;

public class AllocationType
{
    public string AllocationTypeCode { get; set; } = string.Empty;
    public string AllocationTypeName { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string Status { get; set; } = "Active";
    public int? SortOrder { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

