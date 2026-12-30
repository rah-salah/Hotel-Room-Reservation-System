using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservation", table =>
        {
            table.HasCheckConstraint(
                "CK_Reservation_DateRange",
                "DATEDIFF(DAY, [CheckInDate], [CheckOutDate]) BETWEEN 1 AND 30");

            table.HasCheckConstraint(
                "CK_Reservation_NumberOfGuests",
                "[NumberOfGuests] >= 1");

            table.HasCheckConstraint(
                "CK_Reservation_Status",
                "[Status] IN ('Pending', 'Confirmed', 'Checked-In', 'Checked-Out', 'Cancelled')");
        });

        builder.HasKey(r => r.ReservationId);

        builder.Property(r => r.ReservationReference)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(r => r.ReservationReference)
            .IsUnique();

        builder.Property(r => r.CheckInDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(r => r.CheckOutDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(r => r.Status)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSDATETIME()");

        builder.Property(r => r.HoldExpiresAt)
            .HasColumnType("datetime2(0)");

        builder.Property(r => r.CancellationReason)
            .HasMaxLength(500);

        builder.Property(r => r.ActualCheckInAt)
            .HasColumnType("datetime2(0)");

        builder.Property(r => r.ActualCheckOutAt)
            .HasColumnType("datetime2(0)");

        builder.HasOne(r => r.Guest)
            .WithMany()
            .HasForeignKey(r => r.GuestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.CreatedByUserAccount)
            .WithMany()
            .HasForeignKey(r => r.CreatedByUserAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}