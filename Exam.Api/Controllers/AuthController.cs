using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Exam.Api.Contracts;
using Exam.Domain;
using Exam.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, IConfiguration cfg) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) ||
            string.IsNullOrWhiteSpace(req.Email) ||
            string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("Tüm alanlar zorunludur.");

        var email = req.Email.Trim().ToLowerInvariant();
        var username = req.Username.Trim();

        var exists = await db.Users.AnyAsync(u => u.Email.ToLower() == email || u.Username == username);
        if (exists) return Conflict("Kullanıcı adı veya e-posta zaten kayıtlı.");

        var user = new UserEntity
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        var token = CreateJwt(user);
        return Created(string.Empty, new AuthResponse(user.Id, user.Username, user.Email, token));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("E-posta ve şifre zorunludur.");

        var email = req.Email.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
        if (user is null) return Unauthorized("Geçersiz kimlik.");

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized("Geçersiz kimlik.");

        var token = CreateJwt(user);
        return Ok(new AuthResponse(user.Id, user.Username, user.Email, token));
    }

    // İsteğe bağlı debug endpoint (token çalışıyor mu?)
    [Authorize]
    [HttpGet("me")]
    public ActionResult<object> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var username = User.FindFirstValue(ClaimTypes.Name);
        var email = User.FindFirstValue(JwtRegisteredClaimNames.Email);
        return Ok(new { userId, username, email });
    }

    private string CreateJwt(UserEntity u)
    {
        var keyStr = cfg["Jwt:Key"] ?? throw new InvalidOperationException("Missing config: Jwt:Key");
        var issuer = cfg["Jwt:Issuer"] ?? "Exam.Api";
        var audience = cfg["Jwt:Audience"] ?? "Exam.Api";

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.Username),
            new Claim(JwtRegisteredClaimNames.Email, u.Email)
        };

        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr)),
                                           SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    [AllowAnonymous]
    [HttpGet("echo")]
    public IActionResult EchoToken()
    {
        var header = Request.Headers["Authorization"].ToString();
        var token = header?.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
        if (string.IsNullOrEmpty(token)) return BadRequest("No token");

        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token); // DOĞRULAMAZ, sadece okur

        return Ok(new
        {
            header = jwt.Header,               // alg, typ
            iss = jwt.Issuer,                  // issuer
            aud = jwt.Audiences,               // audience(lar)
            nbf = jwt.ValidFrom,               // not-before (UTC)
            exp = jwt.ValidTo,                 // expires (UTC)
            claims = jwt.Claims.Select(c => new { c.Type, c.Value })
        });
    }

}
