using Profiles.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Patients;

public record PatientDto(
    Guid Id,
    Guid? AccountId,
    string LastName,
    string FirstName,
    string? MiddleName,
    DateOnly BirthDate,
    string Phone,
    string? ContactEmail,
    string? PhotoUrl,
    ProfileStatus Status);
