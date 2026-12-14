using Profiles.Domain.Entities;

namespace Profiles.Application.Abstractions.Repositories;

public interface IDoctorRepository : IBaseRepository<Doctor>
{
    Task<Doctor?> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default);
    Task<bool> ExistsByAccountIdAsync(Guid accountId, CancellationToken ct = default);
    Task<IReadOnlyList<Doctor>> GetCatalogAsync(bool includeInactive, CancellationToken ct = default);
}
