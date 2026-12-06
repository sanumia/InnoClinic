using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.Common.Mappings;
using Auth.Application.DTOs;
using Auth.Application.UseCases.Permissions;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Permissions.Commands;

public record CreatePermissionCommand(string Name) : IRequest<Result<PermissionResponse>>;

public class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, Result<PermissionResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IPermissionRepository _permissions;

    public CreatePermissionCommandHandler(ICurrentUser current, IPermissionRepository permissions)
    {
        _current = current;
        _permissions = permissions;
    }

    public async Task<Result<PermissionResponse>> Handle(CreatePermissionCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.PermissionsWrite))
            return Result<PermissionResponse>.Failure(AccessErrors.Forbidden);

        var name = command.Name.Trim().ToLowerInvariant();
        if (await _permissions.ExistsByNameAsync(name, ct))
            return Result<PermissionResponse>.Failure(PermissionErrors.NameAlreadyExists);

        var permission = new Permission { Id = Guid.NewGuid(), Name = name };
        await _permissions.AddAsync(permission, ct);
        return Result<PermissionResponse>.Success(EntityMapper.ToResponse(permission));
    }
}

public record UpdatePermissionCommand(Guid PermissionId, string Name) : IRequest<Result<PermissionResponse>>;

public class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, Result<PermissionResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IPermissionRepository _permissions;

    public UpdatePermissionCommandHandler(ICurrentUser current, IPermissionRepository permissions)
    {
        _current = current;
        _permissions = permissions;
    }

    public async Task<Result<PermissionResponse>> Handle(UpdatePermissionCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.PermissionsWrite))
            return Result<PermissionResponse>.Failure(AccessErrors.Forbidden);

        var permission = await _permissions.GetByIdAsync(command.PermissionId, ct);
        if (permission is null)
            return Result<PermissionResponse>.Failure(PermissionErrors.NotFound);

        var name = command.Name.Trim().ToLowerInvariant();
        if (!permission.Name.Equals(name, StringComparison.Ordinal) && await _permissions.ExistsByNameAsync(name, ct))
            return Result<PermissionResponse>.Failure(PermissionErrors.NameAlreadyExists);

        permission.Name = name;
        await _permissions.UpdateAsync(permission, ct);
        return Result<PermissionResponse>.Success(EntityMapper.ToResponse(permission));
    }
}

public record DeletePermissionCommand(Guid PermissionId) : IRequest<Result>;

public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, Result>
{
    private readonly ICurrentUser _current;
    private readonly IPermissionRepository _permissions;

    public DeletePermissionCommandHandler(ICurrentUser current, IPermissionRepository permissions)
    {
        _current = current;
        _permissions = permissions;
    }

    public async Task<Result> Handle(DeletePermissionCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.PermissionsWrite))
            return Result.Failure(AccessErrors.Forbidden);

        var permission = await _permissions.GetByIdAsync(command.PermissionId, ct);
        if (permission is null)
            return Result.Failure(PermissionErrors.NotFound);

        if (await _permissions.IsAssignedAsync(permission.Id, ct))
            return Result.Failure(PermissionErrors.InUse);

        await _permissions.DeleteAsync(permission.Id, ct);
        return Result.Success();
    }
}
