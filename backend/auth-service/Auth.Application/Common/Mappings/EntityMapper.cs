using Auth.Application.DTOs;
using Auth.Domain.Common;
using Auth.Domain.Entities;

namespace Auth.Application.Common.Mappings;

public static class EntityMapper
{
    public static PermissionResponse ToResponse(Permission permission) =>
        new(permission.Id, permission.Name);

    public static RoleResponse ToResponse(Role role) =>
        new(
            role.Id,
            role.Name,
            role.CreatedAt,
            role.Permissions.Select(ToResponse).ToList());

    public static RefreshTokenResponse ToResponse(RefreshToken token) =>
        new(token.Id, token.UserId, token.CreatedAt, token.ExpiresAt, token.RevokedAt, token.IsActive);
}
