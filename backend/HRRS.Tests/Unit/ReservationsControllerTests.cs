using HRRS.API.Controllers;
using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HRRS.Tests.Unit;

public class ReservationsControllerTests
{
    [Fact]
    public async Task CreateOnlineReturnsCreatedReservation()
    {
        var reservation = CreateReservation();
        var controller = new ReservationsController(
            new StubReservationService { Reservation = reservation });

        var action = await controller.CreateOnline(
            ValidRequest(), CancellationToken.None);
 var result = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
        Assert.IsType<ReservationResponseDto>(result.Value);
    }

    [Fact]
    public async Task CreateOnlineReturnsBadRequestForInvalidReservation()
    {
        var controller = new ReservationsController(
            new StubReservationService
            {
                Error = new ArgumentException("Invalid dates.")
            });

        var action = await controller.CreateOnline(
            ValidRequest(), CancellationToken.None);

        var result = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
    }

    [Fact]
    public async Task CancelReturnsNoContentWhenServiceSucceeds()
    {
        var controller = new ReservationsController(
            new StubReservationService());

        var result = await controller.Cancel(
            8,
            new CancelReservationRequest("Guest request"),
            CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task CheckInReturnsNotFoundWhenReservationIsMissing()
    {
        var controller = new ReservationsController(
            new StubReservationService
            {
                Error = new InvalidOperationException(
                    "Reservation was not found.")
            });

        var result = await controller.CheckIn(8, CancellationToken.None);

        Assert.Equal(
            StatusCodes.Status404NotFound,
            Assert.IsType<ObjectResult>(result).StatusCode);
    }

    private static CreateReservationRequest ValidRequest() =>
        new(3, 4, new DateOnly(2027, 6, 10), new DateOnly(2027, 6, 12), 2, new[] { 5 });

    private static Reservation CreateReservation() =>
        new()
        {
            ReservationId = 8,
            GuestId = 3,
            CreatedByUserAccountId = 4,
            Guest = null!,
            CreatedByUserAccount = null!,
            ReservationReference = "HRTEST123",
            CheckInDate = new DateOnly(2027, 6, 10),
            CheckOutDate = new DateOnly(2027, 6, 12),
            NumberOfGuests = 2,
            Status = "Pending"
        };

    private sealed class StubReservationService : IReservationService
    {
        public Reservation? Reservation { get; init; }
        public Exception? Error { get; init; }

        public Task<Reservation> CreateOnlineAsync(
            CreateReservationRequest request,
            CancellationToken cancellationToken = default) =>
            CreateResult();

        public Task<Reservation> CreateWalkInAsync(
            CreateReservationRequest request,
            CancellationToken cancellationToken = default) =>
            CreateResult();

        public Task CancelAsync(
            int reservationId,
            string? cancellationReason,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task CheckInAsync(
            int reservationId,
            CancellationToken cancellationToken = default) =>
            Error is null ? Task.CompletedTask : Task.FromException(Error);

        public Task CheckOutAsync(
            int reservationId,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        private Task<Reservation> CreateResult()
        {
            if (Error is not null)
                return Task.FromException<Reservation>(Error);

            return Task.FromResult(
                Reservation ?? throw new InvalidOperationException(
                    "Test reservation is missing."));
        }
    }
}
