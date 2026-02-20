using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface ILookupService
{
    Task<List<SpecialityLookupResponse>> GetSpecialitiesAsync();
    Task<List<DoctorStatusLookupResponse>> GetDoctorStatusesAsync();
    Task<List<GeoRegionLookupResponse>> GetGeoRegionsAsync();
    Task<List<GeoCityLookupResponse>> GetGeoCitiesAsync(string? regionCode = null);
    Task<List<GeoBrickLookupResponse>> GetGeoBricksAsync(string? cityCode = null);
}
