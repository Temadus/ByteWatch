using System.Security.Claims;
using ByteWatch.Api.Identity;

namespace ByteWatch.Api.Interfaces;

public interface ITokenService
{
    Task<string> GenerateAccessToken(ApplicationUser user);
    string GenerateRefreshToken();
    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}