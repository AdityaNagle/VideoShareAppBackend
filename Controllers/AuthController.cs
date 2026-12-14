using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoShare.Api.Data;
using VideoShare.Api.DTOs;
using VideoShare.Api.Extensions;
using VideoShare.Api.Models;
using VideoShare.Api.Services;

namespace VideoShare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var normalizedUsername = request.Username.Trim();
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(u =>
            u.Email.ToLower() == normalizedEmail || u.Username.ToLower() == normalizedUsername.ToLower());

        if (exists)
        {
            return Conflict(new { message = "A user with that email or username already exists." });
        }

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            AvatarUrl = $"https://api.dicebear.com/9.x/avataaars/svg?seed={Uri.EscapeDataString(normalizedUsername)}",
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var (token, expiresAt) = _jwtTokenService.GenerateToken(user);
        return CreatedAtAction(nameof(Me), new AuthResponse(token, expiresAt, user.ToDto()));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var identifier = request.EmailOrUsername.Trim().ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.Email.ToLower() == identifier || u.Username.ToLower() == identifier);

        if (user is null)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var (token, expiresAt) = _jwtTokenService.GenerateToken(user);
        return Ok(new AuthResponse(token, expiresAt, user.ToDto()));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me()
    {
        var userId = User.GetUserIdOrNull();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var user = await _db.Users.FindAsync(userId.Value);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(user.ToDto());
    }
}
