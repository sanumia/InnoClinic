using Auth.Application.DTOs;
using Auth.Application.Email.Abstractions;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Auth.Application.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private const string DefaultRoleName = "Patient";
    private const int AccessTokenMinutes = 15;

    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IEmailService _emailService;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        IUserRepository users,
        IRoleRepository roles,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher hasher,
        IJwtTokenGenerator jwt,
        IEmailService emailService,
        ILogger<RegisterCommandHandler> logger)
    {
        _users = users;
        _roles = roles;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _jwt = jwt;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        if (await _users.ExistsByEmailAsync(email, ct))
            return Result<AuthResponse>.Failure(AuthErrors.EmailAlreadyExists);

        var role = await _roles.GetByNameAsync(DefaultRoleName, ct);
        if (role is null)
            return Result<AuthResponse>.Failure(AuthErrors.DefaultRoleNotFound);

        var user = new User
        {
            Name = command.Name.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(command.Password),
            RoleId = role.Id,
            Role = role
        };

        await _users.AddAsync(user, ct);

        var accessToken = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken(user.Id);
        await _refreshTokens.AddAsync(refreshToken, ct);

        var sent = await _emailService.SendAsync(AuthEmails.Welcome(user.Email, user.Name), ct);
        if (sent.IsFailure)
            _logger.LogWarning("Welcome email was not sent to {Email}: {Error}", user.Email, sent.Error.Code);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken,
            refreshToken.Token,
            user.Id,
            DateTime.UtcNow.AddMinutes(AccessTokenMinutes)));
    }
}
