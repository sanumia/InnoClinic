using Auth.Domain.Common;

namespace Auth.Application.Email.Abstractions;

public static class EmailErrors
{
    public static readonly Error SendFailed =
        new("Email.SendFailed", "Failed to send the email.");

    public static readonly Error NotConfigured =
        new("Email.NotConfigured", "Email sending is not configured.");
}
