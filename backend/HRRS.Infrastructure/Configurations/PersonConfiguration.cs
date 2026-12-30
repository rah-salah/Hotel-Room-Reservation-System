using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("Person");

        builder.HasKey(p => p.PersonId);

        builder.Property(p => p.FullName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Email)
            .HasMaxLength(255);

        builder.HasIndex(p => p.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL");

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_Person_FullName",
                "LEN(LTRIM(RTRIM([FullName]))) > 0"));
    }
}