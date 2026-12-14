using Microsoft.EntityFrameworkCore;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Domain.Entities;
using Profiles.Infrastructure.Persistence;

namespace Profiles.Infrastructure.Repositories;

public class ReceptionistRepository(ProfilesDbContext context)
    : BaseRepository<Receptionist>(context), IReceptionistRepository
{
    public Task<Receptionist?> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default) =>
        _dbSet.FirstOrDefaultAsync(x => x.AccountId == accountId, ct);

    public Task<bool> ExistsByAccountIdAsync(Guid accountId, CancellationToken ct = default) =>
        _dbSet.AnyAsync(x => x.AccountId == accountId, ct);
}
