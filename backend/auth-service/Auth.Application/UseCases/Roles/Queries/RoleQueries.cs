using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.UseCases.Roles;
using Auth.Application.Common.Mappings;
using Auth.Application.DTOs;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Roles.Queries;

public record GetRoleByIdQuery(Guid RoleId) : IRequest<Result<RoleResponse>>;

public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, Result<RoleResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IRoleRepository _roles;

    public GetRoleByIdQueryHandler(ICurrentUser current, IRoleRepository roles)
    {
        _current = current;
        _roles = roles;
    }

    public async Task<Result<RoleResponse>> Handle(GetRoleByIdQuery query, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.RolesRead))
            return Result<RoleResponse>.Failure(AccessErrors.Forbidden);

        var role = await _roles.GetByIdAsync(query.RoleId, ct);
        if (role is null)
            return Result<RoleResponse>.Failure(RoleErrors.NotFound);

        return Result<RoleResponse>.Success(EntityMapper.ToResponse(role));
    }
}

public record GetAllRolesQuery : IRequest<Result<IReadOnlyList<RoleResponse>>>;

public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, Result<IReadOnlyList<RoleResponse>>>
{
    private readonly ICurrentUser _current;
    private readonly IRoleRepository _roles;

    public GetAllRolesQueryHandler(ICurrentUser current, IRoleRepository roles)
    {
        _current = current;
        _roles = roles;
    }

    public async Task<Result<IReadOnlyList<RoleResponse>>> Handle(GetAllRolesQuery query, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.RolesRead))
            return Result<IReadOnlyList<RoleResponse>>.Failure(AccessErrors.Forbidden);

        var roles = await _roles.GetAllAsync(ct);
        return Result<IReadOnlyList<RoleResponse>>.Success(roles.Select(EntityMapper.ToResponse).ToList());
    }
}
