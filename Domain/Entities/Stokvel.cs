namespace GossipStokvels.Domain.Entities;

public class Stokvel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StokvelMember> Members { get; set; } = new List<StokvelMember>();
}
