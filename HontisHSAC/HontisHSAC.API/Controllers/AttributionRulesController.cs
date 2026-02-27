using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/attribution/rules")]
[Authorize]
public class AttributionRulesController : ControllerBase
{
    private readonly IAttributionRuleService _ruleService;

    public AttributionRulesController(IAttributionRuleService ruleService)
    {
        _ruleService = ruleService;
    }

    [HttpGet]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<PagedResult<AttributionRuleListResponse>>> GetAll([FromQuery] AttributionRuleQueryParams queryParams)
    {
        var result = await _ruleService.GetRulesAsync(queryParams);
        return Ok(result);
    }

    [HttpGet("{id:long}")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<AttributionRuleDetailResponse>> GetById(long id)
    {
        var result = await _ruleService.GetRuleByIdAsync(id);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<ActionResult<AttributionRuleDetailResponse>> Create([FromBody] CreateAttributionRuleRequest request)
    {
        try
        {
            var createdBy = User.Identity?.Name;
            var result = await _ruleService.CreateRuleAsync(request, createdBy);
            return CreatedAtAction(nameof(GetById), new { id = result.RuleId }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:long}")]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<ActionResult<AttributionRuleDetailResponse>> Update(long id, [FromBody] UpdateAttributionRuleRequest request)
    {
        try
        {
            var updatedBy = User.Identity?.Name;
            var result = await _ruleService.UpdateRuleAsync(id, request, updatedBy);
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
        var deleted = await _ruleService.DeleteRuleAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpGet("{id:long}/allocations")]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public async Task<ActionResult<List<AttributionAllocationResponse>>> GetAllocations(long id)
    {
        var result = await _ruleService.GetAllocationsAsync(id);
        return Ok(result);
    }

    [HttpPost("{id:long}/allocations")]
    [RequirePermission("MASTER_DOCTOR_EDIT")]
    public async Task<ActionResult<AttributionAllocationResponse>> CreateAllocation(long id, [FromBody] CreateAttributionAllocationRequest request)
    {
        try
        {
            var createdBy = User.Identity?.Name;
            var result = await _ruleService.CreateAllocationAsync(id, request, createdBy);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

