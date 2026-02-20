using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Entities;
using HontisHSAC.Core.Interfaces;
using HontisHSAC.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthenticationService(
        ApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u =>
                (u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail)
                && u.IsActive);

        if (user == null)
        {
            await LogAuditEvent("LOGIN_FAILED", null, null, $"Invalid credentials for: {request.UsernameOrEmail}");
            return null;
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            await LogAuditEvent("LOGIN_FAILED", user.UserId, null, "Invalid password");
            return null;
        }

        user.LastLoginOn = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var roles = user.UserRoles
            .Where(ur => ur.IsActive && ur.Role.IsActive)
            .Select(ur => ur.Role.RoleCode)
            .Distinct()
            .ToList();

        var permissions = user.UserRoles
            .Where(ur => ur.IsActive && ur.Role.IsActive)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.IsActive && rp.Permission.IsActive)
            .Select(rp => rp.Permission.PermissionCode)
            .Distinct()
            .ToList();

        var token = _jwtTokenService.GenerateToken(user, roles, permissions);

        await LogAuditEvent("LOGIN_SUCCESS", user.UserId, null, "Successful login");

        return new LoginResponse
        {
            Token = token,
            ExpiresIn = 28800,
            User = new UserInfo
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                IsActive = user.IsActive,
                LastLoginOn = user.LastLoginOn
            },
            Roles = roles,
            Permissions = permissions
        };
    }

    public async Task<UserProfileResponse?> GetCurrentUserProfileAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive);

        if (user == null)
            return null;

        var roles = user.UserRoles
            .Where(ur => ur.IsActive && ur.Role.IsActive)
            .Select(ur => new RoleDto
            {
                RoleId = ur.Role.RoleId,
                RoleCode = ur.Role.RoleCode,
                RoleName = ur.Role.RoleName
            })
            .ToList();

        var permissions = user.UserRoles
            .Where(ur => ur.IsActive && ur.Role.IsActive)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Where(rp => rp.IsActive && rp.Permission.IsActive)
            .Select(rp => rp.Permission.PermissionCode)
            .Distinct()
            .ToList();

        return new UserProfileResponse
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            IsActive = user.IsActive,
            LastLoginOn = user.LastLoginOn,
            Roles = roles,
            Permissions = permissions
        };
    }

    public async Task LogoutAsync(int userId)
    {
        await LogAuditEvent("LOGOUT", userId, null, "User logged out");
    }

    private async Task LogAuditEvent(string eventType, int? actorUserId, int? targetUserId, string? eventData)
    {
        var auditLog = new SecurityAuditLog
        {
            EventType = eventType,
            ActorUserId = actorUserId,
            TargetUserId = targetUserId,
            EventData = eventData,
            CreatedOn = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }
}
