namespace HontisHSAC.Application.DTOs;

public class SupplierListResponse
{
    public long SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? UpdatedOn { get; set; }
}

public class SupplierDetailResponse
{
    public long SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateSupplierRequest
{
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
}

public class UpdateSupplierRequest
{
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public string Status { get; set; } = "Active";
}
