using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class AttributionRuleService : IAttributionRuleService
{
    private readonly ApplicationDbContext _context;

    public AttributionRuleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<AttributionRuleListResponse>> GetRulesAsync(AttributionRuleQueryParams queryParams)
    {
        var query = _context.DoctorAttributionRules.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var term = queryParams.Search.Trim();
            query = query.Where(r => r.RuleCode.Contains(term) || r.RuleName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.RuleLevelCode))
            query = query.Where(r => r.RuleLevelCode == queryParams.RuleLevelCode);

        if (!string.IsNullOrWhiteSpace(queryParams.AllocationTypeCode))
            query = query.Where(r => r.AllocationTypeCode == queryParams.AllocationTypeCode);

        if (!string.IsNullOrWhiteSpace(queryParams.RuleStatusCode))
            query = query.Where(r => r.RuleStatusCode == queryParams.RuleStatusCode);

        if (!string.IsNullOrWhiteSpace(queryParams.ProductCode))
            query = query.Where(r => r.HontisProductCode == queryParams.ProductCode);

        query = ApplySorting(query, queryParams.SortBy, queryParams.SortDir);

        var totalCount = await query.CountAsync();
        var page = Math.Max(1, queryParams.Page);
        var pageSize = Math.Max(1, queryParams.PageSize);

        var rules = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new AttributionRuleListResponse
            {
                RuleId = r.RuleId,
                RuleCode = r.RuleCode,
                RuleName = r.RuleName,
                RuleLevelCode = r.RuleLevelCode,
                AllocationTypeCode = r.AllocationTypeCode,
                RuleStatusCode = r.RuleStatusCode,
                DcCode = r.DcCode,
                CustomerCode = r.CustomerCode,
                BrickCode = r.BrickCode,
                CityCode = r.CityCode,
                RegionCode = r.RegionCode,
                AppliesToAllProducts = r.AppliesToAllProducts,
                HontisProductCode = r.HontisProductCode,
                PercentPolicyCode = r.PercentPolicyCode,
                EffectiveFrom = r.EffectiveFrom,
                EffectiveTo = r.EffectiveTo,
                Priority = r.Priority,
                ApprovedBy = r.ApprovedBy,
                ApprovedOn = r.ApprovedOn,
                CreatedOn = r.CreatedOn,
                UpdatedOn = r.UpdatedOn
            })
            .ToListAsync();

        return new PagedResult<AttributionRuleListResponse>
        {
            Items = rules,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AttributionRuleDetailResponse?> GetRuleByIdAsync(long ruleId)
    {
        var rule = await _context.DoctorAttributionRules
            .Include(r => r.Allocations)
            .ThenInclude(a => a.Doctor)
            .FirstOrDefaultAsync(r => r.RuleId == ruleId);

        if (rule == null)
            return null;

        return MapToDetail(rule);
    }

    public async Task<AttributionRuleDetailResponse> CreateRuleAsync(CreateAttributionRuleRequest request, string? createdBy)
    {
        ValidateRuleRequest(request);

        var rule = new DoctorAttributionRule
        {
            RuleCode = request.RuleCode.Trim(),
            RuleName = request.RuleName.Trim(),
            RuleLevelCode = request.RuleLevelCode,
            AllocationTypeCode = request.AllocationTypeCode,
            RuleStatusCode = request.RuleStatusCode,
            DcCode = request.DcCode,
            CustomerCode = request.CustomerCode,
            BrickCode = request.BrickCode,
            CityCode = request.CityCode,
            RegionCode = request.RegionCode,
            AppliesToAllProducts = request.AppliesToAllProducts,
            HontisProductCode = request.HontisProductCode,
            PercentPolicyCode = request.PercentPolicyCode,
            EffectiveFrom = request.EffectiveFrom,
            EffectiveTo = request.EffectiveTo,
            Priority = request.Priority,
            ApprovedBy = request.ApprovedBy,
            ApprovedOn = request.ApprovedOn,
            Notes = request.Notes,
            CreatedOn = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        if (rule.RuleStatusCode == "RS-APPROVED")
            throw new InvalidOperationException("Cannot approve a rule without allocations. Save as Draft, add allocations, then approve.");

        _context.DoctorAttributionRules.Add(rule);
        await _context.SaveChangesAsync();

        return MapToDetail(rule);
    }

    public async Task<AttributionRuleDetailResponse?> UpdateRuleAsync(long ruleId, UpdateAttributionRuleRequest request, string? updatedBy)
    {
        ValidateRuleRequest(request);

        var rule = await _context.DoctorAttributionRules.FirstOrDefaultAsync(r => r.RuleId == ruleId);
        if (rule == null)
            return null;

        rule.RuleCode = request.RuleCode.Trim();
        rule.RuleName = request.RuleName.Trim();
        rule.RuleLevelCode = request.RuleLevelCode;
        rule.AllocationTypeCode = request.AllocationTypeCode;
        rule.RuleStatusCode = request.RuleStatusCode;
        rule.DcCode = request.DcCode;
        rule.CustomerCode = request.CustomerCode;
        rule.BrickCode = request.BrickCode;
        rule.CityCode = request.CityCode;
        rule.RegionCode = request.RegionCode;
        rule.AppliesToAllProducts = request.AppliesToAllProducts;
        rule.HontisProductCode = request.HontisProductCode;
        rule.PercentPolicyCode = request.PercentPolicyCode;
        rule.EffectiveFrom = request.EffectiveFrom;
        rule.EffectiveTo = request.EffectiveTo;
        rule.Priority = request.Priority;
        rule.ApprovedBy = request.ApprovedBy;
        rule.ApprovedOn = request.ApprovedOn;
        rule.Notes = request.Notes;
        rule.UpdatedOn = DateTime.UtcNow;
        rule.UpdatedBy = updatedBy;

        if (rule.RuleStatusCode == "RS-APPROVED")
        {
            await EnsureNoOverlapsAsync(rule, rule.RuleId);
            await ValidateAllocationsAsync(rule);
        }

        await _context.SaveChangesAsync();

        return MapToDetail(rule);
    }

    public async Task<bool> DeleteRuleAsync(long ruleId)
    {
        var rule = await _context.DoctorAttributionRules.FirstOrDefaultAsync(r => r.RuleId == ruleId);
        if (rule == null)
            return false;

        _context.DoctorAttributionRules.Remove(rule);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<AttributionAllocationResponse>> GetAllocationsAsync(long ruleId)
    {
        return await _context.DoctorAttributionAllocations
            .Include(a => a.Doctor)
            .Where(a => a.RuleId == ruleId)
            .OrderByDescending(a => a.AllocationPercent)
            .Select(a => new AttributionAllocationResponse
            {
                AllocationId = a.AllocationId,
                RuleId = a.RuleId,
                DoctorId = a.DoctorId,
                DoctorCode = a.Doctor!.DoctorCode,
                DoctorName = a.Doctor!.DoctorName,
                AllocationPercent = a.AllocationPercent,
                Notes = a.Notes,
                CreatedOn = a.CreatedOn,
                CreatedBy = a.CreatedBy
            })
            .ToListAsync();
    }

    public async Task<AttributionAllocationResponse> CreateAllocationAsync(long ruleId, CreateAttributionAllocationRequest request, string? createdBy)
    {
        var rule = await _context.DoctorAttributionRules.FirstOrDefaultAsync(r => r.RuleId == ruleId);
        if (rule == null)
            throw new InvalidOperationException("Rule not found.");

        await ValidateAllocationChangeAsync(rule, request.DoctorId, request.AllocationPercent, null);

        var allocation = new DoctorAttributionAllocation
        {
            RuleId = ruleId,
            DoctorId = request.DoctorId,
            AllocationPercent = request.AllocationPercent,
            Notes = request.Notes,
            CreatedOn = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _context.DoctorAttributionAllocations.Add(allocation);
        await _context.SaveChangesAsync();

        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorId == allocation.DoctorId);

        return new AttributionAllocationResponse
        {
            AllocationId = allocation.AllocationId,
            RuleId = allocation.RuleId,
            DoctorId = allocation.DoctorId,
            DoctorCode = doctor?.DoctorCode,
            DoctorName = doctor?.DoctorName,
            AllocationPercent = allocation.AllocationPercent,
            Notes = allocation.Notes,
            CreatedOn = allocation.CreatedOn,
            CreatedBy = allocation.CreatedBy
        };
    }

    public async Task<AttributionAllocationResponse?> UpdateAllocationAsync(long allocationId, UpdateAttributionAllocationRequest request)
    {
        var allocation = await _context.DoctorAttributionAllocations
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.AllocationId == allocationId);

        if (allocation == null)
            return null;

        var rule = await _context.DoctorAttributionRules.FirstOrDefaultAsync(r => r.RuleId == allocation.RuleId);
        if (rule == null)
            throw new InvalidOperationException("Rule not found.");

        await ValidateAllocationChangeAsync(rule, allocation.DoctorId, request.AllocationPercent, allocation.AllocationId);

        allocation.AllocationPercent = request.AllocationPercent;
        allocation.Notes = request.Notes;
        allocation.UpdatedOn = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new AttributionAllocationResponse
        {
            AllocationId = allocation.AllocationId,
            RuleId = allocation.RuleId,
            DoctorId = allocation.DoctorId,
            DoctorCode = allocation.Doctor?.DoctorCode,
            DoctorName = allocation.Doctor?.DoctorName,
            AllocationPercent = allocation.AllocationPercent,
            Notes = allocation.Notes,
            CreatedOn = allocation.CreatedOn,
            CreatedBy = allocation.CreatedBy
        };
    }

    public async Task<bool> DeleteAllocationAsync(long allocationId)
    {
        var allocation = await _context.DoctorAttributionAllocations.FirstOrDefaultAsync(a => a.AllocationId == allocationId);
        if (allocation == null)
            return false;

        _context.DoctorAttributionAllocations.Remove(allocation);
        await _context.SaveChangesAsync();
        return true;
    }

    private static void ValidateRuleRequest(CreateAttributionRuleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RuleCode))
            throw new InvalidOperationException("Rule code is required.");
        if (string.IsNullOrWhiteSpace(request.RuleName))
            throw new InvalidOperationException("Rule name is required.");
        if (string.IsNullOrWhiteSpace(request.RuleLevelCode))
            throw new InvalidOperationException("Rule level is required.");
        if (string.IsNullOrWhiteSpace(request.AllocationTypeCode))
            throw new InvalidOperationException("Allocation type is required.");
        if (string.IsNullOrWhiteSpace(request.RuleStatusCode))
            throw new InvalidOperationException("Rule status is required.");
        if (request.EffectiveFrom == default)
            throw new InvalidOperationException("Effective from date is required.");
        if (request.EffectiveTo.HasValue && request.EffectiveTo.Value < request.EffectiveFrom)
            throw new InvalidOperationException("Effective to must be after Effective from.");
        if (!request.AppliesToAllProducts && string.IsNullOrWhiteSpace(request.HontisProductCode))
            throw new InvalidOperationException("Product code is required when rule does not apply to all products.");

        switch (request.RuleLevelCode)
        {
            case "RL-STORE":
                if (string.IsNullOrWhiteSpace(request.DcCode) || string.IsNullOrWhiteSpace(request.CustomerCode))
                    throw new InvalidOperationException("DC code and Customer code are required for Store level rules.");
                if (!string.IsNullOrWhiteSpace(request.BrickCode) || !string.IsNullOrWhiteSpace(request.CityCode) || !string.IsNullOrWhiteSpace(request.RegionCode))
                    throw new InvalidOperationException("Brick/City/Region must be empty for Store level rules.");
                break;
            case "RL-BRICK":
                if (string.IsNullOrWhiteSpace(request.BrickCode))
                    throw new InvalidOperationException("Brick code is required for Brick level rules.");
                if (!string.IsNullOrWhiteSpace(request.DcCode) || !string.IsNullOrWhiteSpace(request.CustomerCode) || !string.IsNullOrWhiteSpace(request.CityCode) || !string.IsNullOrWhiteSpace(request.RegionCode))
                    throw new InvalidOperationException("DC/Customer/City/Region must be empty for Brick level rules.");
                break;
            case "RL-CITY":
                if (string.IsNullOrWhiteSpace(request.CityCode))
                    throw new InvalidOperationException("City code is required for City level rules.");
                if (!string.IsNullOrWhiteSpace(request.DcCode) || !string.IsNullOrWhiteSpace(request.CustomerCode) || !string.IsNullOrWhiteSpace(request.BrickCode) || !string.IsNullOrWhiteSpace(request.RegionCode))
                    throw new InvalidOperationException("DC/Customer/Brick/Region must be empty for City level rules.");
                break;
            case "RL-REGION":
                if (string.IsNullOrWhiteSpace(request.RegionCode))
                    throw new InvalidOperationException("Region code is required for Region level rules.");
                if (!string.IsNullOrWhiteSpace(request.DcCode) || !string.IsNullOrWhiteSpace(request.CustomerCode) || !string.IsNullOrWhiteSpace(request.BrickCode) || !string.IsNullOrWhiteSpace(request.CityCode))
                    throw new InvalidOperationException("DC/Customer/Brick/City must be empty for Region level rules.");
                break;
            default:
                throw new InvalidOperationException("Invalid rule level code.");
        }

        if (request.AllocationTypeCode == "AT-PCT" && string.IsNullOrWhiteSpace(request.PercentPolicyCode))
            throw new InvalidOperationException("Percent policy is required for percentage allocation rules.");
        if (request.AllocationTypeCode != "AT-PCT" && !string.IsNullOrWhiteSpace(request.PercentPolicyCode))
            throw new InvalidOperationException("Percent policy must be empty for fixed allocation rules.");

        if (request.RuleStatusCode == "RS-APPROVED" && !request.ApprovedOn.HasValue)
            throw new InvalidOperationException("ApprovedOn date is required when approving a rule.");
    }

    private async Task EnsureNoOverlapsAsync(DoctorAttributionRule rule, long? excludeId)
    {
        var query = _context.DoctorAttributionRules
            .Where(r => r.RuleStatusCode == "RS-APPROVED")
            .AsQueryable();

        if (excludeId.HasValue)
            query = query.Where(r => r.RuleId != excludeId.Value);

        query = query.Where(r => r.RuleLevelCode == rule.RuleLevelCode);

        switch (rule.RuleLevelCode)
        {
            case "RL-STORE":
                query = query.Where(r => r.DcCode == rule.DcCode && r.CustomerCode == rule.CustomerCode);
                break;
            case "RL-BRICK":
                query = query.Where(r => r.BrickCode == rule.BrickCode);
                break;
            case "RL-CITY":
                query = query.Where(r => r.CityCode == rule.CityCode);
                break;
            case "RL-REGION":
                query = query.Where(r => r.RegionCode == rule.RegionCode);
                break;
        }

        if (!rule.AppliesToAllProducts)
            query = query.Where(r => r.AppliesToAllProducts || r.HontisProductCode == rule.HontisProductCode);

        var ruleEnd = rule.EffectiveTo ?? DateTime.MaxValue;
        query = query.Where(r =>
            r.EffectiveFrom <= ruleEnd &&
            (r.EffectiveTo == null || r.EffectiveTo >= rule.EffectiveFrom));

        var hasOverlap = await query.AnyAsync();
        if (hasOverlap)
            throw new InvalidOperationException("Overlapping approved rule detected for the same scope and product.");
    }

    private async Task ValidateAllocationsAsync(DoctorAttributionRule rule)
    {
        var allocations = await _context.DoctorAttributionAllocations
            .Include(a => a.Doctor)
            .Where(a => a.RuleId == rule.RuleId)
            .ToListAsync();

        if (allocations.Count == 0)
            throw new InvalidOperationException("Approved rules must have at least one allocation.");

        if (rule.AllocationTypeCode == "AT-PCT")
        {
            if (allocations.Any(a => !a.AllocationPercent.HasValue))
                throw new InvalidOperationException("Allocation percent is required for percentage rules.");

            var total = allocations.Sum(a => a.AllocationPercent ?? 0);
            if (total > 100)
                throw new InvalidOperationException("Allocation percentages cannot exceed 100%.");
            if (rule.PercentPolicyCode == "MUST_EQUAL_100" && total != 100)
                throw new InvalidOperationException("Percent policy requires total allocation to equal 100%.");
            if (rule.RuleLevelCode == "RL-STORE" && total != 100)
                throw new InvalidOperationException("Store level approved rules must equal 100% allocation.");
        }
        else if (allocations.Count != 1)
        {
            throw new InvalidOperationException("Fixed allocation rules must have exactly one doctor.");
        }
        else if (allocations.Any(a => a.AllocationPercent.HasValue && a.AllocationPercent != 100))
        {
            throw new InvalidOperationException("Fixed allocation rules must use 100% or leave percent empty.");
        }

        if (allocations.Any(a => a.Doctor == null || a.Doctor.Status != "Active"))
            throw new InvalidOperationException("Approved rules cannot include inactive doctors.");
    }

    private async Task ValidateAllocationChangeAsync(DoctorAttributionRule rule, long doctorId, decimal? newPercent, long? allocationId)
    {
        if (rule.AllocationTypeCode == "AT-PCT")
        {
            if (!newPercent.HasValue || newPercent <= 0)
                throw new InvalidOperationException("Allocation percent must be greater than 0.");
        }

        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        if (doctor == null)
            throw new InvalidOperationException("Doctor not found.");

        if (rule.RuleStatusCode == "RS-APPROVED" && doctor.Status != "Active")
            throw new InvalidOperationException("Cannot allocate to inactive doctor on an approved rule.");

        var allocations = await _context.DoctorAttributionAllocations
            .Where(a => a.RuleId == rule.RuleId)
            .ToListAsync();

        if (allocations.Any(a => a.DoctorId == doctorId && a.AllocationId != allocationId))
            throw new InvalidOperationException("This doctor is already allocated to the selected rule.");

        if (rule.AllocationTypeCode != "AT-PCT")
        {
            if (allocations.Count >= 1 && !allocationId.HasValue)
                throw new InvalidOperationException("Fixed allocation rules allow only one doctor.");
            if (newPercent.HasValue && newPercent != 100)
                throw new InvalidOperationException("Fixed allocation rules must use 100% or leave percent empty.");
            return;
        }

        var total = allocations.Sum(a =>
            a.AllocationId == allocationId ? (newPercent ?? 0) : (a.AllocationPercent ?? 0));
        if (allocationId == null)
            total += newPercent ?? 0;

        if (total > 100)
            throw new InvalidOperationException("Allocation percentages cannot exceed 100%.");

        if (rule.RuleStatusCode == "RS-APPROVED")
        {
            if (rule.PercentPolicyCode == "MUST_EQUAL_100" && total != 100)
                throw new InvalidOperationException("Percent policy requires total allocation to equal 100%.");
            if (rule.RuleLevelCode == "RL-STORE" && total != 100)
                throw new InvalidOperationException("Store level approved rules must equal 100% allocation.");
        }
    }

    private static IQueryable<DoctorAttributionRule> ApplySorting(IQueryable<DoctorAttributionRule> query, string? sortBy, string sortDir)
    {
        var descending = sortDir?.Equals("desc", StringComparison.OrdinalIgnoreCase) == true;
        return sortBy?.ToLowerInvariant() switch
        {
            "rulecode" => descending ? query.OrderByDescending(r => r.RuleCode) : query.OrderBy(r => r.RuleCode),
            "rulename" => descending ? query.OrderByDescending(r => r.RuleName) : query.OrderBy(r => r.RuleName),
            "effectivefrom" => descending ? query.OrderByDescending(r => r.EffectiveFrom) : query.OrderBy(r => r.EffectiveFrom),
            "priority" => descending ? query.OrderByDescending(r => r.Priority) : query.OrderBy(r => r.Priority),
            "status" => descending ? query.OrderByDescending(r => r.RuleStatusCode) : query.OrderBy(r => r.RuleStatusCode),
            _ => query.OrderByDescending(r => r.UpdatedOn ?? r.CreatedOn)
        };
    }

    private static AttributionRuleDetailResponse MapToDetail(DoctorAttributionRule rule)
    {
        return new AttributionRuleDetailResponse
        {
            RuleId = rule.RuleId,
            RuleCode = rule.RuleCode,
            RuleName = rule.RuleName,
            RuleLevelCode = rule.RuleLevelCode,
            AllocationTypeCode = rule.AllocationTypeCode,
            RuleStatusCode = rule.RuleStatusCode,
            DcCode = rule.DcCode,
            CustomerCode = rule.CustomerCode,
            BrickCode = rule.BrickCode,
            CityCode = rule.CityCode,
            RegionCode = rule.RegionCode,
            AppliesToAllProducts = rule.AppliesToAllProducts,
            HontisProductCode = rule.HontisProductCode,
            PercentPolicyCode = rule.PercentPolicyCode,
            EffectiveFrom = rule.EffectiveFrom,
            EffectiveTo = rule.EffectiveTo,
            Priority = rule.Priority,
            ApprovedBy = rule.ApprovedBy,
            ApprovedOn = rule.ApprovedOn,
            CreatedOn = rule.CreatedOn,
            UpdatedOn = rule.UpdatedOn,
            Notes = rule.Notes,
            CreatedBy = rule.CreatedBy,
            UpdatedBy = rule.UpdatedBy,
            Allocations = rule.Allocations.Select(a => new AttributionAllocationResponse
            {
                AllocationId = a.AllocationId,
                RuleId = a.RuleId,
                DoctorId = a.DoctorId,
                DoctorCode = a.Doctor?.DoctorCode,
                DoctorName = a.Doctor?.DoctorName,
                AllocationPercent = a.AllocationPercent,
                Notes = a.Notes,
                CreatedOn = a.CreatedOn,
                CreatedBy = a.CreatedBy
            }).ToList()
        };
    }
}

