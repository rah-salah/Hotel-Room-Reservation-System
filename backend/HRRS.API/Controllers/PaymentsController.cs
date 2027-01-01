using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRRS.API.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController(IPaymentService payments) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<PaymentResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaymentResponseDto>> Record(
        RecordPaymentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var payment = await payments.RecordAsync(request, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, ToResponse(payment));
        }
        catch (ArgumentException exception)
        {
            return CreateProblem(
                StatusCodes.Status400BadRequest,
                "Invalid payment request",
                exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return MapServiceError(exception);
        }
    }

    [HttpGet("reservations/{reservationId:int}/balance")]
    [ProducesResponseType<PaymentBalanceResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentBalanceResponseDto>> GetBalance(
        int reservationId,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await payments.GetBalanceAsync(
                reservationId, cancellationToken));
        }
        catch (InvalidOperationException exception)
        {
            return MapServiceError(exception);
        }
    }

    private static PaymentResponseDto ToResponse(Payment payment) =>
        new(
            payment.PaymentId,
            payment.ReservationId,
            payment.Amount,
            payment.PaymentMethod,
            payment.TransactionReference,
            payment.PaidAt);

    private ObjectResult MapServiceError(InvalidOperationException exception)
    {
        var notFound =
            exception.Message is "Reservation was not found."
                or "The active account recording this payment was not found.";

        return CreateProblem(
            notFound
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status409Conflict,
            notFound ? "Payment resource not found" : "Payment conflict",
            exception.Message);
    }

    private ObjectResult CreateProblem(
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
