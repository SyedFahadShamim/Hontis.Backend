using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IAttributionRuleService
{
    Task<PagedResult<AttributionRuleListResponse>> GetRulesAsync(AttributionRuleQueryParams queryParams);
    Task<AttributionRuleDetailResponse?> GetRuleByIdAsync(long ruleId);
    Task<AttributionRuleDetailResponse> CreateRuleAsync(CreateAttributionRuleRequest request, string? createdBy);
    Task<AttributionRuleDetailResponse?> UpdateRuleAsync(long ruleId, UpdateAttributionRuleRequest request, string? updatedBy);
    Task<bool> DeleteRuleAsync(long ruleId);
    Task<List<AttributionAllocationResponse>> GetAllocationsAsync(long ruleId);
    Task<AttributionAllocationResponse> CreateAllocationAsync(long ruleId, CreateAttributionAllocationRequest request, string? createdBy);
    Task<AttributionAllocationResponse?> UpdateAllocationAsync(long allocationId, UpdateAttributionAllocationRequest request);
    Task<bool> DeleteAllocationAsync(long allocationId);
}

