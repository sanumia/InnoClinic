using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Application.DTOs.Doctors;

public record DoctorScheduleItemDto(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);
