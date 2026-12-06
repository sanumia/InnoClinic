using Auth.Application.DTOs;
using Auth.Application.Email;
using Auth.Application.Security.Interfaces;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;

namespace Auth.Application.UseCases.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly UserAccountEmailFlow _emails;

    public RegisterCommandHandler(
        IUserRepository users,
        IRoleRepository roles,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher hasher,
        IJwtTokenGenerator jwt,
        UserAccountEmailFlow emails)
    {
        _users = users;
        _roles = roles;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _jwt = jwt;
        _emails = emails;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        if (await _users.ExistsByEmailAsync(email, ct))
            return Result<AuthResponse>.Failure(AuthErrors.EmailAlreadyExists);

        var role = await _roles.GetByNameAsync(SystemRoles.Patient, ct);
        if (role is null)
            return Result<AuthResponse>.Failure(AuthErrors.DefaultRoleNotFound);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = command.Name.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(command.Password),
            RoleId = role.Id,
            Role = role
        };

        var confirmationToken = _emails.AssignConfirmationToken(user);
        await _users.AddAsync(user, ct);

        var accessToken = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken(user.Id);
        await _refreshTokens.AddAsync(refreshToken, ct);
        await _emails.SendRegistrationConfirmationAsync(user, confirmationToken, ct);

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken.Token,
            refreshToken.Token,
            user.Id,
            accessToken.ExpiresAt));
    }
}
