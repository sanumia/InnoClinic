using Auth.Domain.Entities;

namespace Auth.Domain.Interfaces;

public interface IStaffWhitelistRepository : IBaseRepository<StaffWhitelistEntry>
{
    Task<StaffWhitelistEntry?> GetByEmailAsync(string email, CancellationToken ct = default);
}
