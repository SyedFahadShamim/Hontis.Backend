using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface ILookupService
{
    Task<List<SpecialityLookupResponse>> GetSpecialitiesAsync();
    Task<List<DoctorStatusLookupResponse>> GetDoctorStatusesAsync();
    Task<List<GeoRegionLookupResponse>> GetGeoRegionsAsync();
    Task<List<GeoCityLookupResponse>> GetGeoCitiesAsync(string? regionCode = null);
    Task<List<GeoBrickLookupResponse>> GetGeoBricksAsync(string? cityCode = null);
    Task<List<RuleLevelLookupResponse>> GetRuleLevelsAsync();
    Task<List<AllocationTypeLookupResponse>> GetAllocationTypesAsync();
    Task<List<RuleStatusLookupResponse>> GetRuleStatusesAsync();
    Task<List<PriceTypeLookupResponse>> GetPriceTypesAsync();
    Task<List<ClinicTypeLookupResponse>> GetClinicTypesAsync();
    Task<List<TaxTypeLookupResponse>> GetTaxTypeLookupsAsync();
}
