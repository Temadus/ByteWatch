using ByteWatch.Api.Identity;
using ByteWatch.Api.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ByteWatch.Api.Services;

public class UserService : IUserService
{
    #region Dependency injection
    private readonly UserManager<ApplicationUser> _userManager;
    public UserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }
    #endregion

    public async Task<bool> DeleteAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return false;

        var result = await _userManager.DeleteAsync(user);

        return result.Succeeded;
    }
}