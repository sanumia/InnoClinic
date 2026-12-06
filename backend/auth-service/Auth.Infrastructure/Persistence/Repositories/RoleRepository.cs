using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence.Repositories;

public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
    public RoleRepository(AuthDbContext context) : base(context) { }

    public override async Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _dbSet.Include(r => r.Permissions).FirstOrDefaultAsync(r => r.Id == id, ct);

    public override async Task<IEnumerable<Role>> GetAllAsync(CancellationToken ct = default) =>
        await _dbSet.AsNoTracking().Include(r => r.Permissions).ToListAsync(ct);

    public async Task<Role?> GetByNameAsync(string name, CancellationToken ct = default) =>
        await _dbSet.Include(r => r.Permissions).FirstOrDefaultAsync(r => r.Name == name, ct);

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default) =>
        await _dbSet.AnyAsync(r => r.Name == name, ct);

    public async Task<bool> HasUsersAsync(Guid roleId, CancellationToken ct = default) =>
        await _context.Users.AnyAsync(u => u.RoleId == roleId, ct);
}
