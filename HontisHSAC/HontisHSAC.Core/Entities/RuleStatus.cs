namespace HontisHSAC.Core.Entities;

public class RuleStatus
{
    public string RuleStatusCode { get; set; } = string.Empty;
    public string RuleStatusName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int? SortOrder { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

