namespace BinusMarketplace.Api.Data.Entities;

public class MsUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? AvatarPath { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public int FailedLoginCount { get; set; } = 0;
    public DateTime? LockoutUntil { get; set; }

    public ICollection<MsProduct> Products { get; set; } = new List<MsProduct>();
    public ICollection<TrComment> Comments { get; set; } = new List<TrComment>();
}