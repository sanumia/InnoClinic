using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Receptionists;

public record ReceptionistRequestDto(
    string LastName,
    string FirstName,
    string? MiddleName,
    Guid OfficeId,
    string? PhotoUrl);
