using Auth.Application.DTOs;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace Auth.Application.Email.Abstractions;

public abstract class AccountEmailFlow
{
    private readonly IEmailService _email;
    private readonly ILogger _logger;

    protected AccountEmailFlow(IEmailService email, ILogger logger)
    {
        _email = email;
        _logger = logger;
    }

    public string GenerateToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    public async Task<Result> SendEmailAsync(EmailMessage message, CancellationToken ct = default)
    {
        var result = await _email.SendAsync(message, ct);
        if (result.IsFailure)
            _logger.LogWarning("Email '{Subject}' was not sent to {To}: {Error}", message.Subject, message.To, result.Error.Code);

        return result;
    }

    public abstract Task<Result<AuthResponse>> ConfirmEmailAsync(string email, string token, CancellationToken ct);

    public abstract Task<Result> ResendConfirmationEmailAsync(string email, CancellationToken ct);

    public abstract Task<Result> RecoveryEmailAsync(string email, CancellationToken ct);
}
