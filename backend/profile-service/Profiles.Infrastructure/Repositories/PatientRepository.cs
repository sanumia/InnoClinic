using Microsoft.EntityFrameworkCore;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Domain.Entities;
using Profiles.Infrastructure.Persistence;

namespace Profiles.Infrastructure.Repositories;

public class PatientRepository(ProfilesDbContext context)
    : BaseRepository<Patient>(context), IPatientRepository
{
    public Task<Patient?> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default) =>
        _dbSet.FirstOrDefaultAsync(x => x.AccountId == accountId, ct);

    public Task<bool> ExistsByAccountIdAsync(Guid accountId, CancellationToken ct = default) =>
        _dbSet.AnyAsync(x => x.AccountId == accountId, ct);

    public async Task<IReadOnlyList<Patient>> SearchAsync(string? lastName, string? phone, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            var normalizedLastName = lastName.Trim();
            query = query.Where(x => x.LastName.Contains(normalizedLastName));
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            var normalizedPhone = phone.Trim();
            query = query.Where(x => x.Phone.Contains(normalizedPhone));
        }

        return await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync(ct);
    }
}
