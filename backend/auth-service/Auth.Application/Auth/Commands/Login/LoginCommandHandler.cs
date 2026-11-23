using Auth.Application.DTOs;
using Auth.Application.Email.Abstractions;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Auth.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private const int AccessTokenMinutes = 15;

    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IEmailService _emailService;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher hasher,
        IJwtTokenGenerator jwt,
        IEmailService emailService,
        ILogger<LoginCommandHandler> logger)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _jwt = jwt;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        var user = await _users.GetByEmailAsync(email, ct);

        if (user is null || !_hasher.Verify(command.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure(AuthErrors.InvalidCredentials);

        var accessToken = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken(user.Id);
        await _refreshTokens.AddAsync(refreshToken, ct);

        var sent = await _emailService.SendAsync(
            AuthEmails.LoginNotification(user.Email, user.Name, DateTime.UtcNow), ct);
        if (sent.IsFailure)
        {

            _logger.LogWarning("Login email was not sent to {Email}: {Error}", user.Email, sent.Error.Code);
        }

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken,
            refreshToken.Token,
            user.Id,
            DateTime.UtcNow.AddMinutes(AccessTokenMinutes)));
    }
}

