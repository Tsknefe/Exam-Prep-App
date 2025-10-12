using Exam.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Exam.Domain;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(AppDbContext db, IConfiguration cfg) : ControllerBase
{
    public record RegisterRequest(string Username, string Email, string Password);
    public record LoginRequest(string Email, string Password);
    public record UserResponse(int Id, string Username, string Email);
    public record LoginResponse(string token, UserResponse user);

    [HttpPost] // /api/Users
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Username, Email ve Password zorunlu.");

        var exists = await db.Users.AnyAsync(u => u.Email == req.Email);
        if (exists) return Conflict("Bu email zaten kayıtlı.");

        var user = new UserEntity
        {
            Username = req.Username.Trim(),
            Email = req.Email.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password) // HASH
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = user.Id },
            new UserResponse(user.Id, user.Username, user.Email));
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == req.Email);
        if (user is null) return Unauthorized("Email veya şifre hatalı.");

        var ok = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
        if (!ok) return Unauthorized("Email veya şifre hatalı.");

        var token = CreateToken(user, cfg);
        return Ok(new LoginResponse(token, new UserResponse(user.Id, user.Username, user.Email)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetById(int id)
    {
        var u = await db.Users.FindAsync(id);
        return u is null ? NotFound() : new UserResponse(u.Id, u.Username, u.Email);
    }

    [HttpGet]
    public async Task<IEnumerable<UserResponse>> List() =>
        await db.Users.Select(u => new UserResponse(u.Id, u.Username, u.Email)).ToListAsync();

    private static string CreateToken(UserEntity user, IConfiguration cfg)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: cfg["Jwt:Issuer"],
            audience: cfg["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
