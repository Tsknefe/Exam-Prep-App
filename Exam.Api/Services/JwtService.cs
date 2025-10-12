using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Exam.Api.Services;

public class JwtOptions
{
    public string Key { get; set; } = default!;
    public string Issuer { get; set; } = "Exam.Api";
    public string Audience { get; set; } = "Exam.Api";
    public int ExpiresMinutes { get; set; } = 480;
}

public interface IJwtService
{
    string CreateToken(int id, string username, string email);
}

public class JwtService(IOptions<JwtOptions> opt) : IJwtService
{
    private readonly JwtOptions _opt = opt.Value;

    public string CreateToken(int id, string username, string email)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(JwtRegisteredClaimNames.Email, email)
        };

        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _opt.Issuer,
            audience: _opt.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_opt.ExpiresMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
