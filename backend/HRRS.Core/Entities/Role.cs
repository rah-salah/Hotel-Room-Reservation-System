namespace HRRS.Core.Entities;

public class Role
{
    public int RoleId { get; set; }

    public required string RoleName { get; set; }

    public ICollection<UserAccount> UserAccounts { get; set; }
        = new List<UserAccount>();
}