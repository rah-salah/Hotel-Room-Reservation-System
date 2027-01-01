namespace HRRS.Core.Entities;

public class ReservationRoom
{
    public int ReservationId { get; set; }
    public int RoomId { get; set; }

    public required Reservation Reservation { get; set; }
    public required Room Room { get; set; }

    public decimal BookedPricePerNight { get; set; }
}