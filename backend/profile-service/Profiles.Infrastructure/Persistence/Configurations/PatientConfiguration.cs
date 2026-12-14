using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Profiles.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Profiles.Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.MiddleName).HasMaxLength(100);
        builder.Property(x => x.Phone).IsRequired().HasMaxLength(32);
        builder.Property(x => x.ContactEmail).HasMaxLength(256);
        builder.Property(x => x.PhotoUrl).HasMaxLength(512);

        builder.HasIndex(x => x.AccountId)
            .IsUnique()
            .HasFilter("[AccountId] IS NOT NULL");

        builder.HasIndex(x => x.LastName);
        builder.HasIndex(x => x.Phone);
    }
}
