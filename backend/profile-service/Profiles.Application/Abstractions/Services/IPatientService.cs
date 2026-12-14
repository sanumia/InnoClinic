using Profiles.Application.Common;
using Profiles.Application.DTOs.Patients;

namespace Profiles.Application.Abstractions.Services;

public interface IPatientService
{
    Task<Result<PatientDto>> CreateOwnAsync(PatientRequestDto dto, CancellationToken ct = default);
    Task<Result<PatientDto>> CreateByReceptionistAsync(PatientRequestDto dto, CancellationToken ct = default);
    Task<Result<PatientDto>> GetOwnAsync(CancellationToken ct = default);
    Task<Result<PatientDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PatientDto>>> SearchAsync(string? lastName, string? phone, CancellationToken ct = default);
    Task<Result<PatientDto>> UpdateOwnAsync(PatientRequestDto dto, CancellationToken ct = default);
    Task<Result<PatientDto>> UpdateByIdAsync(Guid id, PatientRequestDto dto, CancellationToken ct = default);
    Task<Result<PatientDto>> LinkAccountAsync(Guid id, Guid accountId, CancellationToken ct = default);
    Task<Result> DeactivateAsync(Guid id, CancellationToken ct = default);
}