using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IAuthenticationService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<UserProfileResponse?> GetCurrentUserProfileAsync(int userId);
    Task LogoutAsync(int userId);
}
