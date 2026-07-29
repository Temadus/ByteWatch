using ByteWatch.Api.Identity.Permissions.Roles;

namespace ByteWatch.Api.Identity.Permissions;

public static class PermissionRegistry
{
    public static readonly Dictionary<string, string[]> RolePermissions =
        new()
        {
            {
                UserRole.Name,
                UserRole.Permissions
            },

            {
                ModeratorRole.Name,
                ModeratorRole.Permissions
            },

            {
                AdminRole.Name,
                AdminRole.Permissions
            },

            {
                DeveloperRole.Name,
                DeveloperRole.Permissions
            },
        };
}