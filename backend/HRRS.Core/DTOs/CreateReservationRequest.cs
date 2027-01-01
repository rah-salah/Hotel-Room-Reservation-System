namespace HRRS.Core.DTOs;

public record CreateReservationRequest(
    int GuestId,
    int CreatedByUserAccountId,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    int NumberOfGuests,
    IReadOnlyCollection<int> RoomIds
);
