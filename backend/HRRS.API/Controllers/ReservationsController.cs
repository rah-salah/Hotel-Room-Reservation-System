using HRRS.Core.DTOs;
using HRRS.Core.Interfaces;
using HRRS.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HRRS.API.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationsController(IReservationService reservations)
    : ControllerBase
{
    [HttpPost("online")]
    [ProducesResponseType<ReservationResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationResponseDto>> CreateOnline(
        CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var reservation = await reservations.CreateOnlineAsync(
                request, cancellationToken);
            return StatusCode(201, ToResponse(reservation));
        }
        catch (ArgumentException exception)
        {
            return ProblemResult(
                StatusCodes.Status400BadRequest,
                "Invalid reservation request",
                exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return MapServiceError(exception);
        }
    }

    [HttpPost("walk-in")]
    [ProducesResponseType<ReservationResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationResponseDto>> CreateWalkIn(
        CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var reservation = await reservations.CreateWalkInAsync(
                request, cancellationToken);
            return StatusCode(201, ToResponse(reservation));
        }
        catch (ArgumentException exception)
        {
            return ProblemResult(
                StatusCodes.Status400BadRequest,
                "Invalid reservation request",
                exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return MapServiceError(exception);
        }
    }
    [HttpPost("{reservationId:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(
        int reservationId,
        CancelReservationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await reservations.CancelAsync(
                reservationId,
                request.CancellationReason,
                cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return MapServiceError(exception);
        }
    }

    [HttpPost("{reservationId:int}/check-in")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CheckIn(
        int reservationId,
        CancellationToken cancellationToken)
    {
        try
        {
            await reservations.CheckInAsync(reservationId, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return MapServiceError(exception);
        }
    }

    [HttpPost("{reservationId:int}/check-out")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CheckOut(
        int reservationId,
        CancellationToken cancellationToken)
    {
        try
        {
            await reservations.CheckOutAsync(reservationId, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return MapServiceError(exception);
        }
    }

    private static ReservationResponseDto ToResponse(Reservation reservation) =>
        new(
            reservation.ReservationId,
            reservation.ReservationReference,
            reservation.GuestId,
            reservation.CheckInDate,
            reservation.CheckOutDate,
            reservation.NumberOfGuests,
            reservation.Status,
            reservation.ReservationRooms.Select(room => room.RoomId).ToArray());

    private ObjectResult MapServiceError(InvalidOperationException exception)
    {
        var notFound =
            exception.Message is "Reservation was not found."
                or "Guest was not found."
                or "The active account creating this reservation was not found.";

        return ProblemResult(
            notFound
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status409Conflict,
            notFound ? "Reservation resource not found" : "Reservation conflict",
            exception.Message);
    }

    private ObjectResult ProblemResult(
        int statusCode,
        string title,
        string detail) =>
        new(new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        })
        {
            StatusCode = statusCode
        };
}
