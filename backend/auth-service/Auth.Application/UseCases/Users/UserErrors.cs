using Auth.Domain.Common;

namespace Auth.Application.UseCases.Users;

public static class UserErrors
{
    public static readonly Error NotFound =
        new ("User.NotFound", "User was not found");

    public static readonly Error RoleNotFound =
        new("User.RoleNotFound", "Role was not found");
    public static readonly Error EmailAlreadyExists =
        new("User.EmailAlreadyExists", "User with this email already exists");
}
