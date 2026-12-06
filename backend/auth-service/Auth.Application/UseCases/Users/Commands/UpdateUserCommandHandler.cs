using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.DTOs;
using Auth.Application.Email;
using Auth.Domain.Common;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.UseCases.Users.Commands;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;
    private readonly UserAccountEmailFlow _emails;

    public UpdateUserCommandHandler(
        ICurrentUser current,
        IUserRepository users,
        IMapper mapper,
        UserAccountEmailFlow emails)
    {
        _current = current;
        _users = users;
        _mapper = mapper;
        _emails = emails;
    }

    public async Task<Result<UserResponse>> Handle(UpdateUserCommand command, CancellationToken ct)
    {
        var isSelf = _current.UserId == command.UserId;
        if (!isSelf && !_current.HasPermission(AppPermissions.UsersWrite))
            return Result<UserResponse>.Failure(AccessErrors.Forbidden);

        var user = await _users.GetByIdAsync(command.UserId, ct);
        if (user is null)
            return Result<UserResponse>.Failure(UserErrors.NotFound);

        var email = command.Email.Trim().ToLowerInvariant();
        string? confirmationToken = null;

        if (email != user.Email)
        {
            if (await _users.ExistsByEmailAsync(email, ct))
                return Result<UserResponse>.Failure(UserErrors.EmailAlreadyExists);

            user.Email = email;
            user.EmailConfirmed = false;
            confirmationToken = _emails.AssignConfirmationToken(user);
        }

        user.Name = command.Name.Trim();
        await _users.UpdateAsync(user, ct);

        if (confirmationToken is not null)
            await _emails.SendEmailChangeConfirmationAsync(user, confirmationToken, ct);

        return Result<UserResponse>.Success(_mapper.Map<UserResponse>(user));
    }
}
