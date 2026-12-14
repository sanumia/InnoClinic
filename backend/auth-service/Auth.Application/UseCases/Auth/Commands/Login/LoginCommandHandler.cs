using Auth.Application.DTOs;
using Auth.Application.Email;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly UserAccountEmailFlow _emails;

    public LoginCommandHandler(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher hasher,
        IJwtTokenGenerator jwt,
        UserAccountEmailFlow emails)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _jwt = jwt;
        _emails = emails;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct);

        if (user is null || !_hasher.Verify(command.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure(AuthErrors.InvalidCredentials);

        // Запрещаем вход, пока почта не подтверждена
        if (!user.EmailConfirmed)
            return Result<AuthResponse>.Failure(AuthErrors.EmailNotConfirmed);

        var accessToken = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken(user.Id);
        await _refreshTokens.AddAsync(refreshToken, ct);
        await _emails.SendLoginNotificationAsync(user, ct);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken.Token,
            refreshToken.Token,
            user.Id,
            accessToken.ExpiresAt));
    }
}
