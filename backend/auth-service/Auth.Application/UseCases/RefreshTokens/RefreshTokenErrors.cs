using Auth.Domain.Common;

namespace Auth.Application.UseCases.RefreshTokens;

public static class RefreshTokenErrors
{
    public static readonly Error NotFound =
        new("RefreshToken.NotFound", "Refresh token was not found.");
}
