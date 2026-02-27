namespace HontisHSAC.Core.Entities;

public class RuleLevel
{
    public string RuleLevelCode { get; set; } = string.Empty;
    public string RuleLevelName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int? SortOrder { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

