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
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [RequirePermission("USER_READ")]
    public async Task<ActionResult<List<UserListResponse>>> GetAll([FromQuery] string? search = null)
    {
        var users = await _userService.GetAllUsersAsync(search);
        return Ok(users);
    }

    [HttpGet("{id}")]
    [RequirePermission("USER_READ")]
    public async Task<ActionResult<UserDetailResponse>> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    [RequirePermission("USER_CREATE")]
    public async Task<ActionResult<UserDetailResponse>> Create([FromBody] CreateUserRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var user = await _userService.CreateUserAsync(request, username);
            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [RequirePermission("USER_UPDATE")]
    public async Task<ActionResult<UserDetailResponse>> Update(int id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var user = await _userService.UpdateUserAsync(id, request, username);

            if (user == null)
                return NotFound();

            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/activate")]
    [RequirePermission("USER_ACTIVATE")]
    public async Task<IActionResult> ToggleActiveStatus(int id)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var result = await _userService.ToggleUserActiveStatusAsync(id, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "User status updated successfully" });
    }

    [HttpPost("{id}/reset-password")]
    [RequirePermission("USER_RESET_PASSWORD")]
    public async Task<ActionResult<ResetPasswordResponse>> ResetPassword(int id)
    {
        try
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
            var result = await _userService.ResetPasswordAsync(id, username);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/roles")]
    [RequirePermission("USER_ASSIGN_ROLES")]
    public async Task<IActionResult> AssignRoles(int id, [FromBody] AssignRolesRequest request)
    {
        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var result = await _userService.AssignRolesToUserAsync(id, request, username);

        if (!result)
            return NotFound();

        return Ok(new { message = "Roles assigned successfully" });
    }
}
