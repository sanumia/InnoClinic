using Auth.Application.DTOs;
using Auth.Application.Email;
using Auth.Domain.Common;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.ConfirmEmail;

public record ConfirmEmailCommand(string Email, string Token) : IRequest<Result<AuthResponse>>;

public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, Result<AuthResponse>>
{
    private readonly UserAccountEmailFlow _emails;

    public ConfirmEmailCommandHandler(UserAccountEmailFlow emails) => _emails = emails;

    public Task<Result<AuthResponse>> Handle(ConfirmEmailCommand command, CancellationToken ct) =>
        _emails.ConfirmEmailAsync(command.Email, command.Token, ct);
}
