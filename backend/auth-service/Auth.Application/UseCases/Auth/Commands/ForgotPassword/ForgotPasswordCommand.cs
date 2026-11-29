using Auth.Application.Email;
using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<Result>;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result>
{
    private readonly UserAccountEmailFlow _emails;

    public ForgotPasswordCommandHandler(UserAccountEmailFlow emails) => _emails = emails;

    public Task<Result> Handle(ForgotPasswordCommand command, CancellationToken ct) =>
        _emails.RecoveryEmailAsync(command.Email, ct);
}
