using Auth.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Entities;

public class Role : Entity
{
    public DateTime? CreatedAt { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public Guid? LastModifiedBy { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Permission> Permissions { get; set; } = new();
    public List<User> Users { get; set; } = new();
}
