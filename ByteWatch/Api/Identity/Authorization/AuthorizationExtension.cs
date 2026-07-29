using ByteWatch.Api.Identity.Permissions;
using ByteWatch.Api.Identity.Permissions.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace ByteWatch.Api.Identity.Authorization;

public static class AuthorizationExtension
{
    public static IServiceCollection AddPermissionAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            var permissions = PermissionRegistry.RolePermissions
                .Values
                .SelectMany(x => x)
                .Distinct();

            foreach (var permission in permissions)
            {
                if (permission == DeveloperRole.All)
                    continue;

                options.AddPolicy(permission, policy =>
                {
                    policy.AddRequirements(new PermissionRequirement(permission));
                });
            }
        });

        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }
}