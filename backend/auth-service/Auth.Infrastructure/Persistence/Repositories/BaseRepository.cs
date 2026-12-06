using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : Entity
{
    protected readonly AuthDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(AuthDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, ct);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking().ToListAsync(ct);
    }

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

    public virtual async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} with Id '{id}' was not found");

        _dbSet.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }
}
