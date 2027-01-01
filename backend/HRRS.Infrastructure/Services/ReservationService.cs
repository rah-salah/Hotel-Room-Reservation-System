using System.Data;
using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Core.Interfaces;
using HRRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRRS.Infrastructure.Services;

public class ReservationService : IReservationService
{
    private readonly HRRSDbContext _dbContext;

    public ReservationService(HRRSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Reservation> CreateOnlineAsync(
        CreateReservationRequest request,
        CancellationToken cancellationToken = default)
    {
        return CreateAsync(request, false, cancellationToken);
    }

    public Task<Reservation> CreateWalkInAsync(
        CreateReservationRequest request,
        CancellationToken cancellationToken = default)
    {
        return CreateAsync(request, true, cancellationToken);
    }

    private async Task<Reservation> CreateAsync(
        CreateReservationRequest request,
        bool isWalkIn,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var nights = request.CheckOutDate.DayNumber -
                     request.CheckInDate.DayNumber;

        if (nights < 1 || nights > 30)
            throw new ArgumentException(
                "A reservation must be between 1 and 30 nights.");

        if (request.NumberOfGuests < 1)
            throw new ArgumentException(
                "A reservation must include at least one guest.");

        if (request.RoomIds is null)
            throw new ArgumentException("Room IDs are required.");

        var roomIds = request.RoomIds.Distinct().ToArray();

        if (roomIds.Length != request.RoomIds.Count)
            throw new ArgumentException(
                "Duplicate room IDs are not allowed.");

        if (roomIds.Length < 1 || roomIds.Length > 3)
            throw new ArgumentException(
                "Select between 1 and 3 rooms.");

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var guest = await _dbContext.Guests
            .SingleOrDefaultAsync(
                g => g.GuestId == request.GuestId,
                cancellationToken);

        if (guest is null)
            throw new InvalidOperationException("Guest was not found.");

        var creatorExists = await _dbContext.UserAccounts
            .AnyAsync(
                u => u.UserAccountId == request.CreatedByUserAccountId
                     && u.IsActive,
                cancellationToken);

        if (!creatorExists)
            throw new InvalidOperationException(
                "The active account creating this reservation was not found.");

        var rooms = await _dbContext.Rooms
            .Include(r => r.RoomType)
            .Where(r => roomIds.Contains(r.RoomId) && r.IsActive)
            .ToListAsync(cancellationToken);

        if (rooms.Count != roomIds.Length)
            throw new InvalidOperationException(
                "One or more selected rooms are unavailable.");

        var totalCapacity = rooms.Sum(r => r.RoomType.Capacity);

        if (request.NumberOfGuests > totalCapacity)
            throw new ArgumentException(
                "Selected rooms do not have enough capacity.");

        var now = DateTime.Now;

        var roomUnavailable = await _dbContext.ReservationRooms
            .AnyAsync(
                rr =>
                    roomIds.Contains(rr.RoomId)
                    && rr.Reservation.CheckInDate < request.CheckOutDate
                    && request.CheckInDate < rr.Reservation.CheckOutDate
                    && (
                        rr.Reservation.Status == "Confirmed"
                        || rr.Reservation.Status == "Checked-In"
                        || (
                            rr.Reservation.Status == "Pending"
                            && rr.Reservation.HoldExpiresAt != null
                            && rr.Reservation.HoldExpiresAt > now
                        )
                    ),
                cancellationToken);

        if (roomUnavailable)
            throw new InvalidOperationException(
                "One or more selected rooms are unavailable for those dates.");

        var creator = await _dbContext.UserAccounts
            .SingleAsync(
                u => u.UserAccountId == request.CreatedByUserAccountId,
                cancellationToken);

        var reservation = new Reservation
        {
            GuestId = guest.GuestId,
            Guest = guest,
            CreatedByUserAccountId = creator.UserAccountId,
            CreatedByUserAccount = creator,
            ReservationReference = $"HR{Guid.NewGuid():N}"[..30],
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            NumberOfGuests = request.NumberOfGuests,
            Status = isWalkIn ? "Confirmed" : "Pending",
            CreatedAt = now,
            HoldExpiresAt = isWalkIn ? null : now.AddHours(24)
        };

        foreach (var room in rooms)
        {
            reservation.ReservationRooms.Add(new ReservationRoom
            {
                Reservation = reservation,
                Room = room,
                RoomId = room.RoomId,
                BookedPricePerNight = room.RoomType.PricePerNight
            });
        }

        _dbContext.Reservations.Add(reservation);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return reservation;
    }

    public async Task CancelAsync(
        int reservationId,
        string? cancellationReason,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations
            .SingleOrDefaultAsync(
                r => r.ReservationId == reservationId,
                cancellationToken);

        if (reservation is null)
            throw new InvalidOperationException("Reservation was not found.");

        if (reservation.Status is not ("Pending" or "Confirmed"))
            throw new InvalidOperationException(
                "Only pending or confirmed reservations can be cancelled.");

        reservation.Status = "Cancelled";
        reservation.CancellationReason = cancellationReason?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task CheckInAsync(
        int reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations
            .Include(r => r.Guest)
            .Include(r => r.ReservationRooms)
                .ThenInclude(rr => rr.Room)
            .SingleOrDefaultAsync(
                r => r.ReservationId == reservationId,
                cancellationToken);

        if (reservation is null)
            throw new InvalidOperationException("Reservation was not found.");

        if (reservation.Status != "Confirmed")
            throw new InvalidOperationException(
                "Only confirmed reservations can be checked in.");

        var today = DateOnly.FromDateTime(DateTime.Now);

        if (today < reservation.CheckInDate ||
            today >= reservation.CheckOutDate)
            throw new InvalidOperationException(
                "Check-in is only allowed during the reservation stay dates.");

        if (string.IsNullOrWhiteSpace(reservation.Guest.IDNumber))
            throw new InvalidOperationException(
                "Guest ID number is required before check-in.");

        if (reservation.ReservationRooms.Count < 1 ||
            reservation.ReservationRooms.Count > 3)
            throw new InvalidOperationException(
                "The reservation must have between 1 and 3 rooms.");

        if (reservation.ReservationRooms.Any(
                rr => rr.Room.OperationalStatus != "Ready"))
            throw new InvalidOperationException(
                "All assigned rooms must be ready before check-in.");

        foreach (var item in reservation.ReservationRooms)
            item.Room.OperationalStatus = "Occupied";

        reservation.Status = "Checked-In";
        reservation.ActualCheckInAt = DateTime.Now;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task CheckOutAsync(
        int reservationId,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations
            .Include(r => r.ReservationRooms)
                .ThenInclude(rr => rr.Room)
            .SingleOrDefaultAsync(
                r => r.ReservationId == reservationId,
                cancellationToken);

        if (reservation is null)
            throw new InvalidOperationException("Reservation was not found.");

        if (reservation.Status != "Checked-In")
            throw new InvalidOperationException(
                "Only checked-in reservations can be checked out.");

        var nights = reservation.CheckOutDate.DayNumber -
                     reservation.CheckInDate.DayNumber;

        var total = reservation.ReservationRooms.Sum(
            rr => rr.BookedPricePerNight * nights);

        var paid = await _dbContext.Payments
            .Where(p => p.ReservationId == reservation.ReservationId)
            .SumAsync(p => p.Amount, cancellationToken);

        if (paid < total)
            throw new InvalidOperationException(
                "The reservation balance must be paid before check-out.");

        foreach (var item in reservation.ReservationRooms)
            item.Room.OperationalStatus = "Needs Cleaning";

        reservation.Status = "Checked-Out";
        reservation.ActualCheckOutAt = DateTime.Now;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
