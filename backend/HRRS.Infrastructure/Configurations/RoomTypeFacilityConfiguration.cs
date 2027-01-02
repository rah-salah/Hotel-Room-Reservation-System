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

        builder.HasKey(link => new { link.RoomTypeId, link.FacilityId });

        builder.HasOne(link => link.RoomType)
            .WithMany(roomType => roomType.RoomTypeFacilities)
            .HasForeignKey(link => link.RoomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(link => link.Facility)
            .WithMany(facility => facility.RoomTypeFacilities)
            .HasForeignKey(link => link.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new { RoomTypeId = 1, FacilityId = 1 },
            new { RoomTypeId = 1, FacilityId = 2 },
            new { RoomTypeId = 1, FacilityId = 3 },
            new { RoomTypeId = 2, FacilityId = 1 },
            new { RoomTypeId = 2, FacilityId = 2 },
            new { RoomTypeId = 2, FacilityId = 3 },
            new { RoomTypeId = 2, FacilityId = 4 },
            new { RoomTypeId = 3, FacilityId = 1 },
            new { RoomTypeId = 3, FacilityId = 2 },
            new { RoomTypeId = 3, FacilityId = 3 },
            new { RoomTypeId = 3, FacilityId = 4 });
    }
}
