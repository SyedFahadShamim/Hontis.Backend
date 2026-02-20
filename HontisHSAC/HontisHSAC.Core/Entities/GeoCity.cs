namespace HontisHSAC.Core.Entities;

public class GeoCity
{
    public long CityId { get; set; }
    public string CityCode { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string? RegionCode { get; set; }
    public string Status { get; set; } = "Active";
    public int SortOrder { get; set; } = 0;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public GeoRegion? Region { get; set; }
    public ICollection<GeoBrick> Bricks { get; set; } = new List<GeoBrick>();
}
