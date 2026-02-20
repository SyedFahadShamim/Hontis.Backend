namespace HontisHSAC.Core.Entities;

public class DoctorStatus
{
    public long DoctorStatusId { get; set; }
    public string DoctorStatusCode { get; set; } = string.Empty;
    public string DoctorStatusName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int SortOrder { get; set; } = 0;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}
