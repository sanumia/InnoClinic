using Auth.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.UseCases.Auth;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials =
        new("Auth.InvalidCredentials", "Email or password is incorrect.");

    public static readonly Error EmailAlreadyExists =
        new("Auth.EmailAlreadyExists", "A user with this email already exists.");

    public static readonly Error DefaultRoleNotFound =
        new("Auth.DefaultRoleNotFound", "Default role is not configured.");

    public static readonly Error InvalidRefreshToken =
        new("Auth.InvalidRefreshToken", "Refresh token is invalid or expired.");

    public static readonly Error ConfirmationInvalid =
        new("Auth.ConfirmationInvalid", "Email confirmation token is invalid or expired.");

    public static readonly Error ResetInvalid =
        new("Auth.ResetInvalid", "Password reset token is invalid or expired.");

    public static readonly Error PasswordUnchanged =
        new("Auth.PasswordUnchanged", "New password must be different from the current password.");
    public static readonly Error EmailNotConfirmed = 
        new("Auth.EmailNotConfirmed", "Please confirm your email address before signing in.");
    public static readonly Error InvalidStaffDomain =
        new("Auth.InvalidStaffDomain", "Email domain is not allowed for staff.");

    public static readonly Error InvalidStaffRole =
        new("Auth.InvalidStaffRole", "Only staff roles (Doctor, Receptionist) can be whitelisted.");

    public static readonly Error StaffEmailNotPreApproved =
        new("Auth.StaffEmailNotPreApproved", "This corporate email is not pre-approved by administrator.");
    public static readonly Error RoleNotFound =
        new("Auth.RoleNotFound", "Specified role was not found.");
}
