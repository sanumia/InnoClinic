using Auth.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.Auth;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials =
        new("Auth.InvalidCredentials", "Email or password is incorrect.");

    public static readonly Error EmailAlreadyExists =
        new("Auth.EmailAlreadyExists", "A user with this email already exists.");

    public static readonly Error DefaultRoleNotFound =
        new("Auth.DefaultRoleNotFound", "Default role is not configured.");
}
