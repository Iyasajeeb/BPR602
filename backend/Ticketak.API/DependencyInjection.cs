using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Ticketak.API.Authentication;

namespace Ticketak.API;

public static class DependencyInjection
{
    public static IServiceCollection AddApiAuthentication(
        this IServiceCollection services)
    {
        services.AddSingleton<
            IConfigureOptions<JwtBearerOptions>,
            JwtBearerOptionsSetup>();

        services
            .AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddAuthorization();

        return services;
    }
}