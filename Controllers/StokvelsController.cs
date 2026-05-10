using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GossipStokvels.Application.Common;
using GossipStokvels.Application.Stokvels;
using GossipStokvels.Contracts.Stokvels;

namespace GossipStokvels.Controllers;

[ApiController]
[Route("api/stokvels")]
[Authorize]
public class StokvelsController : ControllerBase
{
    private readonly StokvelService _stokvelService;
    private readonly CurrentUserService _currentUser;

    public StokvelsController(
        StokvelService stokvelService,
        CurrentUserService currentUser)
    {
        _stokvelService = stokvelService;
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStokvelRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { error = "Name is required" });

        var stokvel = await _stokvelService.CreateAsync(_currentUser.UserId, request.Name);

        var response = new StokvelResponse
        {
            Id = stokvel.Id,
            Name = stokvel.Name,
            Role = "Admin",
            CreatedAt = stokvel.CreatedAt
        };

        return CreatedAtAction(nameof(GetMyStokvels), null, response);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyStokvels()
    {
        var stokvels = await _stokvelService.GetForUserAsync(_currentUser.UserId);

        var response = stokvels.Select(s => new StokvelResponse
        {
            Id = s.stokvel.Id,
            Name = s.stokvel.Name,
            Role = s.role,
            CreatedAt = s.stokvel.CreatedAt
        });

        return Ok(response);
    }

    [HttpPost("{stokvelId:guid}/invite")]
    public async Task<IActionResult> InviteMember(
        Guid stokvelId,
        [FromBody] InviteMemberRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            return BadRequest(new { error = "PhoneNumber is required" });

        await _stokvelService.InviteMemberAsync(
            stokvelId,
            _currentUser.UserId,
            request.PhoneNumber);

        return Ok(new { message = "Member invited successfully" });
    }

    [HttpGet("{stokvelId:guid}/members")]
    public async Task<IActionResult> GetMembers(Guid stokvelId)
    {
        var members = await _stokvelService.GetMembersAsync(stokvelId, _currentUser.UserId);
        return Ok(members);
    }
}
