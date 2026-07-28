using System.Security.Claims;
using ByteWatch.Api.Interfaces.UserMedia;
using ByteWatch.Shared.DTOs.UserMedia;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ByteWatch.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UserMediaController : ControllerBase
{
    private readonly IUserMediaService _userMediaService;

    public UserMediaController(IUserMediaService userMediaService)
    {
        _userMediaService = userMediaService;
    }

    [HttpPost]
    public async Task<ActionResult<UserMediaDto>> Add([FromBody] CreateUserMediaDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var media = await _userMediaService.AddAsync(userId, dto);
        if (media == null)
            return BadRequest();

        return Ok(media);
    }

    [HttpGet]
    public async Task<ActionResult<List<UserMediaDto>>> GetMyMedia()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var media = await _userMediaService.GetMyMediaAsync(userId);

        return Ok(media);
    }
}