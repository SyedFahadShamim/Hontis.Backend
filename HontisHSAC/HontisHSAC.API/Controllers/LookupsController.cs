using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/lookups")]
[Authorize]
public class LookupsController : ControllerBase
{
    private readonly ILookupService _lookupService;

    public LookupsController(ILookupService lookupService)
    {
        _lookupService = lookupService;
    }

    [HttpGet("specialities")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<SpecialityLookupResponse>>> GetSpecialities()
    {
        var result = await _lookupService.GetSpecialitiesAsync();
        return Ok(result);
    }

    [HttpGet("doctor-statuses")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<DoctorStatusLookupResponse>>> GetDoctorStatuses()
    {
        var result = await _lookupService.GetDoctorStatusesAsync();
        return Ok(result);
    }

    [HttpGet("geo-regions")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<GeoRegionLookupResponse>>> GetGeoRegions()
    {
        var result = await _lookupService.GetGeoRegionsAsync();
        return Ok(result);
    }

    [HttpGet("geo-cities")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<GeoCityLookupResponse>>> GetGeoCities([FromQuery] string? regionCode = null)
    {
        var result = await _lookupService.GetGeoCitiesAsync(regionCode);
        return Ok(result);
    }

    [HttpGet("geo-bricks")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<GeoBrickLookupResponse>>> GetGeoBricks([FromQuery] string? cityCode = null)
    {
        var result = await _lookupService.GetGeoBricksAsync(cityCode);
        return Ok(result);
    }

    [HttpGet("rule-levels")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<RuleLevelLookupResponse>>> GetRuleLevels()
    {
        var result = await _lookupService.GetRuleLevelsAsync();
        return Ok(result);
    }

    [HttpGet("allocation-types")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<AllocationTypeLookupResponse>>> GetAllocationTypes()
    {
        var result = await _lookupService.GetAllocationTypesAsync();
        return Ok(result);
    }

    [HttpGet("rule-statuses")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<RuleStatusLookupResponse>>> GetRuleStatuses()
    {
        var result = await _lookupService.GetRuleStatusesAsync();
        return Ok(result);
    }

    [HttpGet("price-types")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<PriceTypeLookupResponse>>> GetPriceTypes()
    {
        var result = await _lookupService.GetPriceTypesAsync();
        return Ok(result);
    }

    [HttpGet("clinic-types")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<ClinicTypeLookupResponse>>> GetClinicTypes()
    {
        var result = await _lookupService.GetClinicTypesAsync();
        return Ok(result);
    }

    [HttpGet("tax-types-lookup")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<TaxTypeLookupResponse>>> GetTaxTypeLookups()
    {
        var result = await _lookupService.GetTaxTypeLookupsAsync();
        return Ok(result);
    }
}
