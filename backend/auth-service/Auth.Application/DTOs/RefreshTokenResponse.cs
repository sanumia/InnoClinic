namespace Auth.Application.DTOs;

public record RefreshTokenResponse(
    Guid Id,
    Guid UserId,
    DateTime CreatedAt,
    DateTime ExpiresAt,
    DateTime? RevokedAt,
    bool IsActive);

public record RefreshTokenCreatedResponse(
    Guid Id,
    Guid UserId,
    string Token,
    DateTime CreatedAt,
    DateTime ExpiresAt);
