using System.ComponentModel.DataAnnotations;
using HRRS.API.Controllers;
using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HRRS.Tests.Unit;

public class PaymentsControllerTests
{
    [Fact]
    public async Task RecordReturnsCreatedPayment()
    {
        var payment = CreatePayment();
        var controller = new PaymentsController(
            new StubPaymentService { Payment = payment });

        var action = await controller.Record(
            ValidRequest(), CancellationToken.None);

        var result = Assert.IsType<ObjectResult>(action.Result);
        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
        Assert.IsType<PaymentResponseDto>(result.Value);
    }

    [Fact]
    public async Task RecordReturnsBadRequestForInvalidPayment()
    {
        var controller = new PaymentsController(
            new StubPaymentService
            {
                Error = new ArgumentException("Payment amount must be positive.")
            });

        var action = await controller.Record(
            ValidRequest(), CancellationToken.None);

        Assert.Equal(
            StatusCodes.Status400BadRequest,
            Assert.IsType<ObjectResult>(action.Result).StatusCode);
    }

    [Fact]
    public async Task GetBalanceReturnsReservationBalance()
    {
        var balance = new PaymentBalanceResponseDto(
            9, 300m, 100m, 200m, "Partially Paid");
        var controller = new PaymentsController(
            new StubPaymentService { Balance = balance });

        var action = await controller.GetBalance(9, CancellationToken.None);

        Assert.Equal(
            balance,
            Assert.IsType<OkObjectResult>(action.Result).Value);
    }

    [Fact]
    public async Task GetBalanceReturnsNotFoundForMissingReservation()
    {
        var controller = new PaymentsController(
            new StubPaymentService
            {
                Error = new InvalidOperationException(
                    "Reservation was not found.")
            });

        var action = await controller.GetBalance(9, CancellationToken.None);

        Assert.Equal(
            StatusCodes.Status404NotFound,
            Assert.IsType<ObjectResult>(action.Result).StatusCode);
    }

    [Fact]
    public void RecordPaymentRequestRejectsInvalidValues()
    {
        var request = new RecordPaymentRequest(0, 0, 0m, "", null);
        var errors = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            errors,
            validateAllProperties: true);

        Assert.False(valid);
        Assert.NotEmpty(errors);
    }

    private static RecordPaymentRequest ValidRequest() =>
        new(9, 4, 100m, "Cash", null);

    private static Payment CreatePayment() =>
        new()
        {
            PaymentId = 12,
            ReservationId = 9,
            RecordedByUserAccountId = 4,
            Reservation = null!,
            RecordedByUserAccount = null!,
            Amount = 100m,
            PaymentMethod = "Cash",
            PaidAt = new DateTime(2027, 6, 10, 12, 0, 0)
        };

    private sealed class StubPaymentService : IPaymentService
    {
        public Payment? Payment { get; init; }
        public PaymentBalanceResponseDto? Balance { get; init; }
        public Exception? Error { get; init; }

        public Task<Payment> RecordAsync(
            RecordPaymentRequest request,
            CancellationToken cancellationToken = default)
        {
            if (Error is not null)
                return Task.FromException<Payment>(Error);

            return Task.FromResult(
                Payment ?? throw new InvalidOperationException(
                    "Test payment is missing."));
        }
 public Task<PaymentBalanceResponseDto> GetBalanceAsync(
            int reservationId,
            CancellationToken cancellationToken = default)
        {
            if (Error is not null)
                return Task.FromException<PaymentBalanceResponseDto>(Error);

            return Task.FromResult(
                Balance ?? throw new InvalidOperationException(
                    "Test balance is missing."));
        }
    }
}
