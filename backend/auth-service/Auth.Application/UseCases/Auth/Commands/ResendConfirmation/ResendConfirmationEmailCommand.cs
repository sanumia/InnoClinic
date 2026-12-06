using Auth.Application.Email;
using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.ResendConfirmation;

public record ResendConfirmationEmailCommand(string Email) : IRequest<Result>;

public class ResendConfirmationEmailCommandHandler
    : IRequestHandler<ResendConfirmationEmailCommand, Result>
{
    private readonly UserAccountEmailFlow _emails;

    public ResendConfirmationEmailCommandHandler(UserAccountEmailFlow emails) => _emails = emails;

    public Task<Result> Handle(ResendConfirmationEmailCommand command, CancellationToken ct) =>
        _emails.ResendConfirmationEmailAsync(command.Email, ct);
}
