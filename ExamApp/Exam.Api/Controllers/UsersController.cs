using Exam.Infrastructure;
using Exam.Infrastructure.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(AppDbContext db) : ControllerBase
{
    public record CreateUserRequest(string Username, string Email, string Password);
    public record UserResponse(int Id, string Username, string Email);

    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Email))
            return BadRequest("Username ve Email zorunlu.");

        var exists = await db.Users.AnyAsync(u => u.Email == req.Email);
        if (exists) return Conflict("Bu email zaten kayıtlı.");

        var user = new User
        {
            Username = req.Username.Trim(),
            Email = req.Email.Trim(),
            PasswordHash = req.Password //deneme amaçlı gerçek projede hashleyeceğiz 
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = user.Id },
            new UserResponse(user.Id, user.Username, user.Email));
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
}
