using Auth.Application.DTOs;
using Auth.Domain.Common;
using Auth.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Auth.Application.Users.Queries;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<IReadOnlyList<UserResponse>>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    public GetAllUsersQueryHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }
    public async Task<Result<IReadOnlyList<UserResponse>>> Handle(GetAllUsersQuery query, CancellationToken ct)
    {
        var users = await _userRepository.GetAllAsync(ct);

        var response = _mapper.Map<IReadOnlyList<UserResponse>>(users);

        return Result<IReadOnlyList<UserResponse>>.Success(response);
    }
}
