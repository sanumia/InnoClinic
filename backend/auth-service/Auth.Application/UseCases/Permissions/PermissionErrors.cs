using Auth.Domain.Common;

namespace Auth.Application.UseCases.Permissions;

public static class PermissionErrors
{
    public static readonly Error NotFound =
        new("Permission.NotFound", "Permission was not found.");

    public static readonly Error NameAlreadyExists =
        new("Permission.NameAlreadyExists", "A permission with this name already exists.");

    public static readonly Error InUse =
        new("Permission.InUse", "Permission is assigned to a role and cannot be deleted.");
}
