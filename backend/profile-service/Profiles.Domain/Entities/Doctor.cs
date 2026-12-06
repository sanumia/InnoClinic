using Profiles.Domain.Common;
using Profiles.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Domain.Entities;

public class Doctor : Entity
{
    public Guid AccountId { get; set; }

    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }

    public string Specialization { get; set; } = string.Empty;
    public Guid OfficeId { get; set; }
    public int PracticeStartYear { get; set; }
    public string? About { get; set; }
    public string? PhotoUrl { get; set; }

    public ProfileStatus Status { get; set; } = ProfileStatus.Active;

    public List<DoctorScheduleItem> Schedule { get; set; } = new();
}
