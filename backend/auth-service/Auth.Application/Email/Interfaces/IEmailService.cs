using Auth.Application.Email.Abstractions;
using Auth.Domain.Common;

namespace Auth.Application.Security.Interfaces;

public interface IEmailService
{
    Task<Result> SendAsync(EmailMessage message, CancellationToken ct = default);
}
