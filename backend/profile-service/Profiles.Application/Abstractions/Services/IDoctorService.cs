using Profiles.Application.Common;
using Profiles.Application.DTOs.Doctors;

namespace Profiles.Application.Abstractions.Services;

public interface IDoctorService
{
    Task<Result<DoctorDetailsDto>> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default);
    Task<Result<DoctorDetailsDto>> UpdateAsync(Guid id, DoctorRequestDto dto, CancellationToken ct = default);
    Task<Result<DoctorDetailsDto>> GetOwnAsync(CancellationToken ct = default);
    Task<Result<DoctorCatalogDto>> GetPublicByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DoctorCatalogDto>>> GetCatalogAsync(bool includeInactive, CancellationToken ct = default);
    Task<Result> DeactivateAsync(Guid id, CancellationToken ct = default);
}