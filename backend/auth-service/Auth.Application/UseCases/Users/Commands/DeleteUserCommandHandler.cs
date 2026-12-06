using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Repositories;
using MediatR;

namespace Auth.Application.UseCases.Users.Commands;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;

    public DeleteUserCommandHandler(ICurrentUser current, IUserRepository users)
    {
        _current = current;
        _users = users;
    }

    public async Task<Result> Handle(DeleteUserCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.UsersWrite))
            return Result.Failure(AccessErrors.Forbidden);

        var user = await _users.GetByIdAsync(command.UserId, ct);
        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        await _users.DeleteAsync(command.UserId, ct);
        return Result.Success();
    }
}
