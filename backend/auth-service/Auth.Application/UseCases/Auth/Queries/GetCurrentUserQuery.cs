using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.DTOs;
using Auth.Application.UseCases.Users;
using Auth.Domain.Common;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.UseCases.Auth.Queries;

public record GetCurrentUserQuery : IRequest<Result<UserResponse>>;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<UserResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public GetCurrentUserQueryHandler(ICurrentUser current, IUserRepository users, IMapper mapper)
    {
        _current = current;
        _users = users;
        _mapper = mapper;
    }

    public async Task<Result<UserResponse>> Handle(GetCurrentUserQuery query, CancellationToken ct)
    {
        if (_current.UserId is null)
            return Result<UserResponse>.Failure(AccessErrors.Forbidden);

        var user = await _users.GetByIdAsync(_current.UserId.Value, ct);
        if (user is null)
            return Result<UserResponse>.Failure(UserErrors.NotFound);

        return Result<UserResponse>.Success(_mapper.Map<UserResponse>(user));
    }
}
