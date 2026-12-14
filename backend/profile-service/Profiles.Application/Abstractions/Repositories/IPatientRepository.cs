using Profiles.Domain.Entities;

namespace Profiles.Application.Abstractions.Repositories;

public interface IPatientRepository : IBaseRepository<Patient>
{
    Task<Patient?> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default);
    Task<bool> ExistsByAccountIdAsync(Guid accountId, CancellationToken ct = default);
    Task<IReadOnlyList<Patient>> SearchAsync(string? lastName, string? phone, CancellationToken ct = default);
}
