using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using GossipStokvels.Domain.Entities;
using GossipStokvels.Infrastructure.Data;

namespace GossipStokvels.Application.Common;

public class CurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AppDbContext _db;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        AppDbContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    public Guid UserId
    {
        get
        {
            var principal = _httpContextAccessor.HttpContext?.User
                ?? throw new UnauthorizedAccessException("User is not authenticated");

            var raw =
                principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? principal.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(raw))
                throw new UnauthorizedAccessException("User is not authenticated");

            if (!Guid.TryParse(raw, out var id))
                throw new UnauthorizedAccessException("Invalid user identifier in token");

            return id;
        }
    }

    public string? PhoneNumber =>
        _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.MobilePhone)?.Value;

    public Task<User> GetUserAsync()
    {
        return _db.Users.FirstAsync(u => u.Id == UserId);
    }
}
