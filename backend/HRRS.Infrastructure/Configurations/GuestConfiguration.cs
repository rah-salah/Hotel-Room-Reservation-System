using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class GuestConfiguration : IEntityTypeConfiguration<Guest>
{
    public void Configure(EntityTypeBuilder<Guest> builder)
    {
        builder.ToTable("Guest");

        builder.HasKey(g => g.GuestId);

        builder.Property(g => g.IDNumber)
            .HasMaxLength(50);

        builder.Property(g => g.CreatedAt)
            .HasDefaultValueSql("SYSDATETIME()");

        builder.HasOne(g => g.Person)
            .WithOne(p => p.Guest)
            .HasForeignKey<Guest>(g => g.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}