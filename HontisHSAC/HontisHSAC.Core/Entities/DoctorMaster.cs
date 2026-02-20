namespace HontisHSAC.Core.Entities;

public class DoctorMaster
{
    public long DoctorId { get; set; }
    public string DoctorCode { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string SpecialityCode { get; set; } = string.Empty;
    public string DoctorStatusCode { get; set; } = string.Empty;
    public string? PrimaryCityCode { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime? OnboardedOn { get; set; }
    public string? FirstContactBy { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public Speciality? Speciality { get; set; }
    public DoctorStatus? DoctorStatus { get; set; }
    public GeoCity? PrimaryCity { get; set; }
}
