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
}
