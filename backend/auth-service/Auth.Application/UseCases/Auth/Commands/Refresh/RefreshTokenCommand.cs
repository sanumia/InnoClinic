using Auth.Application.DTOs;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.Refresh;

public record RefreshTokenCommand(string RefreshToken) : IRequest<Result<AuthResponse>>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IJwtTokenGenerator _jwt;

    public RefreshTokenCommandHandler(IRefreshTokenRepository refreshTokens, IJwtTokenGenerator jwt)
    {
        _refreshTokens = refreshTokens;
        _jwt = jwt;
    }

    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand command, CancellationToken ct)
    {
        var stored = await _refreshTokens.GetByTokenAsync(command.RefreshToken, ct);
        if (stored is null)
            return Result<AuthResponse>.Failure(AuthErrors.InvalidRefreshToken);

        if (stored.RevokedAt is not null)
        {
            if (!string.IsNullOrEmpty(stored.ReplacedByToken))
                await _refreshTokens.RevokeAllForUserAsync(stored.UserId, ct);

            return Result<AuthResponse>.Failure(AuthErrors.InvalidRefreshToken);
        }

        if (stored.ExpiresAt <= DateTime.UtcNow || stored.User is null)
            return Result<AuthResponse>.Failure(AuthErrors.InvalidRefreshToken);

        var accessToken = _jwt.GenerateAccessToken(stored.User);
        var replacement = _jwt.GenerateRefreshToken(stored.UserId);
        await _refreshTokens.RotateAsync(stored, replacement, ct);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken.Token,
            replacement.Token,
            stored.UserId,
            accessToken.ExpiresAt));
    }
}
