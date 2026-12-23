namespace HRRS.Core.Entities;

public class RoomTypeFacility
{
    public int RoomTypeFacilityId { get; set; }
    public int RoomTypeId { get; set; }
    public required RoomType RoomType { get; set; }
    public int FacilityId { get; set; }
    public required Facility Facility { get; set; }
}