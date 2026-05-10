using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GossipStokvels.Application.Common;
using GossipStokvels.Application.Users;
using GossipStokvels.Contracts.Users;

namespace GossipStokvels.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;
    private readonly CurrentUserService _currentUser;

    public UsersController(UserService userService, CurrentUserService currentUser)
    {
        _userService = userService;
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            return BadRequest(new { error = "PhoneNumber is required" });

        GossipStokvels.Domain.Entities.User user;
        try
        {
            user = await _userService.CreateAsync(request.PhoneNumber, request.FullName);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }

        var response = new UserResponse
        {
            Id = user.Id,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt
        };

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, response);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();

        var response = users.Select(u => new UserResponse
        {
            Id = u.Id,
            PhoneNumber = u.PhoneNumber,
            FullName = u.FullName,
            CreatedAt = u.CreatedAt
        });

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user == null)
            return NotFound();

        return Ok(new UserResponse
        {
            Id = user.Id,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt
        });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var user = await _currentUser.GetUserAsync();

        return Ok(new UserResponse
        {
            Id = user.Id,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt
        });
    }
}
