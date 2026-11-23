using Auth.Domain.Entities;

namespace Auth.Domain.Common;

public class Permission : Entity
{
    public string Name { get; set; } = string.Empty;
    public List<Role> Roles { get; set; } = new();
}
