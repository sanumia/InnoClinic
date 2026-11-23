using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.Users.Commands;

public class ChangeUserRoleCommandHandler : IRequestHandler<ChangeUserRoleCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IRefreshTokenRepository _refreshTokens;

    public ChangeUserRoleCommandHandler(
        IUserRepository users,
        IRoleRepository roles,
        IRefreshTokenRepository refreshTokens)
    {
        _users = users;
        _roles = roles;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result> Handle(ChangeUserRoleCommand command, CancellationToken ct)
    {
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
