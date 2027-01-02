using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
{
    public void Configure(EntityTypeBuilder<RoomType> builder)
    {
        builder.ToTable("RoomType", table =>
        {
            table.HasCheckConstraint("CK_RoomType_Capacity", "[Capacity] >= 1");
            table.HasCheckConstraint("CK_RoomType_PricePerNight", "[PricePerNight] > 0");
        });

        builder.HasKey(roomType => roomType.RoomTypeId);

        builder.Property(roomType => roomType.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(roomType => roomType.Name)
            .IsUnique();

        builder.Property(roomType => roomType.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(roomType => roomType.PricePerNight)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(roomType => roomType.IsActive)
            .HasDefaultValue(true);

        builder.HasData(
            new RoomType
            {
                RoomTypeId = 1,
                Name = "Standard",
                Description = "Standard room for up to two guests.",
                Capacity = 2,
                PricePerNight = 100m,
                IsActive = true
            },
            new RoomType
            {
                RoomTypeId = 2,
                Name = "Deluxe",
                Description = "Deluxe room for up to three guests.",
                Capacity = 3,
                PricePerNight = 150m,
                IsActive = true
            },
            new RoomType
            {
                RoomTypeId = 3,
                Name = "Family Suite",
                Description = "Suite for up to four guests.",
                Capacity = 4,
                PricePerNight = 250m,
                IsActive = true
            });
    }
}
