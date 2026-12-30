namespace HRRS.Core.Entities;

public class Payment
{
    public int PaymentId { get; set; }

    public int ReservationId { get; set; }
    public int RecordedByUserAccountId { get; set; }

    public required Reservation Reservation { get; set; }
    public required UserAccount RecordedByUserAccount { get; set; }

    public decimal Amount { get; set; }
    public required string PaymentMethod { get; set; }
    public string? TransactionReference { get; set; }
    public DateTime PaidAt { get; set; }
}