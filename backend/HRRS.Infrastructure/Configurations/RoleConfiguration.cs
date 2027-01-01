using HRRS.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRRS.Infrastructure.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Role");

        builder.HasKey(role => role.RoleId);

        builder.Property(role => role.RoleName)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(role => role.RoleName)
            .IsUnique();

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_Role_RoleName",
                "[RoleName] IN ('Guest', 'Receptionist', 'Administrator')"));

        builder.HasData(
            new Role { RoleId = 1, RoleName = "Guest" },
            new Role { RoleId = 2, RoleName = "Receptionist" },
            new Role { RoleId = 3, RoleName = "Administrator" });
    }
}
