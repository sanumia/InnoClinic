using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence.Repositories;

public class PermissionRepository : BaseRepository<Permission>, IPermissionRepository
{
    public PermissionRepository(AuthDbContext context) : base(context) { }

    public async Task<IEnumerable<Permission>> GetByIdsAsync(
        IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var idList = ids.ToList();

        return await _dbSet
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Permission>> GetByNamesAsync(
        IEnumerable<string> names, CancellationToken ct = default)
    {
        var nameList = names.ToList();

        return await _dbSet
            .Where(p => nameList.Contains(p.Name))
            .ToListAsync(ct);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default) =>
        _dbSet.AnyAsync(p => p.Name == name, ct);

    public Task<bool> IsAssignedAsync(Guid permissionId, CancellationToken ct = default) =>
        _context.Roles.AnyAsync(r => r.Permissions.Any(p => p.Id == permissionId), ct);

    public async Task AddRangeAsync(IEnumerable<Permission> permissions, CancellationToken ct = default)
    {
        await _dbSet.AddRangeAsync(permissions, ct);
        await _context.SaveChangesAsync(ct);
    }
}
