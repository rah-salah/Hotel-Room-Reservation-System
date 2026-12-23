namespace HRRS.Core.Entities;

public class Guest
{
    public int GuestId { get; set; }
    public int PersonId { get; set; }

    public required Person Person { get; set; }

    public string? IDNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}