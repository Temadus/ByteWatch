using ByteWatch.Shared.DTOs.Auth;
using ByteWatch.Shared.DTOs.Responses;

namespace ByteWatch.Api.Interfaces;

public interface IAuthService
{
    Task<RegisterResponseDto> RegisterAsync(RegisterDto dto);
    Task<LoginResponseDto> LoginAsync(LoginDto dto);
    Task<UserResponseDto?> GetCurrentUserAsync(string userId);
    Task<LoginResponseDto> RefreshAsync(RefreshTokenDto dto);
    Task<bool> LogoutAsync(LogoutDto dto);
}