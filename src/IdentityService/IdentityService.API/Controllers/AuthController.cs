using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IdentityService.Application.DTOs;
using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
namespace IdentityService.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController(IUserRepository repo, IConfiguration cfg) : ControllerBase
{
    /// <summary>Registers a new user with User or Admin role.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest r, CancellationToken ct)
    {
        if (await repo.GetByEmailAsync(r.Email, ct) is not null) return Conflict("Email already exists");
        var role = r.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User";
        var user = new AppUser { Email = r.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(r.Password), Role = role };
        await repo.AddAsync(user, ct); await repo.SaveChangesAsync(ct);
        return Ok(CreateResponse(user));
    }
    /// <summary>Logs in existing user and returns JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest r, CancellationToken ct)
    {
        var user = await repo.GetByEmailAsync(r.Email, ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(r.Password, user.PasswordHash)) return Unauthorized();
        return Ok(CreateResponse(user));
    }
    private AuthResponse CreateResponse(AppUser user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"] ?? "super_secret_exam_key_change_me_12345"));
        var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Email, user.Email), new Claim(ClaimTypes.Role, user.Role) };
        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), user.Id, user.Email, user.Role);
    }
}
