using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Receptionists;

public record CreateReceptionistDto(
    Guid AccountId,
    string LastName,
    string FirstName,
    string? MiddleName,
    Guid OfficeId,
    string? PhotoUrl)
    : ReceptionistRequestDto(LastName, FirstName, MiddleName, OfficeId, PhotoUrl);
