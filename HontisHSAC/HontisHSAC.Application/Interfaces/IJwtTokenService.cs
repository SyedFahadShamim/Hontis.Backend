using HontisHSAC.Core.Entities;

namespace HontisHSAC.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(AppUser user, List<string> roles, List<string> permissions);
}
