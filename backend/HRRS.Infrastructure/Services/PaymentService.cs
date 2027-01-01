using System.Data;
using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Core.Interfaces;
using HRRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRRS.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private static readonly string[] AllowedMethods =
    [
        "Cash",
        "Bank Transfer",
        "Mobile Money"
    ];

    private readonly HRRSDbContext _dbContext;

    public PaymentService(HRRSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Payment> RecordAsync(
        RecordPaymentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Amount <= 0)
        {
            throw new ArgumentException("Payment amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.PaymentMethod))
        {
            throw new ArgumentException("Payment method is required.");
        }

        var paymentMethod = AllowedMethods.FirstOrDefault(
            method => string.Equals(
                method,
                request.PaymentMethod.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (paymentMethod is null)
        {
            throw new ArgumentException(
                "Payment method must be Cash, Bank Transfer, or Mobile Money.");
        }

        var transactionReference = request.TransactionReference?.Trim();

        if (paymentMethod != "Cash"
            && string.IsNullOrWhiteSpace(transactionReference))
        {
            throw new ArgumentException(
                "A transaction reference is required for bank or mobile payments.");
        }

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var reservation = await _dbContext.Reservations
            .Include(r => r.ReservationRooms)
            .SingleOrDefaultAsync(
                r => r.ReservationId == request.ReservationId,
                cancellationToken);

        if (reservation is null)
        {
            throw new InvalidOperationException("Reservation was not found.");
        }

        if (reservation.Status is not ("Pending" or "Confirmed" or "Checked-In"))
        {
            throw new InvalidOperationException(
                "Payments can only be recorded for pending, confirmed, or checked-in reservations.");
        }

        if (reservation.ReservationRooms.Count == 0)
        {
            throw new InvalidOperationException(
                "The reservation has no assigned rooms.");
        }

        var recorder = await _dbContext.UserAccounts
            .SingleOrDefaultAsync(
                u => u.UserAccountId == request.RecordedByUserAccountId
                     && u.IsActive,
                cancellationToken);
        if (recorder is null)
        {
            throw new InvalidOperationException(
                "The active account recording this payment was not found.");
        }

        var nights = reservation.CheckOutDate.DayNumber
                     - reservation.CheckInDate.DayNumber;

        var total = reservation.ReservationRooms.Sum(
            rr => rr.BookedPricePerNight * nights);

        var amountPaid = await _dbContext.Payments
            .Where(p => p.ReservationId == reservation.ReservationId)
            .SumAsync(p => p.Amount, cancellationToken);

        var balance = total - amountPaid;

        if (balance <= 0)
        {
            throw new InvalidOperationException(
                "This reservation has no outstanding balance.");
        }

        if (request.Amount > balance)
        {
            throw new ArgumentException(
                "Payment amount cannot be greater than the outstanding balance.");
        }

        var payment = new Payment
        {
            ReservationId = reservation.ReservationId,
            Reservation = reservation,
            RecordedByUserAccountId = recorder.UserAccountId,
            RecordedByUserAccount = recorder,
            Amount = request.Amount,
            PaymentMethod = paymentMethod,
            TransactionReference = transactionReference,
            PaidAt = DateTime.Now
        };

        _dbContext.Payments.Add(payment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return payment;
    }

    public async Task<PaymentBalanceResponseDto> GetBalanceAsync(
        int reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations
            .AsNoTracking()
            .Include(r => r.ReservationRooms)
            .SingleOrDefaultAsync(
                r => r.ReservationId == reservationId,
                cancellationToken);

        if (reservation is null)
        {
            throw new InvalidOperationException("Reservation was not found.");
        }

        var nights = reservation.CheckOutDate.DayNumber
                     - reservation.CheckInDate.DayNumber;

        var total = reservation.ReservationRooms.Sum(
            rr => rr.BookedPricePerNight * nights);

        var amountPaid = await _dbContext.Payments
            .Where(p => p.ReservationId == reservation.ReservationId)
            .SumAsync(p => p.Amount, cancellationToken);

        var balance = Math.Max(0m, total - amountPaid);

        var paymentStatus = amountPaid <= 0
            ? "Unpaid"
            : balance <= 0
                ? "Fully Paid"
                : "Partially Paid";

        return new PaymentBalanceResponseDto(
            reservation.ReservationId,
            total,
            amountPaid,
            balance,
            paymentStatus);
    }
}
