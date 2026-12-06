using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;

namespace Auth.Application.UseCases.Users.Commands;

public class ChangeUserRoleCommandHandler : IRequestHandler<ChangeUserRoleCommand, Result>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IRefreshTokenRepository _refreshTokens;

    public ChangeUserRoleCommandHandler(
        ICurrentUser current,
        IUserRepository users,
        IRoleRepository roles,
        IRefreshTokenRepository refreshTokens)
    {
        _current = current;
        _users = users;
        _roles = roles;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result> Handle(ChangeUserRoleCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.UsersWrite))
            return Result.Failure(AccessErrors.Forbidden);

        var user = await _users.GetByIdAsync(command.UserId, ct);
        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        var role = await _roles.GetByIdAsync(command.RoleId, ct);
        if (role is null)
            return Result.Failure(UserErrors.RoleNotFound);

        user.RoleId = role.Id;
        user.Role = role;
        await _users.UpdateAsync(user, ct);
        await _refreshTokens.RevokeAllForUserAsync(user.Id, ct);
        return Result.Success();
    }
}
