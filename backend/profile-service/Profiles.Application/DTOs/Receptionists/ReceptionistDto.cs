using Profiles.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Receptionists;

public record ReceptionistDto(
    Guid Id,
    Guid AccountId,
    string LastName,
    string FirstName,
    string? MiddleName,
    Guid OfficeId,
    string? PhotoUrl,
    ProfileStatus Status);
