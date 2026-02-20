namespace HontisHSAC.Core.Entities;

public class GeoRegion
{
    public long RegionId { get; set; }
    public string RegionCode { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
    public int SortOrder { get; set; } = 0;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<GeoCity> Cities { get; set; } = new List<GeoCity>();
}
