using System.Net;

namespace Auth.Application.Email.Abstractions;

public static class AuthEmails
{
    public static EmailMessage ConfirmEmail(string to, string name, string link) => new(
        To: to,
        Subject: "Confirm your email",
        Body: $"""
            <p>Hello, {WebUtility.HtmlEncode(name)}!</p>
            <p><a href="{link}">Confirm your email</a></p>
            <p>The link is valid for 24 hours.</p>
            """);

    public static EmailMessage LoginCode(string to, string code) => new(
        To: to,
        Subject: "Your login code",
        Body: $"<p>Your code: <b>{code}</b></p><p>It expires in 5 minutes.</p>");

    public static EmailMessage Welcome(string to, string name) => new(
    To: to,
    Subject: "Welcome to InnoClinic",
    Body: $"<p>Hello, {WebUtility.HtmlEncode(name)}!</p><p>Your account has been created.</p>");

    public static EmailMessage LoginNotification(string to, string name, DateTime whenUtc) => new(
        To: to,
        Subject: "New sign-in to your account",
        Body: $"""
        <p>Hello, {WebUtility.HtmlEncode(name)}!</p>
        <p>A sign-in to your account was made on {whenUtc:yyyy-MM-dd HH:mm} UTC.</p>
        <p>If it was not you, change your password.</p>
        """);
}
