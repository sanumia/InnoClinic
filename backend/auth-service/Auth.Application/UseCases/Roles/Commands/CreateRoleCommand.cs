using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.UseCases.Roles;
using Auth.Application.Common.Mappings;
using Auth.Application.DTOs;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Roles.Commands;

public record CreateRoleCommand(string Name, IReadOnlyList<Guid> PermissionIds) : IRequest<Result<RoleResponse>>;

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<RoleResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IRoleRepository _roles;
    private readonly IPermissionRepository _permissions;

    public CreateRoleCommandHandler(ICurrentUser current, IRoleRepository roles, IPermissionRepository permissions)
    {
        _current = current;
        _roles = roles;
        _permissions = permissions;
    }

    public async Task<Result<RoleResponse>> Handle(CreateRoleCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.RolesWrite))
            return Result<RoleResponse>.Failure(AccessErrors.Forbidden);

        var name = command.Name.Trim();
        if (await _roles.ExistsByNameAsync(name, ct))
            return Result<RoleResponse>.Failure(RoleErrors.NameAlreadyExists);

        var loaded = await PermissionLoader.LoadAsync(_permissions, command.PermissionIds, ct);
        if (loaded.IsFailure)
            return Result<RoleResponse>.Failure(loaded.Error);

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = name,
            CreatedAt = DateTime.UtcNow,
            Permissions = loaded.Value
        };

        await _roles.AddAsync(role, ct);
        return Result<RoleResponse>.Success(EntityMapper.ToResponse(role));
    }
}
