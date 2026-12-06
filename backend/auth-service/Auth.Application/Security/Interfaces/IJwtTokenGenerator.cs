using Auth.Domain.Entities;

namespace Auth.Application.Security.Interfaces;

public readonly record struct GeneratedAccessToken(string Token, DateTime ExpiresAt);

public interface IJwtTokenGenerator
{
    GeneratedAccessToken GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(Guid userId);
}
