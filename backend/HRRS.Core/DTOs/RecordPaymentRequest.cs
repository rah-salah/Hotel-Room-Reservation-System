namespace HRRS.Core.DTOs;

public record RecordPaymentRequest(
    int ReservationId,
    int RecordedByUserAccountId,
    decimal Amount,
    string PaymentMethod,
    string? TransactionReference
);
