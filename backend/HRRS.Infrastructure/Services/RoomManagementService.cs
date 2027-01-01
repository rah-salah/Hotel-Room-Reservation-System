using HRRS.Core.DTOs;
using HRRS.Core.Entities;
using HRRS.Core.Interfaces;
using HRRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRRS.Infrastructure.Services;

public sealed class RoomManagementService(HRRSDbContext db) : IRoomManagementService
{
    public async Task<IReadOnlyList<RoomResponseDto>> GetRoomsAsync(
        CancellationToken cancellationToken = default) =>
        await db.Rooms.AsNoTracking()
            .OrderBy(room => room.RoomNumber)
            .Select(room => new RoomResponseDto(
                room.RoomId,
                room.RoomNumber,
                room.RoomTypeId,
                room.RoomType.Name,
                room.Floor,
                room.OperationalStatus,
                room.IsActive))
            .ToListAsync(cancellationToken);

    public async Task<RoomResponseDto?> GetRoomAsync(
        int roomId, CancellationToken cancellationToken = default) =>
        await db.Rooms.AsNoTracking()
            .Where(room => room.RoomId == roomId)
            .Select(room => new RoomResponseDto(
                room.RoomId,
                room.RoomNumber,
                room.RoomTypeId,
                room.RoomType.Name,
                room.Floor,
                room.OperationalStatus,
                room.IsActive))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<RoomResponseDto> CreateRoomAsync(
        CreateRoomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (await db.Rooms.AnyAsync(
                room => room.RoomNumber == request.RoomNumber,
                cancellationToken))
            throw new InvalidOperationException("That room number already exists.");

        var roomType = await db.RoomTypes.SingleOrDefaultAsync(
            type => type.RoomTypeId == request.RoomTypeId && type.IsActive,
            cancellationToken)
            ?? throw new KeyNotFoundException("The active room type was not found.");

        var room = new Room
        {
            RoomNumber = request.RoomNumber.Trim(),
            RoomTypeId = roomType.RoomTypeId,
            RoomType = roomType,
            Floor = request.Floor,
            OperationalStatus = request.OperationalStatus,
            IsActive = true
        };

        db.Rooms.Add(room);
        await db.SaveChangesAsync(cancellationToken);

        return new RoomResponseDto(
            room.RoomId, room.RoomNumber, room.RoomTypeId,
            roomType.Name, room.Floor, room.OperationalStatus, room.IsActive);
    }

    public async Task<RoomResponseDto?> UpdateRoomAsync(
        int roomId,
        UpdateRoomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var room = await db.Rooms.SingleOrDefaultAsync(
            item => item.RoomId == roomId, cancellationToken);
        if (room is null)
            return null;

        if (await db.Rooms.AnyAsync(
                item => item.RoomId != roomId &&
                        item.RoomNumber == request.RoomNumber,
                cancellationToken))
            throw new InvalidOperationException("That room number already exists.");

        var roomType = await db.RoomTypes.SingleOrDefaultAsync(
            type => type.RoomTypeId == request.RoomTypeId && type.IsActive,
            cancellationToken)
            ?? throw new KeyNotFoundException("The active room type was not found.");

        room.RoomNumber = request.RoomNumber.Trim();
        room.RoomTypeId = roomType.RoomTypeId;
        room.RoomType = roomType;
        room.Floor = request.Floor;
        room.OperationalStatus = request.OperationalStatus;
        room.IsActive = request.IsActive;

        await db.SaveChangesAsync(cancellationToken);

        return new RoomResponseDto(
            room.RoomId, room.RoomNumber, room.RoomTypeId,
            roomType.Name, room.Floor, room.OperationalStatus, room.IsActive);
    }

    public async Task<IReadOnlyList<RoomTypeResponseDto>> GetRoomTypesAsync(
        CancellationToken cancellationToken = default) =>
        await db.RoomTypes.AsNoTracking()
            .OrderBy(type => type.Name)
            .Select(type => new RoomTypeResponseDto(
                type.RoomTypeId,
                type.Name,
                type.Description,
                type.Capacity,
                type.PricePerNight,
                type.IsActive,
                type.RoomTypeFacilities
                    .Select(link => link.Facility.FacilityName)
                    .OrderBy(name => name)
                    .ToList()))
            .ToListAsync(cancellationToken);

    public async Task<RoomTypeResponseDto?> GetRoomTypeAsync(
        int roomTypeId, CancellationToken cancellationToken = default) =>
        await db.RoomTypes.AsNoTracking()
            .Where(type => type.RoomTypeId == roomTypeId)
            .Select(type => new RoomTypeResponseDto(
                type.RoomTypeId,
                type.Name,
                type.Description,
                type.Capacity,
                type.PricePerNight,
                type.IsActive,
                type.RoomTypeFacilities
                    .Select(link => link.Facility.FacilityName)
                    .OrderBy(name => name)
                    .ToList()))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<RoomTypeResponseDto> CreateRoomTypeAsync(
        CreateRoomTypeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        if (await db.RoomTypes.AnyAsync(
                type => type.Name == name, cancellationToken))
            throw new InvalidOperationException("That room type name already exists.");

        var roomType = new RoomType
        {
            Name = name,
            Description = request.Description.Trim(),
            Capacity = request.Capacity,
            PricePerNight = request.PricePerNight,
            IsActive = true
        };

        db.RoomTypes.Add(roomType);
        await db.SaveChangesAsync(cancellationToken);

        return new RoomTypeResponseDto(
            roomType.RoomTypeId, roomType.Name, roomType.Description,
            roomType.Capacity, roomType.PricePerNight, roomType.IsActive,
            Array.Empty<string>());
    }

    public async Task<RoomTypeResponseDto?> UpdateRoomTypeAsync(
        int roomTypeId,
        UpdateRoomTypeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var roomType = await db.RoomTypes.SingleOrDefaultAsync(
            type => type.RoomTypeId == roomTypeId, cancellationToken);
        if (roomType is null)
            return null;

        var name = request.Name.Trim();
        if (await db.RoomTypes.AnyAsync(
                type => type.RoomTypeId != roomTypeId && type.Name == name,
                cancellationToken))
            throw new InvalidOperationException("That room type name already exists.");

        roomType.Name = name;
        roomType.Description = request.Description.Trim();
        roomType.Capacity = request.Capacity;
        roomType.PricePerNight = request.PricePerNight;
        roomType.IsActive = request.IsActive;

        await db.SaveChangesAsync(cancellationToken);

        return await GetRoomTypeAsync(roomTypeId, cancellationToken);
    }
}
