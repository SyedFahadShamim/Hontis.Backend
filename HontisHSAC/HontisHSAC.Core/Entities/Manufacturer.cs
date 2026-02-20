namespace HontisHSAC.Core.Entities;

public class Manufacturer : TEntity
{
    public long ManufacturerId { get; set; }
    public string ManufacturerCode { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}
