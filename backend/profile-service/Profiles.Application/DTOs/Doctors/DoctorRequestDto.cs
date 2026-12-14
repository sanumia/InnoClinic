using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Doctors;

public record DoctorRequestDto(
    string LastName,
    string FirstName,
    string? MiddleName,
    string Specialization,
    Guid OfficeId,
    int PracticeStartYear,
    string? About,
    string? PhotoUrl,
    List<DoctorScheduleItemDto> Schedule);
