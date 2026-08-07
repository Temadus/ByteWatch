using System.Security.Claims;
using ByteWatch.Api.Identity.Permissions;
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
    #region Dependency injection
    private readonly IUserMediaService _userMediaService;

    public UserMediaController(IUserMediaService userMediaService)
    {
        _userMediaService = userMediaService;
    }
    #endregion

    [Authorize(Policy = UserMediaPermissions.Create)]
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
    [HttpGet("userMediaId")]
    public async Task<ActionResult<UserMediaDto>> Get(string userMediaId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var media = await _userMediaService.GetAsync(userId, userMediaId);
        if (media == null)
            return NotFound();
        
        return Ok(media);
    }
    [HttpGet("media/{mediaId}")]
    public async Task<ActionResult<UserMediaDto>> GetByMedia(string mediaId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();
        
        var media = await _userMediaService.GetByMediaAsync(userId, mediaId);
        if (media == null)
            return NotFound();

        return Ok(media);
    }

    [Authorize(Policy = UserMediaPermissions.DeleteOwn)]
    [HttpDelete("{userMediaId}")]
    public async Task<IActionResult> Delete(string userMediaId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var success = await _userMediaService.DeleteAsync(userId, userMediaId);
        if (!success)
            return NotFound();

        return NoContent();
    }

    [Authorize(Policy = UserMediaPermissions.UpdateOwn)]
    [HttpPut("{userMediaId}")]
    public async Task<ActionResult<UserMediaDto>> Update([FromRoute] string userMediaId, [FromBody] UpdateUserMediaDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();
        
            Console.WriteLine("=== USERMEDIA UPDATE ===");
            Console.WriteLine($"UserMediaId: {userMediaId}");
            Console.WriteLine($"Status: {dto.Status}");
            Console.WriteLine($"UserRating: {dto.UserRating}");

            if (dto.Progress != null)
            {
                Console.WriteLine($"Progress Type: {dto.Progress.Type}");
                Console.WriteLine($"Progress Current: {dto.Progress.Current}");
                Console.WriteLine($"Items Count: {dto.Progress.Items?.Count}");
            }
            else
            {
                Console.WriteLine("Progress: NULL");
            }
        
        var media = await _userMediaService.UpdateAsync(userId, userMediaId, dto);
        if (media == null)
            return NotFound();

        return Ok(media);
    }
}