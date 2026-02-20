using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/doctors")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<PagedResult<DoctorListResponse>>> GetAll([FromQuery] DoctorQueryParams queryParams)
    {
        var result = await _doctorService.GetAllAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<DoctorDetailResponse>> GetById(long id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);

        if (doctor == null)
            return NotFound();

        return Ok(doctor);
    }

    [HttpPost]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<ActionResult<DoctorDetailResponse>> Create([FromBody] CreateDoctorRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var doctor = await _doctorService.CreateAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = doctor.DoctorId }, doctor);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<ActionResult<DoctorDetailResponse>> Update(long id, [FromBody] UpdateDoctorRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var doctor = await _doctorService.UpdateAsync(id, request, username);
            return Ok(doctor);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateDoctorSystemStatusRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _doctorService.UpdateStatusAsync(id, request.Status, username);

            if (!result)
                return NotFound();

            return Ok(new { message = "Status updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/doctor-status")]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<IActionResult> UpdateDoctorStatusCode(long id, [FromBody] UpdateDoctorStatusCodeRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _doctorService.UpdateDoctorStatusCodeAsync(id, request.DoctorStatusCode, username);

            if (!result)
                return NotFound();

            return Ok(new { message = "Doctor status updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
