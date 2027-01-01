using System.ComponentModel.DataAnnotations;

namespace HRRS.Core.DTOs;

public sealed record RoomResponseDto(
    int RoomId,
    string RoomNumber,
    int RoomTypeId,
    string RoomTypeName,
    int Floor,
    string OperationalStatus,
    bool IsActive);

public sealed record RoomTypeResponseDto(
    int RoomTypeId,
    string Name,
    string Description,
    int Capacity,
    decimal PricePerNight,
    bool IsActive,
    IReadOnlyList<string> Facilities);

public sealed record CreateRoomRequestDto(
    [property: Required, StringLength(20, MinimumLength = 1)]
    string RoomNumber,
    [property: Range(1, int.MaxValue)]
    int RoomTypeId,
    [property: Range(0, 99)]
    int Floor,
    [property: Required, RegularExpression("^(Ready|Occupied|Needs Cleaning|Under Maintenance)$")]
    string OperationalStatus);

public sealed record UpdateRoomRequestDto(
    [property: Required, StringLength(20, MinimumLength = 1)]
    string RoomNumber,
    [property: Range(1, int.MaxValue)]
    int RoomTypeId,
    [property: Range(0, 99)]
    int Floor,
    [property: Required, RegularExpression("^(Ready|Occupied|Needs Cleaning|Under Maintenance)$")]
    string OperationalStatus,
    bool IsActive);

public sealed record CreateRoomTypeRequestDto(
    [property: Required, StringLength(100, MinimumLength = 1)]
    string Name,
    [property: Required, StringLength(500, MinimumLength = 1)]
    string Description,
    [property: Range(1, 50)]
    int Capacity,
    [property: Range(typeof(decimal), "0.01", "99999999.99")]
    decimal PricePerNight);

public sealed record UpdateRoomTypeRequestDto(
    [property: Required, StringLength(100, MinimumLength = 1)]
    string Name,
    [property: Required, StringLength(500, MinimumLength = 1)]
    string Description,
    [property: Range(1, 50)]
    int Capacity,
    [property: Range(typeof(decimal), "0.01", "99999999.99")]
    decimal PricePerNight,
    bool IsActive);
