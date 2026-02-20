namespace HontisHSAC.Application.DTOs;

public class ManufacturerListResponse
{
    public long ManufacturerId { get; set; }
    public string ManufacturerCode { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? UpdatedOn { get; set; }
}

public class ManufacturerDetailResponse
{
    public long ManufacturerId { get; set; }
    public string ManufacturerCode { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateManufacturerRequest
{
    public string ManufacturerCode { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
}

public class UpdateManufacturerRequest
{
    public string ManufacturerCode { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
}
