namespace GossipStokvels.Contracts.Users;

public class CreateUserRequest
{
    public string PhoneNumber { get; set; } = null!;
    public string? FullName { get; set; }
}
