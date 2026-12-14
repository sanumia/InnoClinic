using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Profiles.Api.Extensions;
using Profiles.Application.Abstractions.Services;
using Profiles.Application.DTOs.Doctors;

namespace Profiles.Api.Controllers;

[ApiController]
[Route("api/doctors")]
[Authorize]
public class DoctorsController(IDoctorService doctorService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCatalog(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default) =>
        (await doctorService.GetCatalogAsync(includeInactive, ct)).ToActionResult();

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        (await doctorService.GetPublicByIdAsync(id, ct)).ToActionResult();

    [HttpGet("me")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> GetOwn(CancellationToken ct) =>
        (await doctorService.GetOwnAsync(ct)).ToActionResult();

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto, CancellationToken ct) =>
        (await doctorService.CreateAsync(dto, ct)).ToActionResult();

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] DoctorRequestDto dto, CancellationToken ct) =>
        (await doctorService.UpdateAsync(id, dto, ct)).ToActionResult();

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct) =>
        (await doctorService.DeactivateAsync(id, ct)).ToActionResult();
}