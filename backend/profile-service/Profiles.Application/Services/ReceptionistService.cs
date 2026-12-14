using AutoMapper;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Application.Abstractions.Security;
using Profiles.Application.Abstractions.Services;
using Profiles.Application.Common;
using Profiles.Application.Common.Enums;
using Profiles.Application.DTOs.Receptionists;
using Profiles.Domain.Entities;
using Profiles.Domain.Enums;

namespace Profiles.Application.Services;

public class ReceptionistService(
    IReceptionistRepository receptionists,
    IOfficesClient officesClient,
    ICurrentUserService currentUser,
    IMapper mapper) : IReceptionistService
{
    public async Task<Result<ReceptionistDto>> CreateAsync(CreateReceptionistDto dto, CancellationToken ct = default)
    {
        if (await receptionists.ExistsByAccountIdAsync(dto.AccountId, ct))
            return Result<ReceptionistDto>.Failure(new("Receptionist.AccountInUse", "Receptionist profile already exists for this account.", ErrorType.Conflict));

        if (!await officesClient.OfficeExistsAsync(dto.OfficeId, ct))
            return Result<ReceptionistDto>.Failure(new("Office.NotFound", "Specified office does not exist.", ErrorType.Validation));

        var receptionist = mapper.Map<Receptionist>(dto);
        receptionist.Id = Guid.NewGuid();
        receptionist.Status = ProfileStatus.Active;

        await receptionists.AddAsync(receptionist, ct);
        return Result<ReceptionistDto>.Success(mapper.Map<ReceptionistDto>(receptionist));
    }

    public async Task<Result<ReceptionistDto>> UpdateAsync(Guid id, ReceptionistRequestDto dto, CancellationToken ct = default)
    {
        var receptionist = await receptionists.GetByIdAsync(id, ct);
        if (receptionist is null)
            return Result<ReceptionistDto>.Failure(new("Receptionist.NotFound", "Receptionist profile was not found.", ErrorType.NotFound));

        if (!await officesClient.OfficeExistsAsync(dto.OfficeId, ct))
            return Result<ReceptionistDto>.Failure(new("Office.NotFound", "Specified office does not exist.", ErrorType.Validation));

        mapper.Map(dto, receptionist);
        await receptionists.UpdateAsync(receptionist, ct);

        return Result<ReceptionistDto>.Success(mapper.Map<ReceptionistDto>(receptionist));
    }

    public async Task<Result<ReceptionistDto>> GetOwnAsync(CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<ReceptionistDto>.Failure(new("Receptionist.NotFound", "Receptionist profile was not found.", ErrorType.NotFound));

        var receptionist = await receptionists.GetByAccountIdAsync(currentUser.UserId.Value, ct);
        if (receptionist is null)
            return Result<ReceptionistDto>.Failure(new("Receptionist.NotFound", "Receptionist profile was not found.", ErrorType.NotFound));

        return Result<ReceptionistDto>.Success(mapper.Map<ReceptionistDto>(receptionist));
    }

    public async Task<Result> DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var receptionist = await receptionists.GetByIdAsync(id, ct);
        if (receptionist is null)
            return Result.Failure(new("Receptionist.NotFound", "Receptionist profile was not found.", ErrorType.NotFound));

        receptionist.Status = ProfileStatus.Inactive;
        await receptionists.UpdateAsync(receptionist, ct);

        return Result.Success();
    }
}