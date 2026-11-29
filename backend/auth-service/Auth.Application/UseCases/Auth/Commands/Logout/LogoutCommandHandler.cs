using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IRefreshTokenRepository _refreshTokens;

    public LogoutCommandHandler(IRefreshTokenRepository refreshTokens)
    {
        _refreshTokens = refreshTokens;
    }

    public async Task<Result> Handle(LogoutCommand command, CancellationToken ct)
    {
        var token = await _refreshTokens.GetByTokenAsync(command.RefreshToken, ct);

        if (token is null || token.RevokedAt is not null)
            return Result.Success();

        token.RevokedAt = DateTime.UtcNow;
        await _refreshTokens.UpdateAsync(token, ct);

        return Result.Success();
    }
}
