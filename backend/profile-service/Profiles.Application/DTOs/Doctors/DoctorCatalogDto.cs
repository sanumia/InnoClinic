using Profiles.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Doctors;

public record DoctorCatalogDto(
    Guid Id,
    string LastName,
    string FirstName,
    string? MiddleName,
    string Specialization,
    Guid OfficeId,
    int PracticeStartYear,
    string? About,
    string? PhotoUrl,
    ProfileStatus Status,
    IReadOnlyList<DoctorScheduleItemDto> Schedule);
