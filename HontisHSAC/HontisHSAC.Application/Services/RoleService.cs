using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Entities;
using HontisHSAC.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class RoleService : IRoleService
{
    private readonly ApplicationDbContext _context;

    public RoleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoleResponse>> GetAllRolesAsync()
    {
        var roles = await _context.Roles
            .Include(r => r.UserRoles)
            .ToListAsync();

        return roles.Select(r => new RoleResponse
        {
            RoleId = r.RoleId,
            RoleCode = r.RoleCode,
            RoleName = r.RoleName,
            Description = r.Description,
            IsActive = r.IsActive,
            UserCount = r.UserRoles.Count(ur => ur.IsActive)
        }).ToList();
    }

    public async Task<RoleDetailResponse?> GetRoleByIdAsync(int roleId)
    {
        var role = await _context.Roles
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.RoleId == roleId);

        if (role == null)
            return null;

        return new RoleDetailResponse
        {
            RoleId = role.RoleId,
            RoleCode = role.RoleCode,
            RoleName = role.RoleName,
            Description = role.Description,
            IsActive = role.IsActive,
            Permissions = role.RolePermissions
                .Where(rp => rp.IsActive && rp.Permission.IsActive)
                .Select(rp => new PermissionDto
                {
                    PermissionId = rp.Permission.PermissionId,
                    PermissionCode = rp.Permission.PermissionCode,
                    PermissionName = rp.Permission.PermissionName,
                    ModuleName = rp.Permission.ModuleName,
                    Description = rp.Permission.Description
                })
                .ToList()
        };
    }

    public async Task<RoleDetailResponse> CreateRoleAsync(CreateRoleRequest request, string createdBy)
    {
        var existingRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.RoleCode == request.RoleCode);

        if (existingRole != null)
            throw new InvalidOperationException("Role code already exists");

        var role = new AppRole
        {
            RoleCode = request.RoleCode,
            RoleName = request.RoleName,
            Description = request.Description,
            IsActive = true,
            CreatedOn = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        await LogAuditEvent("ROLE_CREATED", createdBy, null, $"Role created: {role.RoleCode}");

        return new RoleDetailResponse
        {
            RoleId = role.RoleId,
            RoleCode = role.RoleCode,
            RoleName = role.RoleName,
            Description = role.Description,
            IsActive = role.IsActive,
            Permissions = new List<PermissionDto>()
        };
    }

    public async Task<RoleDetailResponse?> UpdateRoleAsync(int roleId, UpdateRoleRequest request, string updatedBy)
    {
        var role = await _context.Roles.FindAsync(roleId);

        if (role == null)
            return null;

        role.RoleName = request.RoleName;
        role.Description = request.Description;
        role.UpdatedOn = DateTime.UtcNow;
        role.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync();

        await LogAuditEvent("ROLE_UPDATED", updatedBy, null, $"Role updated: {role.RoleCode}");

        return await GetRoleByIdAsync(roleId);
    }

    public async Task<bool> DeleteRoleAsync(int roleId)
    {
        var role = await _context.Roles
            .Include(r => r.UserRoles)
            .FirstOrDefaultAsync(r => r.RoleId == roleId);

        if (role == null)
            return false;

        if (role.UserRoles.Any(ur => ur.IsActive))
            throw new InvalidOperationException("Cannot delete role with active users assigned");

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();

        await LogAuditEvent("ROLE_DELETED", "system", null, $"Role deleted: {role.RoleCode}");

        return true;
    }

    public async Task<bool> AssignPermissionsToRoleAsync(int roleId, AssignPermissionsRequest request, string grantedBy)
    {
        var role = await _context.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.RoleId == roleId);

        if (role == null)
            return false;

        var existingRolePermissions = role.RolePermissions.ToList();
        foreach (var rp in existingRolePermissions)
        {
            _context.RolePermissions.Remove(rp);
        }

        foreach (var permissionId in request.PermissionIds)
        {
            var permission = await _context.Permissions.FindAsync(permissionId);
            if (permission != null && permission.IsActive)
            {
                _context.RolePermissions.Add(new AppRolePermission
                {
                    RoleId = roleId,
                    PermissionId = permissionId,
                    IsActive = true,
                    GrantedOn = DateTime.UtcNow,
                    GrantedBy = grantedBy
                });
            }
        }

        await _context.SaveChangesAsync();

        await LogAuditEvent("PERMISSIONS_ASSIGNED", grantedBy, null,
            $"Permissions assigned to {role.RoleCode}: {string.Join(", ", request.PermissionIds)}");

        return true;
    }

    public async Task<List<PermissionDto>> GetAllPermissionsAsync()
    {
        var permissions = await _context.Permissions
            .Where(p => p.IsActive)
            .OrderBy(p => p.ModuleName)
            .ThenBy(p => p.PermissionName)
            .ToListAsync();

        return permissions.Select(p => new PermissionDto
        {
            PermissionId = p.PermissionId,
            PermissionCode = p.PermissionCode,
            PermissionName = p.PermissionName,
            ModuleName = p.ModuleName,
            Description = p.Description
        }).ToList();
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
