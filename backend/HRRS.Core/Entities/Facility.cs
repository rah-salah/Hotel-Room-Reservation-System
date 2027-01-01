namespace HRRS.Core.Entities;

public class Facility
{
    public int FacilityId { get; set; }
    public required string FacilityName { get; set; }

    public ICollection<RoomTypeFacility> RoomTypeFacilities { get; set; }
        = new List<RoomTypeFacility>();
}
