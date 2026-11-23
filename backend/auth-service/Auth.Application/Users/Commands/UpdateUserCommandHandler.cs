using Auth.Application.DTOs;
using Auth.Domain.Common;
using Auth.Domain.Entities;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.Users.Commands;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserResponse>>
{
    private IUserRepository _userRepository;
    private IMapper _mapper;
    public UpdateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Result<UserResponse>> Handle(UpdateUserCommand command, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(command.UserId, ct);
        if (user is null)
            return Result<UserResponse>.Failure(UserErrors.NotFound);

        var email = command.Email.Trim().ToLowerInvariant();

        if (email != user.Email && await _userRepository.ExistsByEmailAsync(email, ct))
            return Result<UserResponse>.Failure(UserErrors.EmailAlreadyExists);

        user.Name = command.Name.Trim();
        user.Email = email;

        await _userRepository.UpdateAsync(user, ct);

        return Result<UserResponse>.Success(_mapper.Map<UserResponse>(user));
    }
}
