namespace HRRS.Core.DTOs;

public sealed record PaymentResponseDto(
    int PaymentId,
    int ReservationId,
    decimal Amount,
    string PaymentMethod,
    string? TransactionReference,
    DateTime PaidAt);
