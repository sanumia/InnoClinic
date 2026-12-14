using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Profiles.Api.Extensions;
using Profiles.Application.Abstractions.Services;
using Profiles.Application.DTOs.Patients;

namespace Profiles.Api.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize]
public class PatientsController(IPatientService patientService) : ControllerBase
{
    [HttpPost("me")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> CreateOwn([FromBody] PatientRequestDto dto, CancellationToken ct) =>
        (await patientService.CreateOwnAsync(dto, ct)).ToActionResult();

    [HttpGet("me")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> GetOwn(CancellationToken ct) =>
        (await patientService.GetOwnAsync(ct)).ToActionResult();

    [HttpPut("me")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> UpdateOwn([FromBody] PatientRequestDto dto, CancellationToken ct) =>
        (await patientService.UpdateOwnAsync(dto, ct)).ToActionResult();

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Patient,Doctor,Receptionist,Admin")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        (await patientService.GetByIdAsync(id, ct)).ToActionResult();

    [HttpPost]
    [Authorize(Roles = "Receptionist,Admin")]
    public async Task<IActionResult> CreateByReceptionist([FromBody] PatientRequestDto dto, CancellationToken ct) =>
        (await patientService.CreateByReceptionistAsync(dto, ct)).ToActionResult();

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Receptionist,Admin")]
    public async Task<IActionResult> UpdateById(Guid id, [FromBody] PatientRequestDto dto, CancellationToken ct) =>
        (await patientService.UpdateByIdAsync(id, dto, ct)).ToActionResult();

    [HttpGet("search")]
    [Authorize(Roles = "Receptionist,Admin")]
    public async Task<IActionResult> Search(
        [FromQuery] string? lastName,
        [FromQuery] string? phone,
        CancellationToken ct) =>
        (await patientService.SearchAsync(lastName, phone, ct)).ToActionResult();

    [HttpPatch("{id:guid}/link-account")]
    [Authorize(Roles = "Receptionist,Admin")]
    public async Task<IActionResult> LinkAccount(
        Guid id,
        [FromBody] LinkPatientAccountDto dto,
        CancellationToken ct) =>
        (await patientService.LinkAccountAsync(id, dto.AccountId, ct)).ToActionResult();

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct) =>
        (await patientService.DeactivateAsync(id, ct)).ToActionResult();
}