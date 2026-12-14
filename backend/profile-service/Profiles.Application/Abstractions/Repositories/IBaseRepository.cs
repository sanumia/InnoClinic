using Profiles.Domain.Common;

namespace Profiles.Application.Abstractions.Repositories;

public interface IBaseRepository<T> where T : Entity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
}
