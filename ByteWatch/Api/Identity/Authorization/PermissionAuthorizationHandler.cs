using System.Security.Claims;
using ByteWatch.Api.Identity.Permissions;
using ByteWatch.Api.Identity.Permissions.Roles;
using Microsoft.AspNetCore.Authorization;

namespace ByteWatch.Api.Identity.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        // Get role from current user
        var roles = context.User
            .FindAll(ClaimTypes.Role)
            .Select(x => x.Value);

        foreach (var role in roles)
        {
            // Check if role exist
            if (!PermissionRegistry.RolePermissions.TryGetValue(role, out var permissions))
                continue;

            // Developer has all permissions
            if (permissions.Contains(DeveloperRole.All))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Check required permission
            if (permissions.Contains(requirement.Permission))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }
        }

        // No permission found
        return Task.CompletedTask;
    }
}