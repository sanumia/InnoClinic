using Auth.Api.Extensions;
using Auth.Application.UseCases.Admin.Commands;
using Auth.Application.UseCases.Admin.Queries;
using Auth.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = SystemRoles.Admin)]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("staff-whitelist")]
    public async Task<IActionResult> AddStaffToWhitelist(
        [FromBody] AddStaffToWhitelistCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return result.ToActionResult();
    }

    [HttpGet("staff-whitelist")]
    public async Task<IActionResult> GetStaffWhitelist(CancellationToken ct)
    {
        var items = await _mediator.Send(new GetStaffWhitelistQuery(), ct);
        return Ok(items);
    }
}
