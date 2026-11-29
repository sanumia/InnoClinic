using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.UseCases.Roles;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Roles.Commands;

public record DeleteRoleCommand(Guid RoleId) : IRequest<Result>;

public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, Result>
{
    private readonly ICurrentUser _current;
    private readonly IRoleRepository _roles;

    public DeleteRoleCommandHandler(ICurrentUser current, IRoleRepository roles)
    {
        _current = current;
        _roles = roles;
    }

    public async Task<Result> Handle(DeleteRoleCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.RolesWrite))
            return Result.Failure(AccessErrors.Forbidden);

        var role = await _roles.GetByIdAsync(command.RoleId, ct);
        if (role is null)
            return Result.Failure(RoleErrors.NotFound);

        if (SystemRoles.IsSystem(role.Name))
            return Result.Failure(RoleErrors.SystemRole);

        if (await _roles.HasUsersAsync(role.Id, ct))
            return Result.Failure(RoleErrors.InUse);

        await _roles.DeleteAsync(role.Id, ct);
        return Result.Success();
    }
}
