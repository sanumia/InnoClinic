using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.Common.Mappings;
using Auth.Application.DTOs;
using Auth.Application.UseCases.Permissions;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Permissions.Queries;

public record GetPermissionByIdQuery(Guid PermissionId) : IRequest<Result<PermissionResponse>>;

public class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, Result<PermissionResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IPermissionRepository _permissions;

    public GetPermissionByIdQueryHandler(ICurrentUser current, IPermissionRepository permissions)
    {
        _current = current;
        _permissions = permissions;
    }

    public async Task<Result<PermissionResponse>> Handle(GetPermissionByIdQuery query, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.PermissionsRead))
            return Result<PermissionResponse>.Failure(AccessErrors.Forbidden);

        var permission = await _permissions.GetByIdAsync(query.PermissionId, ct);
        if (permission is null)
            return Result<PermissionResponse>.Failure(PermissionErrors.NotFound);

        return Result<PermissionResponse>.Success(EntityMapper.ToResponse(permission));
    }
}

public record GetAllPermissionsQuery : IRequest<Result<IReadOnlyList<PermissionResponse>>>;

public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, Result<IReadOnlyList<PermissionResponse>>>
{
    private readonly ICurrentUser _current;
    private readonly IPermissionRepository _permissions;

    public GetAllPermissionsQueryHandler(ICurrentUser current, IPermissionRepository permissions)
    {
        _current = current;
        _permissions = permissions;
    }

    public async Task<Result<IReadOnlyList<PermissionResponse>>> Handle(GetAllPermissionsQuery query, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.PermissionsRead))
            return Result<IReadOnlyList<PermissionResponse>>.Failure(AccessErrors.Forbidden);

        var permissions = await _permissions.GetAllAsync(ct);
        return Result<IReadOnlyList<PermissionResponse>>.Success(permissions.Select(EntityMapper.ToResponse).ToList());
    }
}
