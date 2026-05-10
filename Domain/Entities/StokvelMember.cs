namespace GossipStokvels.Domain.Entities;

public class StokvelMember
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid StokvelId { get; set; }
    public Stokvel Stokvel { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string Role { get; set; } = "Member"; // Admin | Member
}
