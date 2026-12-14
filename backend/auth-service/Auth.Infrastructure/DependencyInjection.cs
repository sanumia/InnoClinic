using Auth.Application.Security.Interfaces;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using Auth.Infrastructure.Persistence;
using Auth.Infrastructure.Persistence.Repositories;
using Auth.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Auth.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AuthDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IStaffWhitelistRepository, StaffWhitelistRepository>();

        services.Configure<Auth.Application.Email.StaffRegistrationOptions>(options =>
        {
            var domains = configuration
                .GetSection($"{Auth.Application.Email.StaffRegistrationOptions.SectionName}:AllowedDomains")
                .GetChildren()
                .Select(x => x.Value)
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Select(v => v!)
                .ToList();

            if (domains.Count > 0)
                options.AllowedDomains = domains;
        });

        services.Configure<Auth.Application.Email.EmailLinkOptions>(options =>
        {
            var publicUrl = configuration["App:PublicUrl"];
            if (!string.IsNullOrWhiteSpace(publicUrl))
                options.PublicUrl = publicUrl;
        });

        services.Configure<Auth.Application.Email.EmailOptions>(options =>
        {
            var section = configuration.GetSection(Auth.Application.Email.EmailOptions.SectionName);
            if (!string.IsNullOrWhiteSpace(section["Host"]))
                options.Host = section["Host"]!;
            if (int.TryParse(section["Port"], out var port) && port > 0)
                options.Port = port;
            if (!string.IsNullOrWhiteSpace(section["User"]))
                options.User = section["User"];
            options.Password = section["Password"] ?? options.Password;
            if (!string.IsNullOrWhiteSpace(section["FromAddress"]))
                options.FromAddress = section["FromAddress"]!;
            if (!string.IsNullOrWhiteSpace(section["FromName"]))
                options.FromName = section["FromName"]!;
            if (!string.IsNullOrWhiteSpace(section["Security"]))
                options.Security = section["Security"]!;
            if (int.TryParse(section["TimeoutMs"], out var timeout) && timeout > 0)
                options.TimeoutMs = timeout;
        });

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<IEmailService, EmailService>();

        return services;
    }
}
