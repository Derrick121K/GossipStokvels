using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using GossipStokvels.Domain.Entities;
using GossipStokvels.Infrastructure.Data;

namespace GossipStokvels.Application.Auth;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwt;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AppDbContext db,
        JwtTokenService jwt,
        ILogger<AuthService> logger)
    {
        _db = db;
        _jwt = jwt;
        _logger = logger;
    }

    public async Task RequestOtpAsync(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required", nameof(phoneNumber));

        var normalised = phoneNumber.Trim();

        var code = RandomNumberGenerator
            .GetInt32(100000, 999999)
            .ToString();

        var otp = new OtpCode
        {
            PhoneNumber = normalised,
            CodeHash = Hash(code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            Used = false
        };

        _db.OtpCodes.Add(otp);
        await _db.SaveChangesAsync();

        _logger.LogInformation("[MOCK OTP] {PhoneNumber} -> {Code}", normalised, code);
    }

    public async Task<string?> VerifyOtpAndGenerateTokenAsync(
        string phoneNumber,
        string code)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber) || string.IsNullOrWhiteSpace(code))
            return null;

        var normalised = phoneNumber.Trim();
        var hash = Hash(code);

        var otp = await _db.OtpCodes
            .Where(o => o.PhoneNumber == normalised && !o.Used)
            .OrderByDescending(o => o.ExpiresAt)
            .FirstOrDefaultAsync();

        if (otp == null ||
            otp.ExpiresAt < DateTime.UtcNow ||
            otp.CodeHash != hash)
        {
            return null;
        }

        otp.Used = true;

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == normalised);

        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                PhoneNumber = normalised,
                FullName = null,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
        }

        await _db.SaveChangesAsync();

        return _jwt.GenerateToken(user);
    }

    private static string Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}
