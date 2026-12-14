using Profiles.Domain.Common;
using Profiles.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Domain.Entities;

public class Patient : Entity
{
    public Guid? AccountId { get; set; }

    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }

    public DateOnly BirthDate { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? PhotoUrl { get; set; }

    public ProfileStatus Status { get; set; } = ProfileStatus.Active;
}
