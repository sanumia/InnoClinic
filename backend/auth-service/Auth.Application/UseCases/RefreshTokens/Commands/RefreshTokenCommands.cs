using Auth.Application.Common;
using Auth.Application.Common.Interfaces;
using Auth.Application.Common.Mappings;
using Auth.Application.DTOs;
using Auth.Application.UseCases.RefreshTokens;
using Auth.Application.Security.Interfaces;
using Auth.Application.UseCases.Users;
using Auth.Domain.Common;
using Auth.Domain.Interfaces;
using Auth.Domain.Repositories;
using MediatR;

namespace Auth.Application.UseCases.RefreshTokens.Commands;

public record CreateRefreshTokenCommand(Guid UserId) : IRequest<Result<RefreshTokenCreatedResponse>>;

public class CreateRefreshTokenCommandHandler : IRequestHandler<CreateRefreshTokenCommand, Result<RefreshTokenCreatedResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IJwtTokenGenerator _jwt;

    public CreateRefreshTokenCommandHandler(
        ICurrentUser current,
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IJwtTokenGenerator jwt)
    {
        _current = current;
        _users = users;
        _refreshTokens = refreshTokens;
        _jwt = jwt;
    }

    public async Task<Result<RefreshTokenCreatedResponse>> Handle(CreateRefreshTokenCommand command, CancellationToken ct)
    {
        if (!_current.HasPermission(AppPermissions.TokensWrite))
            return Result<RefreshTokenCreatedResponse>.Failure(AccessErrors.Forbidden);

        var user = await _users.GetByIdAsync(command.UserId, ct);
        if (user is null)
            return Result<RefreshTokenCreatedResponse>.Failure(UserErrors.NotFound);

        var token = _jwt.GenerateRefreshToken(user.Id);
        await _refreshTokens.AddAsync(token, ct);

        return Result<RefreshTokenCreatedResponse>.Success(new RefreshTokenCreatedResponse(
            token.Id,
            token.UserId,
            token.Token,
            token.CreatedAt,
            token.ExpiresAt));
    }
}

public record RevokeRefreshTokenCommand(Guid Id) : IRequest<Result<RefreshTokenResponse>>;

public class RevokeRefreshTokenCommandHandler : IRequestHandler<RevokeRefreshTokenCommand, Result<RefreshTokenResponse>>
{
    private readonly ICurrentUser _current;
    private readonly IRefreshTokenRepository _refreshTokens;

    public RevokeRefreshTokenCommandHandler(ICurrentUser current, IRefreshTokenRepository refreshTokens)
    {
        _current = current;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result<RefreshTokenResponse>> Handle(RevokeRefreshTokenCommand command, CancellationToken ct)
    {
        var token = await _refreshTokens.GetByIdAsync(command.Id, ct);
        if (token is null)
            return Result<RefreshTokenResponse>.Failure(RefreshTokenErrors.NotFound);

        if (_current.UserId != token.UserId && !_current.HasPermission(AppPermissions.TokensWrite))
            return Result<RefreshTokenResponse>.Failure(AccessErrors.Forbidden);

        if (token.RevokedAt is null)
        {
            token.RevokedAt = DateTime.UtcNow;
            await _refreshTokens.UpdateAsync(token, ct);
        }

        return Result<RefreshTokenResponse>.Success(EntityMapper.ToResponse(token));
    }
}

public record DeleteRefreshTokenCommand(Guid Id) : IRequest<Result>;

public class DeleteRefreshTokenCommandHandler : IRequestHandler<DeleteRefreshTokenCommand, Result>
{
    private readonly ICurrentUser _current;
    private readonly IRefreshTokenRepository _refreshTokens;

    public DeleteRefreshTokenCommandHandler(ICurrentUser current, IRefreshTokenRepository refreshTokens)
    {
        _current = current;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result> Handle(DeleteRefreshTokenCommand command, CancellationToken ct)
    {
        var token = await _refreshTokens.GetByIdAsync(command.Id, ct);
        if (token is null)
            return Result.Failure(RefreshTokenErrors.NotFound);

        if (_current.UserId != token.UserId && !_current.HasPermission(AppPermissions.TokensWrite))
            return Result.Failure(AccessErrors.Forbidden);

        await _refreshTokens.DeleteAsync(token.Id, ct);
        return Result.Success();
    }
}

public record RevokeAllRefreshTokensCommand(Guid UserId) : IRequest<Result>;

public class RevokeAllRefreshTokensCommandHandler : IRequestHandler<RevokeAllRefreshTokensCommand, Result>
{
    private readonly ICurrentUser _current;
    private readonly IRefreshTokenRepository _refreshTokens;

    public RevokeAllRefreshTokensCommandHandler(ICurrentUser current, IRefreshTokenRepository refreshTokens)
    {
        _current = current;
        _refreshTokens = refreshTokens;
    }

    public async Task<Result> Handle(RevokeAllRefreshTokensCommand command, CancellationToken ct)
    {
        if (_current.UserId != command.UserId && !_current.HasPermission(AppPermissions.TokensWrite))
            return Result.Failure(AccessErrors.Forbidden);

        await _refreshTokens.RevokeAllForUserAsync(command.UserId, ct);
        return Result.Success();
    }
}
