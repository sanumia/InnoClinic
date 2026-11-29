using Auth.Api.Extensions;
using Auth.Application.Common.Interfaces;
using Auth.Application.UseCases.RefreshTokens.Commands;
using Auth.Application.UseCases.RefreshTokens.Queries;
using Auth.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/refresh-tokens")]
public class RefreshTokenController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUser _current;

    public RefreshTokenController(IMediator mediator, ICurrentUser current)
    {
        _mediator = mediator;
        _current = current;
    }

    [HttpGet]
    [HasPermission(AppPermissions.TokensRead)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? userId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetRefreshTokensQuery(userId), ct);
        return result.ToActionResult();
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetMyRefreshTokensQuery(), ct);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetRefreshTokenByIdQuery(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    [HasPermission(AppPermissions.TokensWrite)]
    public async Task<IActionResult> Create([FromBody] CreateRefreshTokenCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new RevokeRefreshTokenCommand(id), ct);
        return result.ToActionResult();
    }

    [HttpPost("{id:guid}/revoke")]
    public async Task<IActionResult> RevokePost(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new RevokeRefreshTokenCommand(id), ct);
        return result.ToActionResult();
    }

    [HttpPost("revoke-all")]
    public async Task<IActionResult> RevokeAll(CancellationToken ct)
    {
        if (_current.UserId is null)
            return Unauthorized();

        var result = await _mediator.Send(new RevokeAllRefreshTokensCommand(_current.UserId.Value), ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteRefreshTokenCommand(id), ct);
        return result.ToActionResult();
    }
}
