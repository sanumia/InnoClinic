using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        var existing = await context.Permissions.ToListAsync();
        var existingNames = existing.Select(p => p.Name).ToHashSet(StringComparer.Ordinal);

        var missing = AppPermissions.All
            .Where(name => !existingNames.Contains(name))
            .Select(name => new Permission { Id = Guid.NewGuid(), Name = name })
            .ToList();

        if (missing.Count > 0)
        {
            await context.Permissions.AddRangeAsync(missing);
            await context.SaveChangesAsync();
            existing.AddRange(missing);
        }

        await EnsureRoleAsync(context, SystemRoles.Patient, []);

        var doctorPermissions = existing
            .Where(p => p.Name.StartsWith("appointments.") || p.Name.StartsWith("prescriptions.")) 
            .ToList();

        var receptionistPermissions = existing
            .Where(p => p.Name.StartsWith("appointments.") || p.Name.StartsWith("patients."))
            .ToList();

        await EnsureRoleAsync(context, SystemRoles.Doctor, doctorPermissions);
        await EnsureRoleAsync(context, SystemRoles.Receptionist, receptionistPermissions);
        var adminRole = await EnsureRoleAsync(context, SystemRoles.Admin, existing);

        await EnsureAdminUserAsync(context, hasher, configuration, adminRole);
    }

    private static async Task<Role> EnsureRoleAsync(
        AuthDbContext context,
        string name,
        IReadOnlyCollection<Permission> permissions)
    {
        var role = await context.Roles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Name == name);

        if (role is null)
        {
            role = new Role
            {
                Id = Guid.NewGuid(),
                Name = name,
                CreatedAt = DateTime.UtcNow,
                Permissions = permissions.ToList()
            };

            await context.Roles.AddAsync(role);
        }
        else if (name == SystemRoles.Admin)
        {
            foreach (var permission in permissions)
            {
                if (role.Permissions.All(p => p.Id != permission.Id))
                    role.Permissions.Add(permission);
            }
        }

        await context.SaveChangesAsync();
        return role;
    }

    private static async Task EnsureAdminUserAsync(
        AuthDbContext context,
        IPasswordHasher hasher,
        IConfiguration configuration,
        Role adminRole)
    {
        var email = configuration["Seed:AdminEmail"]?.Trim().ToLowerInvariant();
        var password = configuration["Seed:AdminPassword"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        if (await context.Users.AnyAsync(u => u.Email == email))
            return;

        context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Name = configuration["Seed:AdminName"]?.Trim() is { Length: > 0 } name
                ? name
                : "Administrator",
            Email = email,
            PasswordHash = hasher.Hash(password),
            EmailConfirmed = true,
            RoleId = adminRole.Id
        });

        await context.SaveChangesAsync();
    }
}
