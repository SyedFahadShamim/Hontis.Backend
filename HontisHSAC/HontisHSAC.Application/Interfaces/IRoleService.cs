using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IRoleService
{
    Task<List<RoleResponse>> GetAllRolesAsync();
    Task<RoleDetailResponse?> GetRoleByIdAsync(int roleId);
    Task<RoleDetailResponse> CreateRoleAsync(CreateRoleRequest request, string createdBy);
    Task<RoleDetailResponse?> UpdateRoleAsync(int roleId, UpdateRoleRequest request, string updatedBy);
    Task<bool> DeleteRoleAsync(int roleId);
    Task<bool> AssignPermissionsToRoleAsync(int roleId, AssignPermissionsRequest request, string grantedBy);
    Task<List<PermissionDto>> GetAllPermissionsAsync();
}
