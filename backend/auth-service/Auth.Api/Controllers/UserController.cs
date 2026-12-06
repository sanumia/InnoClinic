using Auth.Api.Extensions;
using Auth.Application.UseCases.Users.Commands;
using Auth.Application.UseCases.Users.Queries;
using Auth.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission(AppPermissions.UsersRead)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(), ct);
        return result.ToActionResult();
    }

    [HttpGet("by-email")]
    public async Task<IActionResult> GetByEmail([FromQuery] string email, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserByEmailQuery(email), ct);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    [HasPermission(AppPermissions.UsersWrite)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateUserCommand(id, request.Name, request.Email), ct);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}/role")]
    [HasPermission(AppPermissions.UsersWrite)]
    public async Task<IActionResult> ChangeRole(Guid id, [FromBody] ChangeRoleRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new ChangeUserRoleCommand(id, request.RoleId), ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(AppPermissions.UsersWrite)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id), ct);
        return result.ToActionResult();
    }
}

public record UpdateUserRequest(string Name, string Email);
public record ChangeRoleRequest(Guid RoleId);
