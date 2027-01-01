using System.Text.Json;
using HRRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HRRS.Tests.Integration;

public class DatabaseMigrationIntegrationTests
{
    [Fact]
    public async Task InitialMigrationIsAppliedAndRolesAreSeeded()
    {
        var connectionString = GetConnectionString();
        var options = new DbContextOptionsBuilder<HRRSDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var db = new HRRSDbContext(options);

        var migrations = await db.Database.GetAppliedMigrationsAsync();
        Assert.Contains(
            migrations,
            migration => migration.EndsWith(
                "_InitialCreate",
                StringComparison.Ordinal));

        var roleNames = await db.Roles
            .AsNoTracking()
            .Select(role => role.RoleName)
            .ToArrayAsync();

        Assert.Contains("Guest", roleNames);
        Assert.Contains("Receptionist", roleNames);
        Assert.Contains("Administrator", roleNames);
    }

    private static string GetConnectionString()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("HRRS_TEST_CONNECTION")
            ?? Environment.GetEnvironmentVariable(
                "ConnectionStrings__HRRSConnection");

        if (!string.IsNullOrWhiteSpace(connectionString))
            return connectionString;

        var settingsPath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "../../../../HRRS.API/appsettings.Development.json"));

        using var document = JsonDocument.Parse(
            File.ReadAllText(settingsPath));

        if (document.RootElement.TryGetProperty(
                "ConnectionStrings", out var connectionStrings) &&
            connectionStrings.TryGetProperty(
                "HRRSConnection", out var value) &&
            !string.IsNullOrWhiteSpace(value.GetString()))
        {
            return value.GetString()!;
        }

        throw new InvalidOperationException(
            "Set HRRS_TEST_CONNECTION to the migrated development database connection string.");
    }
}
