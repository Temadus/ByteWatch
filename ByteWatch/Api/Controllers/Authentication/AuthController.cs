using System.Security.Claims;
using ByteWatch.Api.Interfaces;
using ByteWatch.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ByteWatch.Api.Controllers.Authentication;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    #region Dependency injection
    private readonly IAuthService _authenticationService;
    
    public AuthController(IAuthService authenticationService)
    {
        _authenticationService = authenticationService;
    }
    #endregion 
    #region Controllers
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var response = await _authenticationService.RegisterAsync(dto);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var response = await _authenticationService.LoginAsync(dto);

        if (!response.Success)
            return Unauthorized(response);

        return Ok(response);
    }
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutDto dto)
    {
        var success = await _authenticationService.LogoutAsync(dto);
        if (!success)
            return BadRequest(new
            {
                Message = "Invalid refresh token."
            });

        return Ok(new
        {
            Message = "Logout successful."
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var response = await _authenticationService.GetCurrentUserAsync(userId);

        if (response is null)
            return Unauthorized();

        return Ok(response);
    }
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        var response = await _authenticationService.RefreshAsync(dto);

        if (!response.Success)
            return Unauthorized(response);

        return Ok(response);
    }
    
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var success = await _authenticationService.ResetPasswordAsync(dto);
        if (!success)
            return BadRequest(new
            {
                Message = "Password reset failed."
            });
        
        return Ok(new
        {
            Message = "Password changed successfully."
        });
    }
    #endregion
}
