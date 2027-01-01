using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class ReservationRoomConfiguration
    : IEntityTypeConfiguration<ReservationRoom>
{
    public void Configure(EntityTypeBuilder<ReservationRoom> builder)
    {
        builder.ToTable("ReservationRoom", table =>
            table.HasCheckConstraint(
                "CK_ReservationRoom_BookedPricePerNight",
                "[BookedPricePerNight] > 0"));

        builder.HasKey(rr => new { rr.ReservationId, rr.RoomId });

        builder.Property(rr => rr.BookedPricePerNight)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.HasOne(rr => rr.Reservation)
            .WithMany(r => r.ReservationRooms)
            .HasForeignKey(rr => rr.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(rr => rr.Room)
            .WithMany()
            .HasForeignKey(rr => rr.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}