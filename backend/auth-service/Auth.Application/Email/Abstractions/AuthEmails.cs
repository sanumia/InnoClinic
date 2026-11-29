using System.Net;

namespace Auth.Application.Email.Abstractions;

public static class AuthEmails
{
    public static EmailMessage ConfirmEmail(string to, string name, string link) => new(
        To: to,
        Subject: "Confirm your email",
        Body: $"""
            <p>Hello, {WebUtility.HtmlEncode(name)}!</p>
            <p>Your InnoClinic account was created. Confirm your email to finish registration.</p>
            <p><a href="{link}">Confirm your email</a></p>
            <p>The link is valid for 24 hours.</p>
            """);

    public static EmailMessage EmailChangeConfirmation(string to, string name, string link) => new(
        To: to,
        Subject: "Confirm your new email",
        Body: $"""
            <p>Hello, {WebUtility.HtmlEncode(name)}!</p>
            <p>You asked to change the email address of your InnoClinic account to this one.</p>
            <p><a href="{link}">Confirm the new email</a></p>
            <p>The link is valid for 24 hours. Your old email stays active until you confirm.</p>
            """);

    public static EmailMessage LoginNotification(string to, string name, DateTime whenUtc) => new(
        To: to,
        Subject: "New sign-in to your account",
        Body: $"""
            <p>Hello, {WebUtility.HtmlEncode(name)}!</p>
            <p>A sign-in to your account was made on {whenUtc:yyyy-MM-dd HH:mm} UTC.</p>
            <p>If it was not you, change your password.</p>
            """);

    public static EmailMessage PasswordRecovery(string to, string name, string token, DateTime expiresAtUtc) => new(
        To: to,
        Subject: "Recover your account",
        Body: $"""
            <p>Hello, {WebUtility.HtmlEncode(name)}!</p>
            <p>Use this token to set a new password:</p>
            <p><b>{WebUtility.HtmlEncode(token)}</b></p>
            <p>Send it to <code>POST /api/auth/reset-password</code> together with your email and the new password.</p>
            <p>The token expires at {expiresAtUtc:yyyy-MM-dd HH:mm} UTC.</p>
            """);

    public static EmailMessage PasswordChanged(string to, string name) => new(
        To: to,
        Subject: "Your password was changed",
        Body: $"""
            <p>Hello, {WebUtility.HtmlEncode(name)}!</p>
            <p>The password for your InnoClinic account was just changed.</p>
            <p>If it was not you, recover the account immediately.</p>
            """);
}
