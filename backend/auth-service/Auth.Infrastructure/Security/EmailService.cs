using Auth.Application.Email;
using Auth.Application.Email.Abstractions;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Auth.Infrastructure.Security;

public class EmailService : IEmailService
{
    private readonly EmailOptions _options;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailOptions> options, ILogger<EmailService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result> SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.FromAddress))
        {
            _logger.LogWarning("Email is not configured; message '{Subject}' was skipped.", message.Subject);
            return Result.Failure(EmailErrors.NotConfigured);
        }

        try
        {
            var mime = new MimeMessage();
            mime.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
            mime.To.Add(MailboxAddress.Parse(message.To));
            mime.Subject = message.Subject;
            mime.Body = new TextPart(message.IsHtml ? "html" : "plain") { Text = message.Body };

            using var client = new SmtpClient
            {
                Timeout = _options.TimeoutMs
            };

            await client.ConnectAsync(
                _options.Host,
                _options.Port,
                ParseSecurity(_options.Security),
                ct);

            if (!string.IsNullOrWhiteSpace(_options.User))
                await client.AuthenticateAsync(_options.User, _options.Password ?? string.Empty, ct);

            await client.SendAsync(FormatOptions.Default, new SendRequest(mime), ct);
            await client.DisconnectAsync(true, ct);

            _logger.LogInformation("Email '{Subject}' sent to {To}", message.Subject, message.To);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email '{Subject}' to {To}", message.Subject, message.To);
            return Result.Failure(EmailErrors.SendFailed);
        }
    }

    private static SecureSocketOptions ParseSecurity(string? value) =>
        Enum.TryParse<SecureSocketOptions>(value, ignoreCase: true, out var parsed)
            ? parsed
            : SecureSocketOptions.Auto;
}
