using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Room", table =>
            table.HasCheckConstraint(
                "CK_Room_OperationalStatus",
                "[OperationalStatus] IN ('Ready', 'Occupied', 'Needs Cleaning', 'Under Maintenance')"));

        builder.HasKey(r => r.RoomId);

        builder.Property(r => r.RoomNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(r => r.RoomNumber)
            .IsUnique();

        builder.Property(r => r.OperationalStatus)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(r => r.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(r => r.RoomType)
            .WithMany(rt => rt.Rooms)
            .HasForeignKey(r => r.RoomTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
