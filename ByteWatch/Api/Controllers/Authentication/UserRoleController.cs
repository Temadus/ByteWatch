using ByteWatch.Api.Identity;
using ByteWatch.Api.Identity.Permissions;
using ByteWatch.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ByteWatch.Api.Identity.Permissions.Roles;

namespace ByteWatch.Api.Controllers.Authentication;

[ApiController]
[Route("api/[controller]")]
public class UserRoleController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRoleController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetRoles(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            user.Id,
            user.UserName,
            Roles = roles
        });
    }

    [Authorize(Policy = RoleManagementPermissions.UpdateUser)]
    [HttpPut("{userId}/user")]
    public async Task<IActionResult> SetUser(string userId)
    {
        return await ChangeRole(userId, UserRole.Name);
    }
    [Authorize(Policy = RoleManagementPermissions.UpdateModerator)]
    [HttpPut("{userId}/moderator")]
    public async Task<IActionResult> SetModerator(string userId)
    {
        return await ChangeRole(userId, ModeratorRole.Name);
    }
    [Authorize(Policy = RoleManagementPermissions.UpdateAdmin)]
    [HttpPut("{userId}/admin")]
    public async Task<IActionResult> SetAdmin(string userId)
    {
        return await ChangeRole(userId, AdminRole.Name);
    }
    [Authorize(Policy = RoleManagementPermissions.UpdateDeveloper)]
    [HttpPut("{userId}/developer")]
    public async Task<IActionResult> SetDeveloper(string userId)
    {
        return await ChangeRole(userId, DeveloperRole.Name);
    }

    [Authorize(Policy = RoleManagementPermissions.UpdateDeveloper)]
    [HttpPost("{userId}/add/{role}")]
    public async Task<IActionResult> AddRole(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return NotFound();

        var result = await _userManager.AddToRoleAsync(user, role);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new
        {
            message = "Role added"
        });
    } 
    [Authorize(Policy = RoleManagementPermissions.UpdateDeveloper)]
    [HttpDelete("{userId}/remove/{role}")]
    public async Task<IActionResult> RemoveRole(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return NotFound();

        var result = await _userManager.RemoveFromRoleAsync(user, role);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new
        {
            message = "Role removed"
        });
    }

    private async Task<IActionResult> ChangeRole(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);

        await _userManager.RemoveFromRolesAsync(user, currentRoles);

        var result = await _userManager.AddToRoleAsync(user, role);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new
        {
            message = $"Role changed to {role}"
        });
    }
}