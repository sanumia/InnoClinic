using Auth.Application.DTOs;
using Auth.Application.Email;
using Auth.Application.Security.Interfaces;
using Auth.Application.UseCases.Auth;
using Auth.Application.UseCases.Auth.Commands.Register;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<Guid>>
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IStaffWhitelistRepository _whitelist;
    private readonly IPasswordHasher _hasher;
    private readonly UserAccountEmailFlow _emails;
    private readonly StaffRegistrationOptions _staffOptions;

    public RegisterCommandHandler(
        IUserRepository users,
        IRoleRepository roles,
        IStaffWhitelistRepository whitelist,
        IPasswordHasher hasher,
        UserAccountEmailFlow emails,
        IOptions<StaffRegistrationOptions> staffOptions)
    {
        _users = users;
        _roles = roles;
        _whitelist = whitelist;
        _hasher = hasher;
        _emails = emails;
        _staffOptions = staffOptions.Value;
    }

    public async Task<Result<Guid>> Handle(RegisterCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        if (await _users.ExistsByEmailAsync(email, ct))
            return Result<Guid>.Failure(AuthErrors.EmailAlreadyExists);

        var domain = email.Split('@').LastOrDefault();
        var isStaffDomain = !string.IsNullOrEmpty(domain) &&
            _staffOptions.AllowedDomains.Contains(domain, StringComparer.OrdinalIgnoreCase);

        if (isStaffDomain)
        {
            var whitelisted = await _whitelist.GetByEmailAsync(email, ct);
            if (whitelisted is null)
                return Result<Guid>.Failure(AuthErrors.StaffEmailNotPreApproved);
        }

        // Пока почта не подтверждена, всем ставим базовую роль Patient
        var role = await _roles.GetByNameAsync(SystemRoles.Patient, ct);
        if (role is null)
            return Result<Guid>.Failure(AuthErrors.DefaultRoleNotFound);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = command.Name.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(command.Password),
            EmailConfirmed = false,
            RoleId = role.Id,
            Role = role
        };

        var confirmationToken = _emails.AssignConfirmationToken(user);
        await _users.AddAsync(user, ct);
        await _emails.SendRegistrationConfirmationAsync(user, confirmationToken, ct);

        return Result<Guid>.Success(user.Id);
    }
}