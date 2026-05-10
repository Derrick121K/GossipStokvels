using Microsoft.EntityFrameworkCore;
using GossipStokvels.Domain.Entities;
using GossipStokvels.Infrastructure.Data;

namespace GossipStokvels.Application.Users;

public class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<User> CreateAsync(string phoneNumber, string? fullName)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required", nameof(phoneNumber));

        var normalised = phoneNumber.Trim();

        var exists = await _db.Users.AnyAsync(u => u.PhoneNumber == normalised);
        if (exists)
            throw new InvalidOperationException("User already exists");

        var user = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = normalised,
            FullName = fullName?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return user;
    }

    public Task<List<User>> GetAllAsync()
    {
        return _db.Users
            .OrderBy(u => u.CreatedAt)
            .ToListAsync();
    }

    public Task<User?> GetByIdAsync(Guid id)
    {
        return _db.Users.FirstOrDefaultAsync(u => u.Id == id);
    }
}
