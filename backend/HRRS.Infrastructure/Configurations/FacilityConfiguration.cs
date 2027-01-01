using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.ToTable("Facility");

        builder.HasKey(f => f.FacilityId);

        builder.Property(f => f.FacilityName)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(f => f.FacilityName)
            .IsUnique();
    }
}
