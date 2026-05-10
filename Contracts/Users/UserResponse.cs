namespace GossipStokvels.Contracts.Users;

public class UserResponse
{
    public Guid Id { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; }
}
