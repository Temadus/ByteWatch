using ByteWatch.Api.Database;
using ByteWatch.Api.Entities;
using ByteWatch.Api.Identity;
using ByteWatch.Api.Interfaces;
using ByteWatch.Shared.DTOs.Auth;
using ByteWatch.Shared.DTOs.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ByteWatch.Api.Services.Authentication;

public class AuthService : IAuthService
{
    #region Dependency injection
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly JwtOptions _jwt;
    private readonly ByteWatchDbContext _db;
    public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, IOptions<JwtOptions> jwtOptions, ByteWatchDbContext db)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _jwt = jwtOptions.Value;
        _db = db;
    }
    #endregion
    #region Controller Service
    public async Task<RegisterResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
        if (existingEmail is not null)
        {
            return CreateRegisterError("Email already exists.", new List<string>{"This email is already registered."});
        }
        var existingUsername = await _userManager.FindByNameAsync(dto.UserName);
        if (existingUsername is not null)
        {
            return CreateRegisterError("Username already exists.", new List<string>{"This username is already taken."});
        }

        var user = new ApplicationUser
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return CreateRegisterError("Registration failed.", GetErrors(result));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, Roles.User);

        if (!roleResult.Succeeded)
        {
            return CreateRegisterError("Could not assign default role.", GetErrors(roleResult));
        }

        return CreateRegisterSuccess("User created.");
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await FindUserAsync(dto.Login);

        if (user is null)
        {
            return CreateLoginError("Invalid username/email or password.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);

        if (!passwordValid)
        {
            return CreateLoginError("Invalid username/email or password.");
        }

        var refreshToken = _tokenService.GenerateRefreshToken();
        var session = await CreateRefreshTokenSessionAsync(user, refreshToken, dto.DeviceName, dto.DeviceId, dto.Platform);
        var accessToken = await _tokenService.GenerateAccessToken(user);

        return await CreateLoginResponseAsync(user, accessToken, session);
    }

    public async Task<bool> LogoutAsync(LogoutDto dto)
    {
        var session = await FindSessionByRefreshTokenAsync(dto.RefreshToken);

        if (session is null)
            return false;

        session.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return true;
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

    public async Task<LoginResponseDto> RefreshAsync(RefreshTokenDto dto)
    {
        var session = await FindSessionByRefreshTokenAsync(dto.RefreshToken);
        if (session is null)
        {
            return CreateLoginError("Invalid refresh token.");
        }

        if (!IsRefreshTokenValid(session))
        {
            return CreateLoginError("Refresh token expired.");
        }

        var user = session.User;
        var newRefreshToken = _tokenService.GenerateRefreshToken();
        var newsession = await CreateRefreshTokenSessionAsync(user, newRefreshToken, session.DeviceName, session.DeviceId, session.Platform);
        session.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        var accessToken = await _tokenService.GenerateAccessToken(user);

        return await CreateLoginResponseAsync(user, accessToken, newsession);
    }
    

    public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(dto.UserId);
        if (user == null)
            return false;

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);

        return result.Succeeded;
    }
    #endregion
    #region Methods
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

    // Refresh token    
    private async Task<RefreshTokenSession> CreateRefreshTokenSessionAsync(ApplicationUser user, string refreshToken, string deviceName, string? deviceId, string? platform)
    {
        var session = new RefreshTokenSession
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            RefreshToken = refreshToken,

            DeviceName = string.IsNullOrWhiteSpace(deviceName)
                ? "Unknown Device"
                : deviceName,
            DeviceId = deviceId,
            Platform = platform,

            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwt.RefreshExpirationDays)
        };

        _db.RefreshTokenSessions.Add(session);
        await _db.SaveChangesAsync();
        return session;
    }
    private async Task<RefreshTokenSession?> FindSessionByRefreshTokenAsync(string refreshToken)
    {
        return await _db.RefreshTokenSessions
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
    }
    private static bool IsRefreshTokenValid(RefreshTokenSession session)
    {
        return session.ExpiresAt > DateTime.UtcNow
            && session.RevokedAt == null;
    }
    
    // Responses
    private LoginResponseDto CreateLoginError(string message, List<string>? errors = null)
    {
        return new LoginResponseDto
        {
            Success = false,
            Message = message,
            Errors = errors ?? []
        };
    }
    private RegisterResponseDto CreateRegisterError(string message, List<string>? errors = null)
    {
        return new RegisterResponseDto
        {
            Success = false,
            Message = message,
            Errors = errors ?? []
        };
    }
    private static RegisterResponseDto CreateRegisterSuccess(string message)
    {
        return new RegisterResponseDto
        {
            Success = true,
            Message = message
        };
    }
    private async Task<LoginResponseDto> CreateLoginResponseAsync(ApplicationUser user, string accessToken, RefreshTokenSession session)
    {
        var roles = await _userManager.GetRolesAsync(user);

        return new LoginResponseDto
        {
            Success = true,
            Message = "Login successful",

            Tokens = new AuthTokensResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = session.RefreshToken,
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes),
                RefreshTokenExpiresAt = session.ExpiresAt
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
    #endregion
}