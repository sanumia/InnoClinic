using Microsoft.EntityFrameworkCore;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Domain.Entities;
using Profiles.Domain.Enums;
using Profiles.Infrastructure.Persistence;

namespace Profiles.Infrastructure.Repositories;

public class DoctorRepository(ProfilesDbContext context)
    : BaseRepository<Doctor>(context), IDoctorRepository
{
    public override Task<Doctor?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _dbSet.Include(x => x.Schedule)
              .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Doctor?> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default) =>
        _dbSet.Include(x => x.Schedule)
              .FirstOrDefaultAsync(x => x.AccountId == accountId, ct);

    public Task<bool> ExistsByAccountIdAsync(Guid accountId, CancellationToken ct = default) =>
        _dbSet.AnyAsync(x => x.AccountId == accountId, ct);

    public async Task<IReadOnlyList<Doctor>> GetCatalogAsync(bool includeInactive, CancellationToken ct = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(x => x.Schedule)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(x => x.Status == ProfileStatus.Active);

        return await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync(ct);
    }
}
