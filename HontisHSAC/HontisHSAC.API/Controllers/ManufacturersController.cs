using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ManufacturersController : ControllerBase
{
    private readonly IManufacturerService _manufacturerService;

    public ManufacturersController(IManufacturerService manufacturerService)
    {
        _manufacturerService = manufacturerService;
    }

    [HttpGet]
    [RequirePermission("MASTER_MANUFACTURER_VIEW")]
    public async Task<ActionResult<PagedResult<ManufacturerListResponse>>> GetAll([FromQuery] ProductCategoryQueryParams queryParams)
    {
        var result = await _manufacturerService.GetAllAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [RequirePermission("MASTER_MANUFACTURER_VIEW")]
    public async Task<ActionResult<ManufacturerDetailResponse>> GetById(long id)
    {
        var manufacturer = await _manufacturerService.GetByIdAsync(id);

        if (manufacturer == null)
            return NotFound();

        return Ok(manufacturer);
    }

    [HttpPost]
    [RequirePermission("MASTER_MANUFACTURER_EDIT")]
    public async Task<ActionResult<ManufacturerDetailResponse>> Create([FromBody] CreateManufacturerRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var manufacturer = await _manufacturerService.CreateAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = manufacturer.ManufacturerId }, manufacturer);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("MASTER_MANUFACTURER_EDIT")]
    public async Task<ActionResult<ManufacturerDetailResponse>> Update(long id, [FromBody] UpdateManufacturerRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var manufacturer = await _manufacturerService.UpdateAsync(id, request, username);
            return Ok(manufacturer);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [RequirePermission("MASTER_MANUFACTURER_EDIT")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _manufacturerService.UpdateStatusAsync(id, request.Status, username);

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
    [RequirePermission("MASTER_MANUFACTURER_EDIT")]
    public async Task<IActionResult> Delete(long id)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var result = await _manufacturerService.DeleteAsync(id, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "Manufacturer deleted successfully" });
    }
}
