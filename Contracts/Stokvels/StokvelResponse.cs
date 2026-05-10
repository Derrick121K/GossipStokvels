namespace GossipStokvels.Contracts.Stokvels;

public class StokvelResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Role { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
