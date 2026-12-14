using Auth.Application.Email;
using Auth.Application.UseCases.Auth;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace Auth.Application.UseCases.Admin.Commands;

public class AddStaffToWhitelistCommandHandler : IRequestHandler<AddStaffToWhitelistCommand, Result<Guid>>
{
    private readonly IStaffWhitelistRepository _whitelist;
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly StaffRegistrationOptions _options;

    public AddStaffToWhitelistCommandHandler(
        IStaffWhitelistRepository whitelist,
        IUserRepository users,
        IRoleRepository roles,
        IOptions<StaffRegistrationOptions> options)
    {
        _whitelist = whitelist;
        _users = users;
        _roles = roles;
        _options = options.Value;
    }

    public async Task<Result<Guid>> Handle(AddStaffToWhitelistCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var domain = email.Split('@').LastOrDefault();

        if (string.IsNullOrEmpty(domain) ||
            !_options.AllowedDomains.Contains(domain, StringComparer.OrdinalIgnoreCase))
        {
            return Result<Guid>.Failure(AuthErrors.InvalidStaffDomain);
        }

        if (command.RoleName is not (SystemRoles.Doctor or SystemRoles.Receptionist))
            return Result<Guid>.Failure(AuthErrors.InvalidStaffRole);

        if (await _users.ExistsByEmailAsync(email, ct) ||
            await _whitelist.GetByEmailAsync(email, ct) is not null)
        {
            return Result<Guid>.Failure(AuthErrors.EmailAlreadyExists);
        }

        var role = await _roles.GetByNameAsync(command.RoleName, ct);
        if (role is null)
            return Result<Guid>.Failure(AuthErrors.RoleNotFound);

        var entry = new StaffWhitelistEntry
        {
            Id = Guid.NewGuid(),
            Email = email,
            RoleId = role.Id,
        };

        await _whitelist.AddAsync(entry, ct);
        return Result<Guid>.Success(entry.Id);
    }
}
