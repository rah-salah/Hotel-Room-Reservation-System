namespace HRRS.Core.Entities;

public class Room
{
    public int RoomId { get; set; }
    public required string RoomNumber { get; set; }
    public int RoomTypeId { get; set; }
    public required RoomType RoomType { get; set; }
    public bool IsActive { get; set; } = true;
}