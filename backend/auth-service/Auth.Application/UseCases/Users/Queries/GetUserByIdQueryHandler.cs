using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.DTOs;
using Auth.Application.UseCases.Users;
using Auth.Domain.Common;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.UseCases.Users.Queries;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public GetUserByIdQueryHandler(ICurrentUser current, IUserRepository users, IMapper mapper)
    {
        _current = current;
        _users = users;
        _mapper = mapper;
    }

    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery query, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(query.UserId, ct);
        if (user is null)
            return Result<UserResponse>.Failure(UserErrors.NotFound);

        if (_current.UserId != user.Id && !_current.HasPermission(AppPermissions.UsersRead))
            return Result<UserResponse>.Failure(AccessErrors.Forbidden);

        return Result<UserResponse>.Success(_mapper.Map<UserResponse>(user));
    }
}
