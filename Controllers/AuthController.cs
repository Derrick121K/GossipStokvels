using Microsoft.AspNetCore.Mvc;
using GossipStokvels.Application.Auth;
using GossipStokvels.Contracts.Auth;

namespace GossipStokvels.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("request-otp")]
    public async Task<IActionResult> RequestOtp([FromBody] RequestOtpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            return BadRequest(new { error = "PhoneNumber is required" });

        await _auth.RequestOtpAsync(request.PhoneNumber);
        return Ok(new { message = "OTP sent" });
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber) ||
            string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest(new { error = "PhoneNumber and Code are required" });
        }

        var token = await _auth.VerifyOtpAndGenerateTokenAsync(
            request.PhoneNumber,
            request.Code);

        if (token == null)
            return Unauthorized(new { error = "Invalid or expired OTP" });

        return Ok(new VerifyOtpResponse { Token = token });
    }
}
