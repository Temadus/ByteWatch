using Microsoft.AspNetCore.Authentication;

namespace ByteWatch.Api.Identity.Authorization.Development;

public static class DevelopmentAuthenticationExtensions
{
    public static IServiceCollection AddDevelopmentAuthentication(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var enabled =
            environment.IsDevelopment() &&
            configuration.GetValue<bool>("DevelopmentSettings:EnableDeveloperMode");

        services.AddAuthentication(options =>
        {
            if (enabled)
            {
                options.DefaultAuthenticateScheme = "Development";
                options.DefaultChallengeScheme = "Development";
            }
            else
            {
                options.DefaultAuthenticateScheme = "Bearer";
                options.DefaultChallengeScheme = "Bearer";
            }
        })
        .AddScheme<AuthenticationSchemeOptions, DevelopmentAuthenticationHandler>("Development", null);
        
        return services;
    }
}