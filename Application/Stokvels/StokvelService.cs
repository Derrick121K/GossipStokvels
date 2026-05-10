using Microsoft.EntityFrameworkCore;
using GossipStokvels.Infrastructure.Data;
using StokvelEntity = GossipStokvels.Domain.Entities.Stokvel;
using StokvelMemberEntity = GossipStokvels.Domain.Entities.StokvelMember;
using UserEntity = GossipStokvels.Domain.Entities.User;

namespace GossipStokvels.Application.Stokvels;

public class StokvelService
{
    private readonly AppDbContext _db;

    public StokvelService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<StokvelEntity> CreateAsync(Guid userId, string name)
    {
        var userExists = await _db.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            throw new UnauthorizedAccessException("User does not exist");

        var stokvel = new StokvelEntity
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var member = new StokvelMemberEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Role = "Admin",
            Stokvel = stokvel
        };

        _db.Stokvels.Add(stokvel);
        _db.StokvelMembers.Add(member);

        await _db.SaveChangesAsync();
        return stokvel;
    }

    public async Task<List<(StokvelEntity stokvel, string role)>> GetForUserAsync(Guid userId)
    {
        var rows = await _db.StokvelMembers
            .Where(m => m.UserId == userId)
            .Include(m => m.Stokvel)
            .OrderByDescending(m => m.Stokvel.CreatedAt)
            .Select(m => new { m.Stokvel, m.Role })
            .ToListAsync();

        return rows.Select(r => (r.Stokvel, r.Role)).ToList();
    }

    public async Task InviteMemberAsync(
        Guid stokvelId,
        Guid currentUserId,
        string phoneNumber)
    {
        var normalised = phoneNumber.Trim();

        var isAdmin = await _db.StokvelMembers.AnyAsync(m =>
            m.StokvelId == stokvelId &&
            m.UserId == currentUserId &&
            m.Role == "Admin");

        if (!isAdmin)
            throw new UnauthorizedAccessException("Only admins can invite members");

        var stokvelExists = await _db.Stokvels.AnyAsync(s => s.Id == stokvelId);
        if (!stokvelExists)
            throw new KeyNotFoundException("Stokvel not found");

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == normalised);

        if (user == null)
        {
            user = new UserEntity
            {
                Id = Guid.NewGuid(),
                PhoneNumber = normalised,
                FullName = null,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
        }

        var alreadyMember = await _db.StokvelMembers.AnyAsync(m =>
            m.StokvelId == stokvelId &&
            m.UserId == user.Id);

        if (alreadyMember)
            throw new InvalidOperationException("User is already a member");

        var member = new StokvelMemberEntity
        {
            Id = Guid.NewGuid(),
            StokvelId = stokvelId,
            UserId = user.Id,
            Role = "Member"
        };

        _db.StokvelMembers.Add(member);
        await _db.SaveChangesAsync();
    }

    public async Task<List<MemberInfo>> GetMembersAsync(Guid stokvelId, Guid currentUserId)
    {
        var isMember = await _db.StokvelMembers.AnyAsync(m =>
            m.StokvelId == stokvelId && m.UserId == currentUserId);

        if (!isMember)
            throw new UnauthorizedAccessException("You are not a member of this stokvel");

        return await _db.StokvelMembers
            .Where(m => m.StokvelId == stokvelId)
            .Include(m => m.User)
            .OrderBy(m => m.Role)
            .Select(m => new MemberInfo
            {
                UserId = m.UserId,
                PhoneNumber = m.User.PhoneNumber,
                FullName = m.User.FullName,
                Role = m.Role
            })
            .ToListAsync();
    }
}

public class MemberInfo
{
    public Guid UserId { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string? FullName { get; set; }
    public string Role { get; set; } = null!;
}
