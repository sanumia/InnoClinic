using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.Email;
using Auth.Application.UseCases.Users;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.ChangePassword;

public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : IRequest<Result>;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _hasher;
    private readonly UserAccountEmailFlow _emails;

    public ChangePasswordCommandHandler(
        ICurrentUser current,
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher hasher,
        UserAccountEmailFlow emails)
    {
        _current = current;
        _users = users;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _emails = emails;
    }

    public async Task<Result> Handle(ChangePasswordCommand command, CancellationToken ct)
    {
        if (_current.UserId != command.UserId)
            return Result.Failure(AccessErrors.Forbidden);

        var user = await _users.GetByIdAsync(command.UserId, ct);
        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        if (!_hasher.Verify(command.CurrentPassword, user.PasswordHash))
            return Result.Failure(AuthErrors.InvalidCredentials);

        if (_hasher.Verify(command.NewPassword, user.PasswordHash))
            return Result.Failure(AuthErrors.PasswordUnchanged);

        user.PasswordHash = _hasher.Hash(command.NewPassword);
        await _users.UpdateAsync(user, ct);
        await _refreshTokens.RevokeAllForUserAsync(user.Id, ct);
        await _emails.SendPasswordChangedAsync(user, ct);
        return Result.Success();
    }
}
