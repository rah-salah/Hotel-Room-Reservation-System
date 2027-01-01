using System.ComponentModel.DataAnnotations;

namespace HRRS.Core.DTOs;

public record RecordPaymentRequest(
    [property: Range(1, int.MaxValue)] int ReservationId,
    [property: Range(1, int.MaxValue)] int RecordedByUserAccountId,
    [property: Range(typeof(decimal), "0.01", "99999999.99")] decimal Amount,
    [property: Required, StringLength(30, MinimumLength = 1)] string PaymentMethod,
    [property: StringLength(100)] string? TransactionReference
);
