using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Doctors;

public record CreateDoctorDto(
    Guid AccountId,
    string LastName,
    string FirstName,
    string? MiddleName,
    string Specialization,
    Guid OfficeId,
    int PracticeStartYear,
    string? About,
    string? PhotoUrl,
    List<DoctorScheduleItemDto> Schedule)
    : DoctorRequestDto(
        LastName,
        FirstName,
        MiddleName,
        Specialization,
        OfficeId,
        PracticeStartYear,
        About,
        PhotoUrl,
        Schedule);
