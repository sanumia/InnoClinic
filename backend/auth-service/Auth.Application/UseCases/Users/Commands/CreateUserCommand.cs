using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.DTOs;
using Auth.Application.Email;
using Auth.Application.Security.Interfaces;
using Auth.Application.UseCases.Auth;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.UseCases.Users.Commands;

public record CreateUserCommand(string Name, string Email, string Password, Guid RoleId) : IRequest<Result<UserResponse>>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IPasswordHasher _hasher;
    private readonly IMapper _mapper;
    private readonly UserAccountEmailFlow _emails;

    public CreateUserCommandHandler(
        ICurrentUser current,
        IUserRepository users,
        IRoleRepository roles,
        IPasswordHasher hasher,
        IMapper mapper,
        UserAccountEmailFlow emails)
    {
        _current = current;
        _users = users;
        _roles = roles;
        _hasher = hasher;
        _mapper = mapper;
        _emails = emails;
    }

    public async Task<Result<UserResponse>> Handle(CreateUserCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.UsersWrite))
            return Result<UserResponse>.Failure(AccessErrors.Forbidden);

        var email = command.Email.Trim().ToLowerInvariant();
        if (await _users.ExistsByEmailAsync(email, ct))
            return Result<UserResponse>.Failure(UserErrors.EmailAlreadyExists);

        var role = await _roles.GetByIdAsync(command.RoleId, ct);
        if (role is null)
            return Result<UserResponse>.Failure(UserErrors.RoleNotFound);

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
        await _emails.SendRegistrationConfirmationAsync(user, confirmationToken, ct);

        return Result<UserResponse>.Success(_mapper.Map<UserResponse>(user));
    }
}
