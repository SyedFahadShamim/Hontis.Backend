namespace HontisHSAC.Core.Entities;

public class DosageForm : TEntity
{
    public long DosageFormId { get; set; }
    public string DosageFormCode { get; set; } = string.Empty;
    public string DosageFormName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}
