namespace HontisHSAC.Application.DTOs;

public class DosageFormListResponse
{
    public long DosageFormId { get; set; }
    public string DosageFormCode { get; set; } = string.Empty;
    public string DosageFormName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? UpdatedOn { get; set; }
}

public class DosageFormDetailResponse
{
    public long DosageFormId { get; set; }
    public string DosageFormCode { get; set; } = string.Empty;
    public string DosageFormName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateDosageFormRequest
{
    public string DosageFormCode { get; set; } = string.Empty;
    public string DosageFormName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
}

public class UpdateDosageFormRequest
{
    public string DosageFormCode { get; set; } = string.Empty;
    public string DosageFormName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
}
