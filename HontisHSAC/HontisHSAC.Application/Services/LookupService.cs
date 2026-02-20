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
}
