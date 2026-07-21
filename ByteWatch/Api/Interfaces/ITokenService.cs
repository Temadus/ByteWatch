using System.Security.Claims;
using ByteWatch.Api.Identity;

namespace ByteWatch.Api.Interfaces;

public interface ITokenService
{
    string CreateAccessToken(ApplicationUser user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}