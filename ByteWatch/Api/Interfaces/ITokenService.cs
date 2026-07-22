using System.Security.Claims;
using ByteWatch.Api.Identity;

namespace ByteWatch.Api.Interfaces;

public interface ITokenService
{
    Task<string> CreateAccessToken(ApplicationUser user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}