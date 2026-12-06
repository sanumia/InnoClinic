using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.DTOs;
using Auth.Application.UseCases.Users;
using Auth.Domain.Common;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.UseCases.Users.Queries;

public record GetUserByEmailQuery(string Email) : IRequest<Result<UserResponse>>;

public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, Result<UserResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public GetUserByEmailQueryHandler(ICurrentUser current, IUserRepository users, IMapper mapper)
    {
        _current = current;
        _users = users;
        _mapper = mapper;
    }

    public async Task<Result<UserResponse>> Handle(GetUserByEmailQuery query, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(query.Email.Trim().ToLowerInvariant(), ct);
        if (user is null)
            return Result<UserResponse>.Failure(UserErrors.NotFound);

        if (_current.UserId != user.Id && !_current.HasPermission(AppPermissions.UsersRead))
            return Result<UserResponse>.Failure(AccessErrors.Forbidden);

        return Result<UserResponse>.Success(_mapper.Map<UserResponse>(user));
    }
}
