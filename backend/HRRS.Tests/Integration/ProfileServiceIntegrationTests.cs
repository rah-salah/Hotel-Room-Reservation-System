using System.Text.Json;
using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Infrastructure.Data;
using HRRS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HRRS.Tests.Integration;

public sealed class ProfileServiceIntegrationTests
{
    [Fact]
    public async Task GetProfileAsync_ReturnsProfileSavedInDatabase()
    {
        await using var context = CreateDbContext();
        var person = NewPerson();
        context.People.Add(person);
        await context.SaveChangesAsync();

        try
        {
            var result = await new ProfileService(context)
                .GetProfileAsync(person.PersonId);

            Assert.NotNull(result);
            Assert.Equal(person.PersonId, result.PersonId);
            Assert.Equal(person.FullName, result.FullName);
            Assert.Equal(person.PhoneNumber, result.PhoneNumber);
            Assert.Equal(person.Email, result.Email);
        }
        finally
        {
            await DeletePersonAsync(context, person.PersonId);
        }
    }

    [Fact]
    public async Task UpdateProfileAsync_PersistsProfileChanges()
    {
        await using var context = CreateDbContext();
        var person = NewPerson();
        context.People.Add(person);
        await context.SaveChangesAsync();

        try
        {
            var result = await new ProfileService(context).UpdateProfileAsync(
                person.PersonId,
                new UpdateProfileDto("Updated Profile", "0922222222"));

            Assert.Equal("Updated Profile", result.FullName);
            Assert.Equal("0922222222", result.PhoneNumber);

            context.ChangeTracker.Clear();

            var saved = await new ProfileService(context)
                .GetProfileAsync(person.PersonId);

            Assert.NotNull(saved);
            Assert.Equal("Updated Profile", saved.FullName);
            Assert.Equal("0922222222", saved.PhoneNumber);
            Assert.Equal(person.Email, saved.Email);
        }
        finally
        {
            await DeletePersonAsync(context, person.PersonId);
        }
    }

    private static Person NewPerson() => new()
    {
        FullName = "Integration Test Profile",
        PhoneNumber = "0911111111",
        Email = $"profile-test-{Guid.NewGuid():N}@example.test"
    };

    private static HRRSDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<HRRSDbContext>()
            .UseSqlServer(GetConnectionString())
            .Options;

        return new HRRSDbContext(options);
    }

    private static string GetConnectionString()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("HRRS_TEST_CONNECTION")
            ?? Environment.GetEnvironmentVariable(
                "ConnectionStrings__HRRSConnection");

        if (!string.IsNullOrWhiteSpace(connectionString))
            return connectionString;

        var backendPath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var settingsPath = Path.Combine(
            backendPath, "HRRS.API", "appsettings.Development.json");

        if (File.Exists(settingsPath))
        {
            using var settings = JsonDocument.Parse(
                File.ReadAllText(settingsPath));

            if (settings.RootElement.TryGetProperty(
                    "ConnectionStrings", out var connectionStrings)
                && connectionStrings.TryGetProperty(
                    "HRRSConnection", out var configuredConnection)
                && !string.IsNullOrWhiteSpace(configuredConnection.GetString()))
            {
                return configuredConnection.GetString()!;
            }
        }

        return @"Server=(localdb)\MSSQLLocalDB;Database=HRRS;Trusted_Connection=True;TrustServerCertificate=True";
    }private static async Task DeletePersonAsync(
        HRRSDbContext context,
        int personId)
    {
        var person = await context.People.FindAsync(personId);

        if (person is not null)
        {
            context.People.Remove(person);
            await context.SaveChangesAsync();
        }
    }
}
