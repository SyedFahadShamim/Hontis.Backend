namespace HontisHSAC.Application.DTOs;

public class RuleLevelLookupResponse
{
    public string RuleLevelCode { get; set; } = string.Empty;
    public string RuleLevelName { get; set; } = string.Empty;
}

public class AllocationTypeLookupResponse
{
    public string AllocationTypeCode { get; set; } = string.Empty;
    public string AllocationTypeName { get; set; } = string.Empty;
}

public class RuleStatusLookupResponse
{
    public string RuleStatusCode { get; set; } = string.Empty;
    public string RuleStatusName { get; set; } = string.Empty;
}

public class PriceTypeLookupResponse
{
    public string PriceTypeCode { get; set; } = string.Empty;
    public string PriceTypeName { get; set; } = string.Empty;
}

public class ClinicTypeLookupResponse
{
    public string ClinicTypeCode { get; set; } = string.Empty;
    public string ClinicTypeName { get; set; } = string.Empty;
}

public class TaxTypeLookupResponse
{
    public string TaxTypeCode { get; set; } = string.Empty;
    public string TaxTypeName { get; set; } = string.Empty;
}

public class AttributionRuleListResponse
{
    public long RuleId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string RuleLevelCode { get; set; } = string.Empty;
    public string AllocationTypeCode { get; set; } = string.Empty;
    public string RuleStatusCode { get; set; } = string.Empty;
    public string? DcCode { get; set; }
    public string? CustomerCode { get; set; }
    public string? BrickCode { get; set; }
    public string? CityCode { get; set; }
    public string? RegionCode { get; set; }
    public bool AppliesToAllProducts { get; set; }
    public string? HontisProductCode { get; set; }
    public string? PercentPolicyCode { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public int Priority { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedOn { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public class AttributionRuleDetailResponse : AttributionRuleListResponse
{
    public string? Notes { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public List<AttributionAllocationResponse> Allocations { get; set; } = new();
}

public class AttributionAllocationResponse
{
    public long AllocationId { get; set; }
    public long RuleId { get; set; }
    public long DoctorId { get; set; }
    public string? DoctorCode { get; set; }
    public string? DoctorName { get; set; }
    public decimal? AllocationPercent { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? CreatedBy { get; set; }
}

public class AttributionRuleQueryParams
{
    public string? Search { get; set; }
    public string? RuleLevelCode { get; set; }
    public string? AllocationTypeCode { get; set; }
    public string? RuleStatusCode { get; set; }
    public string? ProductCode { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
    public string SortDir { get; set; } = "asc";
}

public class AttributionOverviewResponse
{
    public int RawCount { get; set; }
    public int NormalizedCount { get; set; }
    public int MappedCount { get; set; }
    public int AreaResolvedCount { get; set; }
    public int RuleAppliedCount { get; set; }
    public int AttributedCount { get; set; }
    public int ExceptionCount { get; set; }
}

public class CreateAttributionRuleRequest
{
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string RuleLevelCode { get; set; } = string.Empty;
    public string AllocationTypeCode { get; set; } = string.Empty;
    public string RuleStatusCode { get; set; } = string.Empty;
    public string? DcCode { get; set; }
    public string? CustomerCode { get; set; }
    public string? BrickCode { get; set; }
    public string? CityCode { get; set; }
    public string? RegionCode { get; set; }
    public bool AppliesToAllProducts { get; set; }
    public string? HontisProductCode { get; set; }
    public string? PercentPolicyCode { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public int Priority { get; set; } = 100;
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedOn { get; set; }
    public string? Notes { get; set; }
}

public class UpdateAttributionRuleRequest : CreateAttributionRuleRequest
{
}

public class CreateAttributionAllocationRequest
{
    public long DoctorId { get; set; }
    public decimal? AllocationPercent { get; set; }
    public string? Notes { get; set; }
}

public class UpdateAttributionAllocationRequest
{
    public decimal? AllocationPercent { get; set; }
    public string? Notes { get; set; }
}

