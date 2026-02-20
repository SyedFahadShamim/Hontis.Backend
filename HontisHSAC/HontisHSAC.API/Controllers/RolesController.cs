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
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    [RequirePermission("ROLE_READ")]
    public async Task<ActionResult<List<RoleResponse>>> GetAll()
    {
        var roles = await _roleService.GetAllRolesAsync();
        return Ok(roles);
    }

    [HttpGet("{id}")]
    [RequirePermission("ROLE_READ")]
    public async Task<ActionResult<RoleDetailResponse>> GetById(int id)
    {
        var role = await _roleService.GetRoleByIdAsync(id);

        if (role == null)
            return NotFound();

        return Ok(role);
    }

    [HttpPost]
    [RequirePermission("ROLE_CREATE")]
    public async Task<ActionResult<RoleDetailResponse>> Create([FromBody] CreateRoleRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var role = await _roleService.CreateRoleAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = role.RoleId }, role);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("ROLE_UPDATE")]
    public async Task<ActionResult<RoleDetailResponse>> Update(int id, [FromBody] UpdateRoleRequest request)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var role = await _roleService.UpdateRoleAsync(id, request, username);

        if (role == null)
            return NotFound();

        return Ok(role);
    }

    [HttpDelete("{id}")]
    [RequirePermission("ROLE_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var result = await _roleService.DeleteRoleAsync(id);

            if (!result)
                return NotFound();

            return Ok(new { message = "Role deleted successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/permissions")]
    [RequirePermission("ROLE_ASSIGN_PERMISSIONS")]
    public async Task<IActionResult> AssignPermissions(int id, [FromBody] AssignPermissionsRequest request)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var result = await _roleService.AssignPermissionsToRoleAsync(id, request, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "Permissions assigned successfully" });
    }
}
