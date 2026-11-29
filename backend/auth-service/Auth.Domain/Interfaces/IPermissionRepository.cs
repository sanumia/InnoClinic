using Auth.Domain.Common;

namespace Auth.Domain.Interfaces;

public interface IPermissionRepository : IBaseRepository<Permission>
{
    Task<IEnumerable<Permission>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
    Task<IEnumerable<Permission>> GetByNamesAsync(IEnumerable<string> names, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    Task<bool> IsAssignedAsync(Guid permissionId, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<Permission> permissions, CancellationToken ct = default);
}
