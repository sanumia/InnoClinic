using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.DTOs;
using Auth.Application.UseCases.Users;
using Auth.Domain.Common;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.UseCases.Users.Queries;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<IReadOnlyList<UserResponse>>>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public GetAllUsersQueryHandler(ICurrentUser current, IUserRepository users, IMapper mapper)
    {
        _current = current;
        _users = users;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<UserResponse>>> Handle(GetAllUsersQuery query, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.UsersRead))
            return Result<IReadOnlyList<UserResponse>>.Failure(AccessErrors.Forbidden);

        var users = await _users.GetAllAsync(ct);
        return Result<IReadOnlyList<UserResponse>>.Success(_mapper.Map<IReadOnlyList<UserResponse>>(users));
    }
}