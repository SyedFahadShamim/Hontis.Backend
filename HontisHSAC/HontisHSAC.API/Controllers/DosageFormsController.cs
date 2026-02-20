using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/dosage-forms")]
[Authorize]
public class DosageFormsController : ControllerBase
{
    private readonly IDosageFormService _dosageFormService;

    public DosageFormsController(IDosageFormService dosageFormService)
    {
        _dosageFormService = dosageFormService;
    }

    [HttpGet]
    [RequirePermission("MASTER_DOSAGEFORM_VIEW")]
    public async Task<ActionResult<PagedResult<DosageFormListResponse>>> GetAll([FromQuery] ProductCategoryQueryParams queryParams)
    {
        var result = await _dosageFormService.GetAllAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [RequirePermission("MASTER_DOSAGEFORM_VIEW")]
    public async Task<ActionResult<DosageFormDetailResponse>> GetById(long id)
    {
        var dosageForm = await _dosageFormService.GetByIdAsync(id);

        if (dosageForm == null)
            return NotFound();

        return Ok(dosageForm);
    }

    [HttpPost]
    [RequirePermission("MASTER_DOSAGEFORM_EDIT")]
    public async Task<ActionResult<DosageFormDetailResponse>> Create([FromBody] CreateDosageFormRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var dosageForm = await _dosageFormService.CreateAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = dosageForm.DosageFormId }, dosageForm);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("MASTER_DOSAGEFORM_EDIT")]
    public async Task<ActionResult<DosageFormDetailResponse>> Update(long id, [FromBody] UpdateDosageFormRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var dosageForm = await _dosageFormService.UpdateAsync(id, request, username);
            return Ok(dosageForm);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [RequirePermission("MASTER_DOSAGEFORM_EDIT")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _dosageFormService.UpdateStatusAsync(id, request.Status, username);

            if (!result)
                return NotFound();

            return Ok(new { message = "Status updated successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [RequirePermission("MASTER_DOSAGEFORM_EDIT")]
    public async Task<IActionResult> Delete(long id)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var result = await _dosageFormService.DeleteAsync(id, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "Dosage form deleted successfully" });
    }
}
