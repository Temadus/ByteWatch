using ByteWatch.Api.Identity;
using ByteWatch.Api.Identity.Permissions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ByteWatch.Api.Interfaces;

namespace ByteWatch.Api.Controllers.Authentication;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    #region Dependency injection
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserService _userService;
    public UserController(UserManager<ApplicationUser> userManager, IUserService userService)
    {
        _userManager = userManager;
        _userService = userService;
    }
    #endregion

    [Authorize(Policy = UserPermissions.ViewAll)]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = new List<object>();

        foreach (var user in _userManager.Users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            users.Add(new
            {
                user.Id,
                user.UserName,
                user.Email,
                user.CreatedAt,
                Roles = roles
            });
        }
        
        return Ok(users);
    }

    [Authorize(Policy = UserPermissions.Delete)]
    [HttpDelete("{userId}")]
    public async Task<IActionResult> Delete(string userId)
    {
        var success = await _userService.DeleteAsync(userId);
        if (!success)
            return NotFound();

        return NoContent();
    }
}