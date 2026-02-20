using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Entities;
using HontisHSAC.Core.Interfaces;
using HontisHSAC.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(ApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UserListResponse>> GetAllUsersAsync(string? searchTerm = null)
    {
        var query = _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(u =>
                u.Username.Contains(searchTerm) ||
                u.Email.Contains(searchTerm) ||
                u.FullName.Contains(searchTerm));
        }

        var users = await query.ToListAsync();

        return users.Select(u => new UserListResponse
        {
            UserId = u.UserId,
            Username = u.Username,
            Email = u.Email,
            FullName = u.FullName,
            IsActive = u.IsActive,
            LastLoginOn = u.LastLoginOn,
            Roles = u.UserRoles
                .Where(ur => ur.IsActive && ur.Role.IsActive)
                .Select(ur => ur.Role.RoleCode)
                .ToList()
        }).ToList();
    }

    public async Task<UserDetailResponse?> GetUserByIdAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.UserId == userId);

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

        return new UserDetailResponse
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            IsActive = user.IsActive,
            LastLoginOn = user.LastLoginOn,
            CreatedOn = user.CreatedOn,
            Roles = roles,
            Permissions = permissions
        };
    }

    public async Task<UserDetailResponse> CreateUserAsync(CreateUserRequest request, string createdBy)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username || u.Email == request.Email);

        if (existingUser != null)
            throw new InvalidOperationException("Username or email already exists");

        var user = new AppUser
        {
            Username = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            IsActive = true,
            CreatedOn = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        await LogAuditEvent("USER_CREATED", createdBy, user.UserId, $"User created: {user.Username}");

        return new UserDetailResponse
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            IsActive = user.IsActive,
            LastLoginOn = user.LastLoginOn,
            CreatedOn = user.CreatedOn,
            Roles = new List<RoleDto>(),
            Permissions = new List<string>()
        };
    }

    public async Task<UserDetailResponse?> UpdateUserAsync(int userId, UpdateUserRequest request, string updatedBy)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return null;

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.UserId != userId && u.Email == request.Email);

        if (existingUser != null)
            throw new InvalidOperationException("Email already exists");

        user.Email = request.Email;
        user.FullName = request.FullName;
        user.UpdatedOn = DateTime.UtcNow;
        user.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        await LogAuditEvent("USER_UPDATED", updatedBy, user.UserId, $"User updated: {user.Username}");

        return await GetUserByIdAsync(userId);
    }

    public async Task<bool> ToggleUserActiveStatusAsync(int userId, string updatedBy)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return false;

        user.IsActive = !user.IsActive;
        user.UpdatedOn = DateTime.UtcNow;
        user.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        var action = user.IsActive ? "activated" : "deactivated";
        await LogAuditEvent($"USER_{action.ToUpper()}", updatedBy, user.UserId, $"User {action}: {user.Username}");

        return true;
    }

    public async Task<ResetPasswordResponse> ResetPasswordAsync(int userId, string resetBy)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            throw new InvalidOperationException("User not found");

        var tempPassword = GenerateTemporaryPassword();

        user.PasswordHash = _passwordHasher.HashPassword(tempPassword);
        user.UpdatedOn = DateTime.UtcNow;
        user.UpdatedBy = resetBy;

        await _context.SaveChangesAsync();

        await LogAuditEvent("PASSWORD_RESET", resetBy, user.UserId, $"Password reset for: {user.Username}");

        return new ResetPasswordResponse
        {
            TemporaryPassword = tempPassword
        };
    }

    public async Task<bool> AssignRolesToUserAsync(int userId, AssignRolesRequest request, string assignedBy)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null)
            return false;

        var existingUserRoles = user.UserRoles.ToList();
        foreach (var ur in existingUserRoles)
        {
            _context.UserRoles.Remove(ur);
        }

        foreach (var roleId in request.RoleIds)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role != null && role.IsActive)
            {
                _context.UserRoles.Add(new AppUserRole
                {
                    UserId = userId,
                    RoleId = roleId,
                    IsActive = true,
                    AssignedOn = DateTime.UtcNow,
                    AssignedBy = assignedBy
                });
            }
        }

        await _context.SaveChangesAsync();

        await LogAuditEvent("ROLES_ASSIGNED", assignedBy, user.UserId,
            $"Roles assigned to {user.Username}: {string.Join(", ", request.RoleIds)}");

        return true;
    }

    private string GenerateTemporaryPassword()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private async Task LogAuditEvent(string eventType, string actorUsername, int? targetUserId, string? eventData)
    {
        var actorUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == actorUsername);

        var auditLog = new SecurityAuditLog
        {
            EventType = eventType,
            ActorUserId = actorUser?.UserId,
            TargetUserId = targetUserId,
            EventData = eventData,
            CreatedOn = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }
}
