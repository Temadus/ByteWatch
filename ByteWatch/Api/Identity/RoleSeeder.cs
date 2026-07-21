using Microsoft.AspNetCore.Identity;

namespace ByteWatch.Api.Identity;

public static class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        await CreateRoleIfNotExists(roleManager, Roles.Developer);
        await CreateRoleIfNotExists(roleManager, Roles.Admin);
        await CreateRoleIfNotExists(roleManager, Roles.Moderator);
        await CreateRoleIfNotExists(roleManager, Roles.User);
    }

    private static async Task CreateRoleIfNotExists(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var role = new IdentityRole(roleName);

            var result = await roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                throw new Exception(
                    $"Could not create role '{roleName}': " +
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );
            }
        }
    }
}