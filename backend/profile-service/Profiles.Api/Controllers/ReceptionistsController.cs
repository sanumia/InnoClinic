using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Profiles.Api.Extensions;
using Profiles.Application.Abstractions.Services;
using Profiles.Application.DTOs.Receptionists;

namespace Profiles.Api.Controllers;

[ApiController]
[Route("api/receptionists")]
[Authorize]
public class ReceptionistsController(IReceptionistService receptionistService) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Roles = "Receptionist")]
    public async Task<IActionResult> GetOwn(CancellationToken ct) =>
        (await receptionistService.GetOwnAsync(ct)).ToActionResult();

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateReceptionistDto dto, CancellationToken ct) =>
        (await receptionistService.CreateAsync(dto, ct)).ToActionResult();

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ReceptionistRequestDto dto, CancellationToken ct) =>
        (await receptionistService.UpdateAsync(id, dto, ct)).ToActionResult();

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct) =>
        (await receptionistService.DeactivateAsync(id, ct)).ToActionResult();
}