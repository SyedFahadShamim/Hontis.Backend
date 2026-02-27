namespace HontisHSAC.Core.Entities;

public class ClinicType
{
    public string ClinicTypeCode { get; set; } = string.Empty;
    public string ClinicTypeName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int? SortOrder { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

