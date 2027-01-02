using System.Text.Json;
using HRRS.Core.DTOs;
using HRRS.Infrastructure.Data;
using HRRS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HRRS.Tests.Integration;

public class RoomManagementIntegrationTests
{
    [Fact]
    public async Task RoomTypeAndRoomCanBeCreatedReadAndUpdated()
    {
        var options = new DbContextOptionsBuilder<HRRSDbContext>()
            .UseSqlServer(GetConnectionString())
            .Options;

        await using var db = new HRRSDbContext(options);
        await using var transaction = await db.Database.BeginTransactionAsync();

        var service = new RoomManagementService(db);
        var suffix = Guid.NewGuid().ToString("N")[..10];

        Assert.True(await db.RoomTypes.AnyAsync(type => type.Name == "Standard"));
        Assert.True(await db.Facilities.AnyAsync(facility => facility.FacilityName == "Wi-Fi"));

        var roomType = await service.CreateRoomTypeAsync(
            new CreateRoomTypeRequestDto(
                $"Integration {suffix}",
                "Temporary room type for database integration test.",
                2,
                123m));

        var roomNumber = $"T{suffix}";

        var createdRoom = await service.CreateRoomAsync(
            new CreateRoomRequestDto(roomNumber, roomType.RoomTypeId, 2, "Ready"));

        var readRoom = await service.GetRoomAsync(createdRoom.RoomId);
        Assert.NotNull(readRoom);
        Assert.Equal(roomNumber, readRoom.RoomNumber);

        var updatedRoom = await service.UpdateRoomAsync(
            createdRoom.RoomId,
            new UpdateRoomRequestDto(
                roomNumber,
                roomType.RoomTypeId,
                3,
                "Needs Cleaning",
                true));

        Assert.NotNull(updatedRoom);
        Assert.Equal(3, updatedRoom.Floor);
        Assert.Equal("Needs Cleaning", updatedRoom.OperationalStatus);

        await transaction.RollbackAsync();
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
            "Set HRRS_TEST_CONNECTION to the development database connection string.");
    }
}
