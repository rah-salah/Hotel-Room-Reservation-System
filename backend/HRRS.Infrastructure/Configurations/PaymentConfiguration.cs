using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payment", table =>
        {
            table.HasCheckConstraint(
                "CK_Payment_Amount",
                "[Amount] > 0");

            table.HasCheckConstraint(
                "CK_Payment_PaymentMethod",
                "[PaymentMethod] IN ('Cash', 'Bank Transfer', 'Mobile Money')");

            table.HasCheckConstraint(
                "CK_Payment_TransactionReference",
                "[PaymentMethod] = 'Cash' OR [TransactionReference] IS NOT NULL");
        });

        builder.HasKey(p => p.PaymentId);

        builder.Property(p => p.Amount)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(p => p.PaymentMethod)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(p => p.TransactionReference)
            .HasMaxLength(100);

        builder.Property(p => p.PaidAt)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSDATETIME()");

        builder.HasOne(p => p.Reservation)
            .WithMany()
            .HasForeignKey(p => p.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.RecordedByUserAccount)
            .WithMany()
            .HasForeignKey(p => p.RecordedByUserAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}