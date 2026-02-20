namespace HontisHSAC.Core.Entities;

public class GeoBrick
{
    public long BrickId { get; set; }
    public string BrickCode { get; set; } = string.Empty;
    public string BrickName { get; set; } = string.Empty;
    public string? CityCode { get; set; }
    public string Status { get; set; } = "Active";
    public int SortOrder { get; set; } = 0;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public GeoCity? City { get; set; }
}
