using HRRS.Core.DTOs;
using HRRS.Core.Entities;

namespace HRRS.Core.Interfaces;

public interface IReservationService
{
    Task<Reservation> CreateOnlineAsync(CreateReservationRequest request, CancellationToken cancellationToken = default);
    Task<Reservation> CreateWalkInAsync(CreateReservationRequest request, CancellationToken cancellationToken = default);
    Task CancelAsync(int reservationId, string? cancellationReason, CancellationToken cancellationToken = default);
    Task CheckInAsync(int reservationId, CancellationToken cancellationToken = default);
    Task CheckOutAsync(int reservationId, CancellationToken cancellationToken = default);
}
