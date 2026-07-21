using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ByteWatch.Api.Identity;
using ByteWatch.Api.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ByteWatch.Api.Service;

public class TokenService : ITokenService
{
    private readonly JwtOptions _jwt;
    private readonly UserManager<ApplicationUser> _userManager;

    public TokenService(IOptions<JwtOptions> jwtOptions, UserManager<ApplicationUser> userManager)
    {
        _jwt = jwtOptions.Value;
        _userManager = userManager;
    }

    public string CreateAccessToken(ApplicationUser user)
    {
        throw new NotImplementedException();
    }

    public string GenerateRefreshToken()
    {
        throw new NotImplementedException();
    }

    public ClaimsPrincipal GetPrincipalFromExpiredToken(string Token)
    {
        throw new NotImplementedException();
    }
}