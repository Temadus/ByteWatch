using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ByteWatch.Api.Identity;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    #region Dependency injection
    private readonly UserManager<ApplicationUser> _userManager;
    public PermissionAuthorizationHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }
    #endregion

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var user = await _userManager.GetUserAsync(context.User);
        if (user == null)
            return;
        
        var roles = await _userManager.GetRolesAsync(user);

        foreach(var role in roles)
        {
            if (!RolePermisions.Permissions.ContainsKey(role))
                continue;

            var permissions = RolePermisions.Permissions[role];
            if (permissions.Contains(Permissions.DeveloperAll) || permissions.Contains(requirement.Permission))
            {
                context.Succeed(requirement);
                return;
            }
        }
    }
}