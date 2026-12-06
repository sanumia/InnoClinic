using Auth.Domain.Common;

namespace Auth.Application.UseCases.Roles;

public static class RoleErrors
{
    public static readonly Error NotFound =
        new("Role.NotFound", "Role was not found.");

    public static readonly Error NameAlreadyExists =
        new("Role.NameAlreadyExists", "A role with this name already exists.");

    public static readonly Error InUse =
        new("Role.InUse", "Role is assigned to users and cannot be deleted.");

    public static readonly Error SystemRole =
        new("Role.SystemRole", "A system role cannot be renamed or deleted.");
}
