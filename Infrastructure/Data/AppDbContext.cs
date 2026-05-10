using Microsoft.EntityFrameworkCore;
using StokvelEntity = GossipStokvels.Domain.Entities.Stokvel;
using StokvelMemberEntity = GossipStokvels.Domain.Entities.StokvelMember;
using GossipStokvels.Domain.Entities;

namespace GossipStokvels.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
    public DbSet<StokvelEntity> Stokvels => Set<StokvelEntity>();
    public DbSet<StokvelMemberEntity> StokvelMembers => Set<StokvelMemberEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(b =>
        {
            b.HasIndex(u => u.PhoneNumber).IsUnique();
        });

        modelBuilder.Entity<OtpCode>(b =>
        {
            b.HasIndex(o => new { o.PhoneNumber, o.ExpiresAt });
        });

        modelBuilder.Entity<StokvelMemberEntity>(b =>
        {
            b.HasIndex(m => new { m.StokvelId, m.UserId }).IsUnique();
        });
    }
}
