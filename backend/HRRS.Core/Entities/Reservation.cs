namespace HRRS.Core.Entities;

public class Reservation
{
    public int ReservationId { get; set; }

    public int GuestId { get; set; }
    public int CreatedByUserAccountId { get; set; }

    public required Guest Guest { get; set; }
    public required UserAccount CreatedByUserAccount { get; set; }

    public required string ReservationReference { get; set; }

    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int NumberOfGuests { get; set; }

    public required string Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? HoldExpiresAt { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? ActualCheckInAt { get; set; }
    public DateTime? ActualCheckOutAt { get; set; }

    public ICollection<ReservationRoom> ReservationRooms { get; set; }
        = new List<ReservationRoom>();
}