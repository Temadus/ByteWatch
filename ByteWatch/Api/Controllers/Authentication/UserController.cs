using ByteWatch.Api.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ByteWatch.Api.Controllers.Authentication;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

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
}