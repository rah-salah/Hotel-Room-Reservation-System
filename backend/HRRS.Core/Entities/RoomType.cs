namespace HRRS.Core.Entities;

public class RoomType
{
    public int RoomTypeId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Room> Rooms { get; set; } = new List<Room>();

    public ICollection<RoomTypeFacility> RoomTypeFacilities { get; set; }
        = new List<RoomTypeFacility>();
}