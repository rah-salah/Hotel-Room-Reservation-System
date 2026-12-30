using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Role");

        builder.HasKey(r => r.RoleId);

        builder.Property(r => r.RoleName)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(r => r.RoleName)
            .IsUnique();

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_Role_RoleName",
                "[RoleName] IN ('Guest', 'Receptionist', 'Administrator')"));
    }
}