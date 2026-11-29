using Auth.Api.Extensions;
using Auth.Application.UseCases.Permissions.Commands;
using Auth.Application.UseCases.Permissions.Queries;
using Auth.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/permissions")]
public class PermissionController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [HasPermission(AppPermissions.PermissionsRead)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllPermissionsQuery(), ct);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    [HasPermission(AppPermissions.PermissionsRead)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetPermissionByIdQuery(id), ct);
        return result.ToActionResult();
    }

    [HttpPost]
    [HasPermission(AppPermissions.PermissionsWrite)]
    public async Task<IActionResult> Create([FromBody] CreatePermissionCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    [HasPermission(AppPermissions.PermissionsWrite)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePermissionRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdatePermissionCommand(id, request.Name), ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(AppPermissions.PermissionsWrite)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeletePermissionCommand(id), ct);
        return result.ToActionResult();
    }
}

public record UpdatePermissionRequest(string Name);
