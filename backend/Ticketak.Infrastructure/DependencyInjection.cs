using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using Ticketak.Application.Abstractions.Authentication;
using Ticketak.Application.Abstractions.Events;
using Ticketak.Application.Abstractions.Persistence;
using Ticketak.Infrastructure.Events;
using Ticketak.Infrastructure.Identity;
using Ticketak.Infrastructure.Identity.Modules;
using Ticketak.Infrastructure.Persistence;
using Ticketak.Infrastructure.Persistence.Repositories.Identity;

namespace Ticketak.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork>(
            serviceProvider =>
                serviceProvider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserSessionRepository, UserSessionRepository>();

        services
        .AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;

            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddSignInManager();

        services.AddScoped<IIdentityService, IdentityService>();

        services.AddScoped<ITokenService, JwtTokenService>();

        services.AddOptions<JwtOptions>()
               .Bind(configuration.GetSection(JwtOptions.SectionName))
               .Validate(
                   options => !string.IsNullOrWhiteSpace(options.Issuer),
                   "JWT Issuer is required.")
               .Validate(
                   options => !string.IsNullOrWhiteSpace(options.Audience),
                   "JWT Audience is required.")
               .Validate(
                   options =>
                       !string.IsNullOrWhiteSpace(options.SigningKey) &&
                       Encoding.UTF8.GetByteCount(options.SigningKey) >= 32,
                   "JWT SigningKey must contain at least 32 bytes.")
               .Validate(
                   options =>
                       options.AccessTokenExpirationMinutes > 0 &&
                       options.RefreshTokenExpirationDays > 0 &&
                       TimeSpan.FromMinutes(
                           options.AccessTokenExpirationMinutes) <
                       TimeSpan.FromDays(
                           options.RefreshTokenExpirationDays),
                   "JWT expiration settings are invalid.")
               .ValidateOnStart();


        services.AddScoped<
            IDomainEventDispatcher,
            MediatRDomainEventDispatcher>();

        return services;
    }
}