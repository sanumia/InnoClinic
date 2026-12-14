using Microsoft.EntityFrameworkCore;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Domain.Common;
using Profiles.Infrastructure.Persistence;

namespace Profiles.Infrastructure.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : Entity
{
    protected readonly ProfilesDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(ProfilesDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(x => x.Id == id, ct);

    public virtual async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        await _dbSet.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
            _dbSet.Update(entity);

        await _context.SaveChangesAsync(ct);
    }
}
