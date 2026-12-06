using Profiles.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Domain.Entities;

public class DoctorScheduleItem : Entity
{
    public Guid DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
