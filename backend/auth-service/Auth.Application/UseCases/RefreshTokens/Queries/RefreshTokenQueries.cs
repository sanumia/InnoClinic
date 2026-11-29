using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.Common.Mappings;
using Auth.Application.DTOs;
using Auth.Application.UseCases.RefreshTokens;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using MediatR;

namespace Auth.Application.UseCases.RefreshTokens.Queries;

public record GetRefreshTokenByIdQuery(Guid Id) : IRequest<Result<RefreshTokenResponse>>;

public class GetRefreshTokenByIdQueryHandler : IRequestHandler<GetRefreshTokenByIdQuery, Result<RefreshTokenResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IRefreshTokenRepository _refreshTokens;

    public GetRefreshTokenByIdQueryHandler(ICurrentUser current, IRefreshTokenRepository refreshTokens)
    {
        _current = current;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result<RefreshTokenResponse>> Handle(GetRefreshTokenByIdQuery query, CancellationToken ct)
    {
        var token = await _refreshTokens.GetByIdAsync(query.Id, ct);
        if (token is null)
            return Result<RefreshTokenResponse>.Failure(RefreshTokenErrors.NotFound);

        if (_current.UserId != token.UserId && !_current.HasPermission(AppPermissions.TokensRead))
            return Result<RefreshTokenResponse>.Failure(AccessErrors.Forbidden);

        return Result<RefreshTokenResponse>.Success(EntityMapper.ToResponse(token));
    }
}

public record GetRefreshTokensQuery(Guid? UserId) : IRequest<Result<IReadOnlyList<RefreshTokenResponse>>>;

public class GetRefreshTokensQueryHandler : IRequestHandler<GetRefreshTokensQuery, Result<IReadOnlyList<RefreshTokenResponse>>>
{
    private readonly ICurrentUser _current;
    private readonly IRefreshTokenRepository _refreshTokens;

    public GetRefreshTokensQueryHandler(ICurrentUser current, IRefreshTokenRepository refreshTokens)
    {
        _current = current;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result<IReadOnlyList<RefreshTokenResponse>>> Handle(GetRefreshTokensQuery query, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.TokensRead))
            return Result<IReadOnlyList<RefreshTokenResponse>>.Failure(AccessErrors.Forbidden);

        var tokens = query.UserId is null
            ? await _refreshTokens.GetAllAsync(ct)
            : await _refreshTokens.GetByUserIdAsync(query.UserId.Value, ct);

        return Result<IReadOnlyList<RefreshTokenResponse>>.Success(tokens.Select(EntityMapper.ToResponse).ToList());
    }
}

public record GetMyRefreshTokensQuery : IRequest<Result<IReadOnlyList<RefreshTokenResponse>>>;

public class GetMyRefreshTokensQueryHandler : IRequestHandler<GetMyRefreshTokensQuery, Result<IReadOnlyList<RefreshTokenResponse>>>
{
    private readonly ICurrentUser _current;
    private readonly IRefreshTokenRepository _refreshTokens;

    public GetMyRefreshTokensQueryHandler(ICurrentUser current, IRefreshTokenRepository refreshTokens)
    {
        _current = current;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result<IReadOnlyList<RefreshTokenResponse>>> Handle(GetMyRefreshTokensQuery query, CancellationToken ct)
    {
        if (_current.UserId is null)
            return Result<IReadOnlyList<RefreshTokenResponse>>.Failure(AccessErrors.Forbidden);

        var tokens = await _refreshTokens.GetByUserIdAsync(_current.UserId.Value, ct);
        return Result<IReadOnlyList<RefreshTokenResponse>>.Success(tokens.Select(EntityMapper.ToResponse).ToList());
    }
}
