using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.ToTable("Facility");

        builder.HasKey(facility => facility.FacilityId);

        builder.Property(facility => facility.FacilityName)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(facility => facility.FacilityName)
            .IsUnique();

        builder.HasData(
            new Facility { FacilityId = 1, FacilityName = "Wi-Fi" },
            new Facility { FacilityId = 2, FacilityName = "Air Conditioning" },
            new Facility { FacilityId = 3, FacilityName = "Television" },
            new Facility { FacilityId = 4, FacilityName = "Mini Fridge" });
    }
}
