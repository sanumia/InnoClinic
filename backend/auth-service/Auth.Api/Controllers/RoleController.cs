using Auth.Api.Extensions;
using Auth.Application.UseCases.Roles.Commands;
using Auth.Application.UseCases.Roles.Queries;
using Auth.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/roles")]
public class RoleController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoleController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission(AppPermissions.RolesRead)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllRolesQuery(), ct);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    [HasPermission(AppPermissions.RolesRead)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetRoleByIdQuery(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    [HasPermission(AppPermissions.RolesWrite)]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    [HasPermission(AppPermissions.RolesWrite)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateRoleCommand(id, request.Name, request.PermissionIds), ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(AppPermissions.RolesWrite)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteRoleCommand(id), ct);
        return result.ToActionResult();
    }
}

public record UpdateRoleRequest(string Name, IReadOnlyList<Guid> PermissionIds);
