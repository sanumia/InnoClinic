using Profiles.Domain.Entities;

namespace Profiles.Application.Abstractions.Repositories;

public interface IReceptionistRepository : IBaseRepository<Receptionist>
{
    Task<Receptionist?> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default);
    Task<bool> ExistsByAccountIdAsync(Guid accountId, CancellationToken ct = default);
}
