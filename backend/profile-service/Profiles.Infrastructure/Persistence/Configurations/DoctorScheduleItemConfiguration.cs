using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Profiles.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Infrastructure.Persistence.Configurations;

public class DoctorScheduleItemConfiguration : IEntityTypeConfiguration<DoctorScheduleItem>
{
    public void Configure(EntityTypeBuilder<DoctorScheduleItem> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.DoctorId, x.DayOfWeek });
    }
}
