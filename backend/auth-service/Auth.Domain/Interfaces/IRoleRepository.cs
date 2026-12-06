using Auth.Domain.Entities;

namespace Auth.Domain.Interfaces;

public interface IRoleRepository : IBaseRepository<Role>
{
    Task<Role?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    Task<bool> HasUsersAsync(Guid roleId, CancellationToken ct = default);
}
