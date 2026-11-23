using Auth.Domain.Common;

namespace Auth.Application.Email.Abstractions;

public static class EmailErrors
{
    public static readonly Error SendFailed =
        new("Email.SendFailed", "Failed to send the email.");
}
