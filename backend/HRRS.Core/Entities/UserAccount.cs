namespace HRRS.Core.Entities;

public class UserAccount
{
    public int UserAccountId { get; set; }

    public int PersonId { get; set; }
    public int RoleId { get; set; }

    public required Person Person { get; set; }
    public required Role Role { get; set; }

    public required string PasswordHash { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}