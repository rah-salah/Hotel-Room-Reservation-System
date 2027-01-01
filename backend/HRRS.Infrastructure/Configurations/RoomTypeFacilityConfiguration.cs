using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class RoomTypeFacilityConfiguration
    : IEntityTypeConfiguration<RoomTypeFacility>
{
    public void Configure(EntityTypeBuilder<RoomTypeFacility> builder)
    {
        builder.ToTable("RoomTypeFacility");

        builder.HasKey(rtf => new { rtf.RoomTypeId, rtf.FacilityId });

        builder.HasOne(rtf => rtf.RoomType)
            .WithMany(rt => rt.RoomTypeFacilities)
            .HasForeignKey(rtf => rtf.RoomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(rtf => rtf.Facility)
            .WithMany(f => f.RoomTypeFacilities)
            .HasForeignKey(rtf => rtf.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
