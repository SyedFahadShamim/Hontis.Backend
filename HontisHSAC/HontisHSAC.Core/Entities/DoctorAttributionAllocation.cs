namespace HontisHSAC.Core.Entities;

public class DoctorAttributionAllocation
{
    public long AllocationId { get; set; }
    public long RuleId { get; set; }
    public long DoctorId { get; set; }
    public decimal? AllocationPercent { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public DoctorAttributionRule? Rule { get; set; }
    public DoctorMaster? Doctor { get; set; }
}

