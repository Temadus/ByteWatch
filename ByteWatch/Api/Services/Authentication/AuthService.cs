using ByteWatch.Api.Identity;
using ByteWatch.Api.Interfaces;
using ByteWatch.Shared.DTOs.Auth;
using ByteWatch.Shared.DTOs.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ByteWatch.Api.Services.Authentication;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly JwtOptions _jwt;

    public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, IOptions<JwtOptions> jwtOptions)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _jwt = jwtOptions.Value;
    }

    public async Task<RegisterResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
        if (existingEmail is not null)
        {
            return new RegisterResponseDto
            {
                Success = false,
                Message = "Email already exists.",
                Errors = new List<string>
                {
                    "This email is already registered."
                }
            };
        }
        var existingUsername = await _userManager.FindByNameAsync(dto.UserName);
        if (existingUsername is not null)
        {
            return new RegisterResponseDto
            {
                Success = false,
                Message = "Username already exists.",
                Errors = new List<string>
                {
                    "This username is already taken."
                }
            };
        }

        var user = new ApplicationUser
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return new RegisterResponseDto
            {
                Success = false,
                Message = "Registration failed",
                Errors = GetErrors(result)
            };
        }

        var roleResult = await _userManager.AddToRoleAsync(user, Roles.User);

        if (!roleResult.Succeeded)
        {
            return new RegisterResponseDto
            {
                Success = false,
                Message = "Could not assign default role.",
                Errors = GetErrors(roleResult)
            };
        }

        return new RegisterResponseDto
        {
            Success = true,
            Message = "User created"
        }; 
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await FindUserAsync(dto.Login);

        if (user is null)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Invalid username/email or password."
            };
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);

        if (!passwordValid)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Invalid username/email or password."
            };
        }

        var refreshToken = _tokenService.GenerateRefreshToken();
        var updateResult = await SaveRefreshTokenAsync(user, refreshToken);
        if (!updateResult.Succeeded)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Could not complete login",
                Errors = GetErrors(updateResult)
            };
        }
        var accessToken = await _tokenService.CreateAccessToken(user);

        var roles = await _userManager.GetRolesAsync(user);

        return new LoginResponseDto
        {
            Success = true,
            Message = "Login successful",
            Tokens = new AuthTokensResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes),
                RefreshTokenExpiresAt = user.RefreshTokenExpiry!.Value
            },

            User = new UserResponseDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email,
                Roles = roles.ToList()
            }
        };
    }

    public async Task<UserResponseDto?> GetCurrentUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new UserResponseDto
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email,
            Roles = roles.ToList()
        };
    }


    private async Task<ApplicationUser?> FindUserAsync(string login)
    {
        login = login.Trim();

        if (login.Contains('@'))
        {
            return await _userManager.FindByEmailAsync(login);
        }

        return await _userManager.FindByNameAsync(login);
    }

    private static List<string> GetErrors(IdentityResult result)
    {
        return result.Errors
            .Select(e => e.Description)
            .ToList();
    }

    private async Task<IdentityResult> SaveRefreshTokenAsync(ApplicationUser user, string refreshToken)
    {
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwt.RefreshExpirationDays);

        return await _userManager.UpdateAsync(user);
    }
}