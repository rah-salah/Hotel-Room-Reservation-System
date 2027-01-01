namespace HRRS.Core.DTOs;

public record PaymentBalanceResponseDto(
    int ReservationId,
    decimal Total,
    decimal AmountPaid,
    decimal Balance,
    string PaymentStatus
);
