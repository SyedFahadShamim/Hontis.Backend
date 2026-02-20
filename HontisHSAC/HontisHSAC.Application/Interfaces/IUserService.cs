using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IUserService
{
    Task<List<UserListResponse>> GetAllUsersAsync(string? searchTerm = null);
    Task<UserDetailResponse?> GetUserByIdAsync(int userId);
    Task<UserDetailResponse> CreateUserAsync(CreateUserRequest request, string createdBy);
    Task<UserDetailResponse?> UpdateUserAsync(int userId, UpdateUserRequest request, string updatedBy);
    Task<bool> ToggleUserActiveStatusAsync(int userId, string updatedBy);
    Task<ResetPasswordResponse> ResetPasswordAsync(int userId, string resetBy);
    Task<bool> AssignRolesToUserAsync(int userId, AssignRolesRequest request, string assignedBy);
}
