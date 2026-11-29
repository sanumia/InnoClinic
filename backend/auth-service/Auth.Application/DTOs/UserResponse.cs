using Auth.Domain.Entities;

namespace Auth.Application.DTOs;

public record UserResponse(
    Guid Id,
    string Name,
    string Email,
    bool EmailConfirmed,
    string Role,
    IReadOnlyList<string> Permissions);
