using HontisHSAC.API.Authorization;
using HontisHSAC.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HontisHSAC.API.Controllers;

[ApiController]
[Route("api/attribution/overview")]
[Authorize]
public class AttributionOverviewController : ControllerBase
{
    [HttpGet]
    [RequirePermission("MASTER_DOCTOR_VIEW")]
    public ActionResult<AttributionOverviewResponse> Get()
    {
        var response = new AttributionOverviewResponse
        {
            RawCount = 0,
            NormalizedCount = 0,
            MappedCount = 0,
            AreaResolvedCount = 0,
            RuleAppliedCount = 0,
            AttributedCount = 0,
            ExceptionCount = 0
        };

        return Ok(response);
    }
}

