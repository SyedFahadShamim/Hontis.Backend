namespace HontisHSAC.Application.DTOs;

public class DoctorListResponse
{
    public long DoctorId { get; set; }
    public string DoctorCode { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string SpecialityCode { get; set; } = string.Empty;
    public string? SpecialityName { get; set; }
    public string DoctorStatusCode { get; set; } = string.Empty;
    public string? DoctorStatusName { get; set; }
    public string? PrimaryCityCode { get; set; }
    public string? PrimaryCityName { get; set; }
    public string? Phone { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? UpdatedOn { get; set; }
}

public class DoctorDetailResponse
{
    public long DoctorId { get; set; }
    public string DoctorCode { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string SpecialityCode { get; set; } = string.Empty;
    public string? SpecialityName { get; set; }
    public string DoctorStatusCode { get; set; } = string.Empty;
    public string? DoctorStatusName { get; set; }
    public string? PrimaryCityCode { get; set; }
    public string? PrimaryCityName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime? OnboardedOn { get; set; }
    public string? FirstContactBy { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CreateDoctorRequest
{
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
}

public class UpdateDoctorRequest
{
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
}

public class UpdateDoctorSystemStatusRequest
{
    public string Status { get; set; } = string.Empty;
}

public class UpdateDoctorStatusCodeRequest
{
    public string DoctorStatusCode { get; set; } = string.Empty;
}

public class DoctorQueryParams
{
    public string? Search { get; set; }
    public string? DoctorStatusCode { get; set; }
    public string? SpecialityCode { get; set; }
    public string? CityCode { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
    public string SortDir { get; set; } = "asc";
}

public class SpecialityLookupResponse
{
    public string SpecialityCode { get; set; } = string.Empty;
    public string SpecialityName { get; set; } = string.Empty;
}

public class DoctorStatusLookupResponse
{
    public string DoctorStatusCode { get; set; } = string.Empty;
    public string DoctorStatusName { get; set; } = string.Empty;
}

public class GeoRegionLookupResponse
{
    public string RegionCode { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
}

public class GeoCityLookupResponse
{
    public string CityCode { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string? RegionCode { get; set; }
}

public class GeoBrickLookupResponse
{
    public string BrickCode { get; set; } = string.Empty;
    public string BrickName { get; set; } = string.Empty;
    public string? CityCode { get; set; }
}
