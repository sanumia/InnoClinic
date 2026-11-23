using Auth.Domain.Common;
using Auth.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AuthDbContext>();

        // Use List<string> instead of string[] so C# 14 uses List.Contains instead of ReadOnlySpan
        var defaultPermissionNames = new List<string>
        {
            "users:read",
            "users:write",
            "roles:read",
            "roles:write"
        };

        var existingPermissions = await context.Permissions
            .Where(p => defaultPermissionNames.Contains(p.Name))
            .ToListAsync();

        var existingNames = existingPermissions.Select(p => p.Name).ToHashSet();

        var newPermissions = defaultPermissionNames
            .Where(name => !existingNames.Contains(name))
            .Select(name => new Permission
            {
                Id = Guid.NewGuid(),
                Name = name
            })
            .ToList();

        if (newPermissions.Count > 0)
        {
            await context.Permissions.AddRangeAsync(newPermissions);
            await context.SaveChangesAsync();
            existingPermissions.AddRange(newPermissions);
        }

        if (!await context.Roles.AnyAsync(r => r.Name == "Patient"))
        {
            var patientPermissions = existingPermissions
                .Where(p => p.Name == "users:read")
                .ToList();

            var patientRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = "Patient",
                CreatedAt = DateTime.UtcNow,
                Permissions = patientPermissions
            };

            await context.Roles.AddAsync(patientRole);
        }

        if (!await context.Roles.AnyAsync(r => r.Name == "Admin"))
        {
            var adminRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = "Admin",
                CreatedAt = DateTime.UtcNow,
                Permissions = existingPermissions
            };

            await context.Roles.AddAsync(adminRole);
        }

        await context.SaveChangesAsync();
    }
}
