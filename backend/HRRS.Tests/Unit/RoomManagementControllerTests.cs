using System.ComponentModel.DataAnnotations;
using HRRS.API.Controllers;
using HRRS.Core.DTOs;
using HRRS.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HRRS.Tests.Unit;

public class RoomManagementControllerTests
{
    [Fact]
    public async Task GetRoomReturnsNotFoundWhenMissing()
    {
        var controller = new RoomsController(new StubRoomService());

        var action = await controller.GetRoom(42, CancellationToken.None);

        Assert.IsType<NotFoundResult>(action.Result);
    }

    [Fact]
    public async Task CreateRoomReturnsCreatedResponse()
    {
        var room = new RoomResponseDto(
            42, "204", 3, "Deluxe", 2, "Ready", true);
        var controller = new RoomsController(
            new StubRoomService { Room = room });

        var action = await controller.CreateRoom(
            new CreateRoomRequestDto("204", 3, 2, "Ready"),
            CancellationToken.None);

        var result = Assert.IsType<CreatedAtRouteResult>(action.Result);
        Assert.Equal("GetRoom", result.RouteName);
        Assert.Equal(room, result.Value);
    }

    [Fact]
    public async Task CreateRoomReturnsConflictForDuplicateRoomNumber()
    {
        var controller = new RoomsController(new StubRoomService
        {
            RoomCreateError =
                new InvalidOperationException("Room number already exists.")
        });

        var action = await controller.CreateRoom(
            new CreateRoomRequestDto("204", 3, 2, "Ready"),
            CancellationToken.None);

        var result = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(StatusCodes.Status409Conflict, result.StatusCode);
    }

    [Fact]
    public async Task GetRoomTypeReturnsRoomTypeWhenFound()
    {
        var roomType = new RoomTypeResponseDto(
            3, "Deluxe", "Large room", 2, 150m, true,
            new[] { "Wi-Fi" });
        var controller = new RoomTypesController(
            new StubRoomService { RoomType = roomType });

        var action = await controller.GetRoomType(
            3, CancellationToken.None);

        Assert.Equal(
            roomType,
            Assert.IsType<OkObjectResult>(action.Result).Value);
    }

    [Fact]
    public async Task CreateRoomTypeReturnsCreatedResponse()
    {
        var roomType = new RoomTypeResponseDto(
            3, "Deluxe", "Large room", 2, 150m, true,
            Array.Empty<string>());
        var controller = new RoomTypesController(
            new StubRoomService { RoomType = roomType });

        var action = await controller.CreateRoomType(
            new CreateRoomTypeRequestDto("Deluxe", "Large room", 2, 150m),
            CancellationToken.None);

        var result = Assert.IsType<CreatedAtRouteResult>(action.Result);
        Assert.Equal("GetRoomType", result.RouteName);
        Assert.Equal(roomType, result.Value);
    }

    [Fact]
    public void CreateRoomRequestRejectsInvalidValues()
    {
        var request = new CreateRoomRequestDto(
            "", 0, -1, "Unknown");
        var errors = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            errors,
            validateAllProperties: true);

        Assert.False(valid);
        Assert.NotEmpty(errors);
    }

    private sealed class StubRoomService : IRoomManagementService
    {
        public RoomResponseDto? Room { get; init; }
        public RoomTypeResponseDto? RoomType { get; init; }
        public Exception? RoomCreateError { get; init; }

        public Task<IReadOnlyList<RoomResponseDto>> GetRoomsAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RoomResponseDto>>(
                Room is null ? Array.Empty<RoomResponseDto>() : new[] { Room });

        public Task<RoomResponseDto?> GetRoomAsync(
            int roomId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Room);

        public Task<RoomResponseDto> CreateRoomAsync(
            CreateRoomRequestDto request,
            CancellationToken cancellationToken = default)
        {
            if (RoomCreateError is not null)
                throw RoomCreateError;

            return Task.FromResult(
                Room ?? throw new InvalidOperationException("Test room is missing."));
        }

        public Task<RoomResponseDto?> UpdateRoomAsync(
            int roomId,
            UpdateRoomRequestDto request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Room);

        public Task<IReadOnlyList<RoomTypeResponseDto>> GetRoomTypesAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RoomTypeResponseDto>>(
                RoomType is null
                    ? Array.Empty<RoomTypeResponseDto>()
                    : new[] { RoomType });

        public Task<RoomTypeResponseDto?> GetRoomTypeAsync(
            int roomTypeId, CancellationToken cancellationToken = default) =>
            Task.FromResult(RoomType);

        public Task<RoomTypeResponseDto> CreateRoomTypeAsync(
            CreateRoomTypeRequestDto request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(
                RoomType ?? throw new InvalidOperationException(
                    "Test room type is missing."));

        public Task<RoomTypeResponseDto?> UpdateRoomTypeAsync(
            int roomTypeId,
            UpdateRoomTypeRequestDto request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(RoomType);
    }
}
