using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/attribution/allocations")]
[Authorize]
public class AttributionAllocationsController : ControllerBase
{
    private readonly IAttributionRuleService _ruleService;

    public AttributionAllocationsController(IAttributionRuleService ruleService)
    {
        _ruleService = ruleService;
    }

    [HttpPut("{id:long}")]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<ActionResult<AttributionAllocationResponse>> Update(long id, [FromBody] UpdateAttributionAllocationRequest request)
    {
        try
        {
            var result = await _ruleService.UpdateAllocationAsync(id, request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:long}")]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<ActionResult> Delete(long id)
    {
        try
        {
            var deleted = await _ruleService.DeleteAllocationAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

