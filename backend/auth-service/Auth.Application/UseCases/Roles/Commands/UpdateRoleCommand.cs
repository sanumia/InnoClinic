using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.UseCases.Roles;
using Auth.Application.Common.Mappings;
using Auth.Application.DTOs;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Roles.Commands;

public record UpdateRoleCommand(Guid RoleId, string Name, IReadOnlyList<Guid> PermissionIds) : IRequest<Result<RoleResponse>>;

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result<RoleResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IRoleRepository _roles;
    private readonly IPermissionRepository _permissions;

    public UpdateRoleCommandHandler(ICurrentUser current, IRoleRepository roles, IPermissionRepository permissions)
    {
        _current = current;
        _roles = roles;
        _permissions = permissions;
    }

    public async Task<Result<RoleResponse>> Handle(UpdateRoleCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.RolesWrite))
            return Result<RoleResponse>.Failure(AccessErrors.Forbidden);

        var role = await _roles.GetByIdAsync(command.RoleId, ct);
        if (role is null)
            return Result<RoleResponse>.Failure(RoleErrors.NotFound);

        var name = command.Name.Trim();
        if (SystemRoles.IsSystem(role.Name) && !role.Name.Equals(name, StringComparison.Ordinal))
            return Result<RoleResponse>.Failure(RoleErrors.SystemRole);

        if (!role.Name.Equals(name, StringComparison.Ordinal) && await _roles.ExistsByNameAsync(name, ct))
            return Result<RoleResponse>.Failure(RoleErrors.NameAlreadyExists);

        var loaded = await PermissionLoader.LoadAsync(_permissions, command.PermissionIds, ct);
        if (loaded.IsFailure)
            return Result<RoleResponse>.Failure(loaded.Error);

        role.Name = name;
        role.LastModifiedAt = DateTime.UtcNow;
        role.LastModifiedBy = _current.UserId;
        role.Permissions.Clear();
        foreach (var permission in loaded.Value)
            role.Permissions.Add(permission);

        await _roles.UpdateAsync(role, ct);
        return Result<RoleResponse>.Success(EntityMapper.ToResponse(role));
    }
}
