using AutoMapper;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Application.Abstractions.Security;
using Profiles.Application.Abstractions.Services;
using Profiles.Application.Common;
using Profiles.Application.Common.Enums;
using Profiles.Application.DTOs.Doctors;
using Profiles.Domain.Entities;
using Profiles.Domain.Enums;

namespace Profiles.Application.Services;

public class DoctorService(
    IDoctorRepository doctors,
    IOfficesClient officesClient,
    IServicesClient servicesClient,
    ICurrentUserService currentUser,
    IMapper mapper) : IDoctorService
{
    public async Task<Result<DoctorDetailsDto>> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        if (await doctors.ExistsByAccountIdAsync(dto.AccountId, ct))
            return Result<DoctorDetailsDto>.Failure(new("Doctor.AccountInUse", "Doctor profile already exists for this account.", ErrorType.Conflict));

        var validation = await ValidateCommonAsync(dto, ct);
        if (!validation.IsSuccess)
            return Result<DoctorDetailsDto>.Failure(validation.Error!);

        var doctor = mapper.Map<Doctor>(dto);
        doctor.Id = Guid.NewGuid();
        doctor.Status = ProfileStatus.Active;
        ReplaceSchedule(doctor, dto.Schedule);

        await doctors.AddAsync(doctor, ct);
        return Result<DoctorDetailsDto>.Success(mapper.Map<DoctorDetailsDto>(doctor));
    }

    public async Task<Result<DoctorDetailsDto>> UpdateAsync(Guid id, DoctorRequestDto dto, CancellationToken ct = default)
    {
        var doctor = await doctors.GetByIdAsync(id, ct);
        if (doctor is null)
            return Result<DoctorDetailsDto>.Failure(new("Doctor.NotFound", "Doctor profile was not found.", ErrorType.NotFound));

        var validation = await ValidateCommonAsync(dto, ct);
        if (!validation.IsSuccess)
            return Result<DoctorDetailsDto>.Failure(validation.Error!);

        mapper.Map(dto, doctor);
        ReplaceSchedule(doctor, dto.Schedule);

        await doctors.UpdateAsync(doctor, ct);
        return Result<DoctorDetailsDto>.Success(mapper.Map<DoctorDetailsDto>(doctor));
    }

    public async Task<Result<DoctorDetailsDto>> GetOwnAsync(CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<DoctorDetailsDto>.Failure(new("Doctor.NotFound", "Doctor profile was not found.", ErrorType.NotFound));

        var doctor = await doctors.GetByAccountIdAsync(currentUser.UserId.Value, ct);
        if (doctor is null)
            return Result<DoctorDetailsDto>.Failure(new("Doctor.NotFound", "Doctor profile was not found.", ErrorType.NotFound));

        return Result<DoctorDetailsDto>.Success(mapper.Map<DoctorDetailsDto>(doctor));
    }

    public async Task<Result<DoctorCatalogDto>> GetPublicByIdAsync(Guid id, CancellationToken ct = default)
    {
        var doctor = await doctors.GetByIdAsync(id, ct);
        if (doctor is null || (doctor.Status == ProfileStatus.Inactive && !currentUser.IsInRole("Admin")))
            return Result<DoctorCatalogDto>.Failure(new("Doctor.NotFound", "Doctor profile was not found.", ErrorType.NotFound));

        return Result<DoctorCatalogDto>.Success(mapper.Map<DoctorCatalogDto>(doctor));
    }

    public async Task<Result<IReadOnlyList<DoctorCatalogDto>>> GetCatalogAsync(bool includeInactive, CancellationToken ct = default)
    {
        var allowInactive = includeInactive && currentUser.IsInRole("Admin");
        var list = await doctors.GetCatalogAsync(allowInactive, ct);

        return Result<IReadOnlyList<DoctorCatalogDto>>.Success(mapper.Map<IReadOnlyList<DoctorCatalogDto>>(list));
    }

    public async Task<Result> DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var doctor = await doctors.GetByIdAsync(id, ct);
        if (doctor is null)
            return Result.Failure(new("Doctor.NotFound", "Doctor profile was not found.", ErrorType.NotFound));

        doctor.Status = ProfileStatus.Inactive;
        await doctors.UpdateAsync(doctor, ct);

        return Result.Success();
    }

    private void ReplaceSchedule(Doctor doctor, IReadOnlyList<DoctorScheduleItemDto> scheduleDto)
    {
        doctor.Schedule.Clear();
        foreach (var itemDto in scheduleDto)
        {
            var item = mapper.Map<DoctorScheduleItem>(itemDto);
            item.DoctorId = doctor.Id;
            doctor.Schedule.Add(item);
        }
    }

    private async Task<Result> ValidateCommonAsync(DoctorRequestDto dto, CancellationToken ct)
    {
        if (!await officesClient.OfficeExistsAsync(dto.OfficeId, ct))
            return Result.Failure(new("Office.NotFound", "Specified office does not exist.", ErrorType.Validation));

        if (!await servicesClient.SpecializationExistsAsync(dto.Specialization, ct))
            return Result.Failure(new("Service.InvalidSpecialization", "Specified specialization is invalid.", ErrorType.Validation));

        return ValidateSchedule(dto.Schedule);
    }

    private static Result ValidateSchedule(IReadOnlyList<DoctorScheduleItemDto> schedule)
    {
        foreach (var group in schedule.GroupBy(s => s.DayOfWeek))
        {
            var ordered = group.OrderBy(s => s.StartTime).ToList();
            for (int i = 0; i < ordered.Count; i++)
            {
                if (ordered[i].StartTime >= ordered[i].EndTime)
                    return Result.Failure(new("Doctor.InvalidSchedule", $"StartTime must be earlier than EndTime on {group.Key}."));

                if (i > 0 && ordered[i].StartTime < ordered[i - 1].EndTime)
                    return Result.Failure(new("Doctor.OverlappingSchedule", $"Schedule intervals overlap on {group.Key}."));
            }
        }
        return Result.Success();
    }
}