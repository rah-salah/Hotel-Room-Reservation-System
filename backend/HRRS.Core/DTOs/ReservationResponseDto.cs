namespace HRRS.Core.DTOs;

public sealed record ReservationResponseDto(
    int ReservationId,
    string ReservationReference,
    int GuestId,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    int NumberOfGuests,
    string Status,
    IReadOnlyList<int> RoomIds);
