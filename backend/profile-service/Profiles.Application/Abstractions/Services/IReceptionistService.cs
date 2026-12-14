using Profiles.Application.Common;
using Profiles.Application.DTOs.Receptionists;

namespace Profiles.Application.Abstractions.Services;

public interface IReceptionistService
{
    Task<Result<ReceptionistDto>> CreateAsync(CreateReceptionistDto dto, CancellationToken ct = default);
    Task<Result<ReceptionistDto>> UpdateAsync(Guid id, ReceptionistRequestDto dto, CancellationToken ct = default);
    Task<Result<ReceptionistDto>> GetOwnAsync(CancellationToken ct = default);
    Task<Result> DeactivateAsync(Guid id, CancellationToken ct = default);
}