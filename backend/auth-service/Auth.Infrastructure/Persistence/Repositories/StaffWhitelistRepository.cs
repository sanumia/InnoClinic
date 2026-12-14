using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence.Repositories;

public class StaffWhitelistRepository(AuthDbContext context) : BaseRepository<StaffWhitelistEntry>(context), IStaffWhitelistRepository
{
    public async Task<StaffWhitelistEntry?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _dbSet
            .Include(x => x.Role)
                .ThenInclude(r => r.Permissions)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Email == email, ct);
    }

    public override async Task<IEnumerable<StaffWhitelistEntry>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(x => x.Role)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);
    }
}
