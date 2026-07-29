using System.Security.Claims;
using ByteWatch.Api.Interfaces.Friends;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ByteWatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FriendController : ControllerBase
{
    #region Dependency injection
    private readonly IFriendService _friendService;
    public FriendController(IFriendService friendService)
    {
        _friendService = friendService;
    }
    #endregion
    #region Friend Requests
    [HttpPost("request/{receiverId}")]
    public async Task<IActionResult> SendRequest(string receiverId)
    {
        var userId = GetUserId();
        var success = await _friendService.SendRequestAsync(userId, receiverId);
        if (!success)
            return BadRequest();
        return Ok(new
        {
            message = "sent the Friend request."
        });
    }
    [HttpPut("request/{requestId}/accept")]
    public async Task<IActionResult> AcceptRequest(string requestId)
    {
        var userId = GetUserId();
        var success = await _friendService.AcceptRequestAsync(requestId, userId);
        if (!success)
            return BadRequest();
        return Ok(new
        {
            message = "Friend request accepted."
        });
    }
    [HttpPut("requests/{requestId}/reject")]
    public async Task<IActionResult> RejectRequest(string requestId)
    {
        var userId = GetUserId();
        var success = await _friendService.RejectRequestAsync(requestId, userId);
        if (!success)
            return BadRequest();
        return Ok(new
        {
            message = "Friend request rejected."
        });
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests()
    {
        var userId = GetUserId();
        var requests = await _friendService.GetRequestsAsync(userId);
        return Ok(requests);
    }
    #endregion
    #region Friends
    [HttpGet]
    public async Task<IActionResult> GetFriends()
    {
        var userId = GetUserId();
        var friends = await _friendService.GetFriendsAsync(userId);
        return Ok(friends);
    }
    [HttpDelete("{friendId}")]
    public async Task<IActionResult> RemoveFriend(string friendId)
    {
        var userId = GetUserId();
        var success = await _friendService.RemoveFriendAsync(userId, friendId);
        if (!success)
            return BadRequest();
        return Ok();
    }
    #endregion
    #region Helper
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
    #endregion
}