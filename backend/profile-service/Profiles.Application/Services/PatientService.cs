using AutoMapper;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Application.Abstractions.Security;
using Profiles.Application.Abstractions.Services;
using Profiles.Application.Common;
using Profiles.Application.Common.Enums;
using Profiles.Application.DTOs.Patients;
using Profiles.Domain.Entities;
using Profiles.Domain.Enums;

namespace Profiles.Application.Services;

public class PatientService(
    IPatientRepository patients,
    ICurrentUserService currentUser,
    IMapper mapper) : IPatientService
{
    public async Task<Result<PatientDto>> CreateOwnAsync(PatientRequestDto dto, CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<PatientDto>.Failure(new("Auth.Unauthorized", "User is not authenticated.", ErrorType.Forbidden));

        var accountId = currentUser.UserId.Value;

        if (await patients.ExistsByAccountIdAsync(accountId, ct))
            return Result<PatientDto>.Failure(new("Patient.AlreadyExists", "Patient profile already exists for this account.", ErrorType.Conflict));

        var patient = mapper.Map<Patient>(dto);
        patient.Id = Guid.NewGuid();
        patient.AccountId = accountId;
        patient.Status = ProfileStatus.Active;

        await patients.AddAsync(patient, ct);
        return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
    }

    public async Task<Result<PatientDto>> CreateByReceptionistAsync(PatientRequestDto dto, CancellationToken ct = default)
    {
        var patient = mapper.Map<Patient>(dto);
        patient.Id = Guid.NewGuid();
        patient.AccountId = null;
        patient.Status = ProfileStatus.Active;

        await patients.AddAsync(patient, ct);
        return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
    }

    public async Task<Result<PatientDto>> GetOwnAsync(CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        var patient = await patients.GetByAccountIdAsync(currentUser.UserId.Value, ct);
        if (patient is null)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
    }

    public async Task<Result<PatientDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var patient = await patients.GetByIdAsync(id, ct);
        if (patient is null)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        if (currentUser.IsInRole("Patient") && patient.AccountId != currentUser.UserId)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
    }

    public async Task<Result<IReadOnlyList<PatientDto>>> SearchAsync(string? lastName, string? phone, CancellationToken ct = default)
    {
        var list = await patients.SearchAsync(lastName, phone, ct);
        return Result<IReadOnlyList<PatientDto>>.Success(mapper.Map<IReadOnlyList<PatientDto>>(list));
    }

    public async Task<Result<PatientDto>> UpdateOwnAsync(PatientRequestDto dto, CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        var patient = await patients.GetByAccountIdAsync(currentUser.UserId.Value, ct);
        if (patient is null || patient.Status == ProfileStatus.Inactive)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        mapper.Map(dto, patient);
        await patients.UpdateAsync(patient, ct);

        return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
    }

    public async Task<Result<PatientDto>> UpdateByIdAsync(Guid id, PatientRequestDto dto, CancellationToken ct = default)
    {
        var patient = await patients.GetByIdAsync(id, ct);
        if (patient is null)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        mapper.Map(dto, patient);
        await patients.UpdateAsync(patient, ct);

        return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
    }

    public async Task<Result<PatientDto>> LinkAccountAsync(Guid id, Guid accountId, CancellationToken ct = default)
    {
        var patient = await patients.GetByIdAsync(id, ct);
        if (patient is null)
            return Result<PatientDto>.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        if (patient.AccountId is not null)
            return Result<PatientDto>.Failure(new("Patient.AlreadyLinked", "This patient card is already linked to an account.", ErrorType.Conflict));

        if (await patients.ExistsByAccountIdAsync(accountId, ct))
            return Result<PatientDto>.Failure(new("Patient.AccountInUse", "Another patient card is already linked to this account.", ErrorType.Conflict));

        patient.AccountId = accountId;
        await patients.UpdateAsync(patient, ct);

        return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
    }

    public async Task<Result> DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var patient = await patients.GetByIdAsync(id, ct);
        if (patient is null)
            return Result.Failure(new("Patient.NotFound", "Patient profile was not found.", ErrorType.NotFound));

        patient.Status = ProfileStatus.Inactive;
        await patients.UpdateAsync(patient, ct);

        return Result.Success();
    }
}