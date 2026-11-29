using Auth.Application.Email;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(string Email, string Token, string NewPassword) : IRequest<Result>;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _hasher;
    private readonly UserAccountEmailFlow _emails;

    public ResetPasswordCommandHandler(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher hasher,
        UserAccountEmailFlow emails)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _emails = emails;
    }

    public async Task<Result> Handle(ResetPasswordCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct);
        var expired = user?.PasswordResetTokenExpiresAt is null || user.PasswordResetTokenExpiresAt < DateTime.UtcNow;

        if (user is null || expired || !TokenHasher.Matches(command.Token, user.PasswordResetTokenHash))
            return Result.Failure(AuthErrors.ResetInvalid);

        user.PasswordHash = _hasher.Hash(command.NewPassword);
        user.PasswordResetTokenHash = null;
        user.PasswordResetTokenExpiresAt = null;
        await _users.UpdateAsync(user, ct);
        await _refreshTokens.RevokeAllForUserAsync(user.Id, ct);
        await _emails.SendPasswordChangedAsync(user, ct);
        return Result.Success();
    }
}
