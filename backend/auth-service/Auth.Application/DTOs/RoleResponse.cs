namespace Auth.Application.DTOs;

public record PermissionResponse(Guid Id, string Name);

public record RoleResponse(Guid Id, string Name, DateTime? CreatedAt, IReadOnlyList<PermissionResponse> Permissions);
