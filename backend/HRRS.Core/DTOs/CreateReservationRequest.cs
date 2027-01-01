using System.ComponentModel.DataAnnotations;

namespace HRRS.Core.DTOs;

public record CreateReservationRequest(
    [property: Range(1, int.MaxValue)] int GuestId,
    [property: Range(1, int.MaxValue)] int CreatedByUserAccountId,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    [property: Range(1, int.MaxValue)] int NumberOfGuests,
    [property: Required, MinLength(1), MaxLength(3)]
    IReadOnlyCollection<int> RoomIds
);
