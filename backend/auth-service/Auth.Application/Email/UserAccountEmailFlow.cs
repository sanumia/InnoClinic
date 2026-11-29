using Auth.Application.Email.Abstractions;
using Auth.Application.Security.Interfaces;
using Auth.Application.UseCases.Auth;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Auth.Application.Email;

public sealed class UserAccountEmailFlow : AccountEmailFlow
{
    private readonly IUserRepository _users;
    private readonly EmailLinkOptions _links;

    public UserAccountEmailFlow(
        IEmailService email,
        IUserRepository users,
        IOptions<EmailLinkOptions> links,
        ILogger<UserAccountEmailFlow> logger)
        : base(email, logger)
    {
        _users = users;
        _links = links.Value;
    }

    public string AssignConfirmationToken(User user)
    {
        var token = GenerateToken();
        user.EmailConfirmationTokenHash = TokenHasher.Hash(token);
        user.EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24);
        return token;
    }

    public Task<Result> SendRegistrationConfirmationAsync(User user, string token, CancellationToken ct)
    {
        var link = BuildConfirmLink(user.Email, token);
        return SendEmailAsync(AuthEmails.ConfirmEmail(user.Email, user.Name, link), ct);
    }

    public Task<Result> SendEmailChangeConfirmationAsync(User user, string token, CancellationToken ct)
    {
        var link = BuildConfirmLink(user.Email, token);
        return SendEmailAsync(AuthEmails.EmailChangeConfirmation(user.Email, user.Name, link), ct);
    }

    public Task<Result> SendLoginNotificationAsync(User user, CancellationToken ct) =>
        SendEmailAsync(AuthEmails.LoginNotification(user.Email, user.Name, DateTime.UtcNow), ct);

    public Task<Result> SendPasswordChangedAsync(User user, CancellationToken ct) =>
        SendEmailAsync(AuthEmails.PasswordChanged(user.Email, user.Name), ct);

    public override async Task<Result> ConfirmEmailAsync(string email, string token, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(email.Trim().ToLowerInvariant(), ct);
        if (user is null)
            return Result.Failure(AuthErrors.ConfirmationInvalid);

        if (user.EmailConfirmed && user.EmailConfirmationTokenHash is null)
            return Result.Success();

        var expired = user.EmailConfirmationTokenExpiresAt is null
            || user.EmailConfirmationTokenExpiresAt < DateTime.UtcNow;

        if (expired || !TokenHasher.Matches(token, user.EmailConfirmationTokenHash))
            return Result.Failure(AuthErrors.ConfirmationInvalid);

        user.EmailConfirmed = true;
        user.EmailConfirmationTokenHash = null;
        user.EmailConfirmationTokenExpiresAt = null;
        await _users.UpdateAsync(user, ct);
        return Result.Success();
    }

    public override async Task<Result> RecoveryEmailAsync(string email, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(email.Trim().ToLowerInvariant(), ct);
        if (user is null)
            return Result.Success();

        var token = GenerateToken();
        var expiresAt = DateTime.UtcNow.AddHours(1);
        user.PasswordResetTokenHash = TokenHasher.Hash(token);
        user.PasswordResetTokenExpiresAt = expiresAt;
        await _users.UpdateAsync(user, ct);

        return await SendEmailAsync(
            AuthEmails.PasswordRecovery(user.Email, user.Name, token, expiresAt),
            ct);
    }

    public override async Task<Result> ResendConfirmationEmailAsync(string email, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(email.Trim().ToLowerInvariant(), ct);
        if (user is null || user.EmailConfirmed)
            return Result.Success();

        var token = AssignConfirmationToken(user);
        await _users.UpdateAsync(user, ct);

        return await SendRegistrationConfirmationAsync(user, token, ct);
    }

    private string BuildConfirmLink(string email, string token)
    {
        var root = _links.PublicUrl.TrimEnd('/');
        return $"{root}/api/auth/confirm-email?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
    }
}
