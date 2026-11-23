using Auth.Application.Email.Abstractions;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Auth.Infrastructure.Security;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<Result> SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        try
        {
            var mime = new MimeMessage();
            mime.From.Add(new MailboxAddress(_config["Email:FromName"], _config["Email:FromAddress"]));
            mime.To.Add(MailboxAddress.Parse(message.To));
            mime.Subject = message.Subject;
            mime.Body = new TextPart(message.IsHtml ? "html" : "plain") { Text = message.Body };

            using var client = new SmtpClient();

            await client.ConnectAsync(
                _config["Email:Host"],
                int.Parse(_config["Email:Port"] ?? "587"),
                SecureSocketOptions.Auto,
                ct);

            var user = _config["Email:User"];
            if (!string.IsNullOrEmpty(user))
                await client.AuthenticateAsync(user, _config["Email:Password"], ct);

            await client.SendAsync(mime, ct);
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
}
