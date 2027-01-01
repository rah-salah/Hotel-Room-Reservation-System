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
            table.HasCheckConstraint(
                "CK_RoomType_Capacity",
                "[Capacity] >= 1");

            table.HasCheckConstraint(
                "CK_RoomType_PricePerNight",
                "[PricePerNight] > 0");
        });

        builder.HasKey(r => r.RoomTypeId);

        builder.Property(r => r.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(r => r.Name)
            .IsUnique();

        builder.Property(r => r.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(r => r.PricePerNight)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(r => r.IsActive)
            .HasDefaultValue(true);
    }
}
