namespace HRRS.Core.Entities;

public class Person
{
    public int PersonId { get; set; }
    public required string FullName { get; set; }
    public required string PhoneNumber { get; set; }
    public string? Email { get; set; }

    public Guest? Guest { get; set; }
}