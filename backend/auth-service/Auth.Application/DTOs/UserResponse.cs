using Auth.Domain.Entities;

namespace Auth.Application.DTOs;

public record UserResponse(Guid id, string Name, string Email, string Role, IReadOnlyList<string> Permissions);
