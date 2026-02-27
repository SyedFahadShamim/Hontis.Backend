using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class LookupService : ILookupService
{
    private readonly ApplicationDbContext _context;

    public LookupService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SpecialityLookupResponse>> GetSpecialitiesAsync()
    {
        return await _context.Specialities
            .Where(s => s.Status == "Active")
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.SpecialityName)
            .Select(s => new SpecialityLookupResponse
            {
                SpecialityCode = s.SpecialityCode,
                SpecialityName = s.SpecialityName
            })
            .ToListAsync();
    }

    public async Task<List<DoctorStatusLookupResponse>> GetDoctorStatusesAsync()
    {
        return await _context.DoctorStatuses
            .Where(s => s.Status == "Active")
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.DoctorStatusName)
            .Select(s => new DoctorStatusLookupResponse
            {
                DoctorStatusCode = s.DoctorStatusCode,
                DoctorStatusName = s.DoctorStatusName
            })
            .ToListAsync();
    }

    public async Task<List<GeoRegionLookupResponse>> GetGeoRegionsAsync()
    {
        return await _context.GeoRegions
            .Where(r => r.Status == "Active")
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.RegionName)
            .Select(r => new GeoRegionLookupResponse
            {
                RegionCode = r.RegionCode,
                RegionName = r.RegionName
            })
            .ToListAsync();
    }

    public async Task<List<GeoCityLookupResponse>> GetGeoCitiesAsync(string? regionCode = null)
    {
        var query = _context.GeoCities
            .Where(c => c.Status == "Active")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(regionCode))
            query = query.Where(c => c.RegionCode == regionCode);

        return await query
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.CityName)
            .Select(c => new GeoCityLookupResponse
            {
                CityCode = c.CityCode,
                CityName = c.CityName,
                RegionCode = c.RegionCode
            })
            .ToListAsync();
    }

    public async Task<List<GeoBrickLookupResponse>> GetGeoBricksAsync(string? cityCode = null)
    {
        var query = _context.GeoBricks
            .Where(b => b.Status == "Active")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(cityCode))
            query = query.Where(b => b.CityCode == cityCode);

        return await query
            .OrderBy(b => b.SortOrder)
            .ThenBy(b => b.BrickName)
            .Select(b => new GeoBrickLookupResponse
            {
                BrickCode = b.BrickCode,
                BrickName = b.BrickName,
                CityCode = b.CityCode
            })
            .ToListAsync();
    }

    public async Task<List<RuleLevelLookupResponse>> GetRuleLevelsAsync()
    {
        return await _context.RuleLevels
            .Where(r => r.Status == "Active")
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.RuleLevelName)
            .Select(r => new RuleLevelLookupResponse
            {
                RuleLevelCode = r.RuleLevelCode,
                RuleLevelName = r.RuleLevelName
            })
            .ToListAsync();
    }

    public async Task<List<AllocationTypeLookupResponse>> GetAllocationTypesAsync()
    {
        return await _context.AllocationTypes
            .Where(a => a.Status == "Active")
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.AllocationTypeName)
            .Select(a => new AllocationTypeLookupResponse
            {
                AllocationTypeCode = a.AllocationTypeCode,
                AllocationTypeName = a.AllocationTypeName
            })
            .ToListAsync();
    }

    public async Task<List<RuleStatusLookupResponse>> GetRuleStatusesAsync()
    {
        return await _context.RuleStatuses
            .Where(r => r.Status == "Active")
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.RuleStatusName)
            .Select(r => new RuleStatusLookupResponse
            {
                RuleStatusCode = r.RuleStatusCode,
                RuleStatusName = r.RuleStatusName
            })
            .ToListAsync();
    }

    public async Task<List<PriceTypeLookupResponse>> GetPriceTypesAsync()
    {
        return await _context.PriceTypes
            .Where(p => p.Status == "Active")
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.PriceTypeName)
            .Select(p => new PriceTypeLookupResponse
            {
                PriceTypeCode = p.PriceTypeCode,
                PriceTypeName = p.PriceTypeName
            })
            .ToListAsync();
    }

    public async Task<List<ClinicTypeLookupResponse>> GetClinicTypesAsync()
    {
        return await _context.ClinicTypes
            .Where(c => c.Status == "Active")
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.ClinicTypeName)
            .Select(c => new ClinicTypeLookupResponse
            {
                ClinicTypeCode = c.ClinicTypeCode,
                ClinicTypeName = c.ClinicTypeName
            })
            .ToListAsync();
    }

    public async Task<List<TaxTypeLookupResponse>> GetTaxTypeLookupsAsync()
    {
        return await _context.TaxTypeLookups
            .Where(t => t.Status == "Active")
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.TaxTypeName)
            .Select(t => new TaxTypeLookupResponse
            {
                TaxTypeCode = t.TaxTypeCode,
                TaxTypeName = t.TaxTypeName
            })
            .ToListAsync();
    }
}
