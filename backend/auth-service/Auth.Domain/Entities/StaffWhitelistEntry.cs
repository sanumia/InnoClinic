using Auth.Domain.Common;

namespace Auth.Domain.Entities;

public class StaffWhitelistEntry : Entity
{
    public string Email { get; set; } = default!;
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
