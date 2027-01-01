using HRRS.Core.DTOs;

namespace HRRS.Core.Interfaces;

public interface IRoomManagementService
{
    Task<IReadOnlyList<RoomResponseDto>> GetRoomsAsync(
        CancellationToken cancellationToken = default);
    Task<RoomResponseDto?> GetRoomAsync(
        int roomId, CancellationToken cancellationToken = default);
    Task<RoomResponseDto> CreateRoomAsync(
        CreateRoomRequestDto request, CancellationToken cancellationToken = default);
    Task<RoomResponseDto?> UpdateRoomAsync(
        int roomId, UpdateRoomRequestDto request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoomTypeResponseDto>> GetRoomTypesAsync(
        CancellationToken cancellationToken = default);
    Task<RoomTypeResponseDto?> GetRoomTypeAsync(
        int roomTypeId, CancellationToken cancellationToken = default);
    Task<RoomTypeResponseDto> CreateRoomTypeAsync(
        CreateRoomTypeRequestDto request, CancellationToken cancellationToken = default);
    Task<RoomTypeResponseDto?> UpdateRoomTypeAsync(
        int roomTypeId, UpdateRoomTypeRequestDto request,
        CancellationToken cancellationToken = default);
}
