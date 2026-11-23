using Auth.Domain.Common;
using Auth.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.Users.Commands;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
{
    private readonly IUserRepository _users;

    public DeleteUserCommandHandler(IUserRepository users)
    {
        _users = users;
    }

    public async Task<Result> Handle(DeleteUserCommand command, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(command.UserId, ct);
        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        await _users.DeleteAsync(command.UserId, ct);
        return Result.Success();
    }
}
