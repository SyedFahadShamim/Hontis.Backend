namespace HontisHSAC.Core.Entities;

public class DoctorAttributionRule
{
    public long RuleId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string RuleLevelCode { get; set; } = string.Empty;
    public string AllocationTypeCode { get; set; } = string.Empty;
    public string RuleStatusCode { get; set; } = string.Empty;
    public string? DcCode { get; set; }
    public string? CustomerCode { get; set; }
    public string? BrickCode { get; set; }
    public string? CityCode { get; set; }
    public string? RegionCode { get; set; }
    public bool AppliesToAllProducts { get; set; }
    public string? HontisProductCode { get; set; }
    public string? PercentPolicyCode { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public int Priority { get; set; } = 100;
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedOn { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public RuleLevel? RuleLevel { get; set; }
    public AllocationType? AllocationType { get; set; }
    public RuleStatus? RuleStatus { get; set; }
    public GeoBrick? Brick { get; set; }
    public GeoCity? City { get; set; }
    public GeoRegion? Region { get; set; }
    public ICollection<DoctorAttributionAllocation> Allocations { get; set; } = new List<DoctorAttributionAllocation>();
}

