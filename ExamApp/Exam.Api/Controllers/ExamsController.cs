using Exam.Infrastructure;
using Exam.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamsController(AppDbContext db) : ControllerBase
{
    public record CreateExamRequest(string Title, DateTime Date, int OwnerUserId);

    [HttpPost]
    public async Task<IActionResult> Create(CreateExamRequest req)
    {
        if (await db.Users.FindAsync(req.OwnerUserId) is null)
            return BadRequest("Geçersiz OwnerUserId.");

        var exam = new ExamEntity
        {
            Title = req.Title,
            Date = req.Date,
            OwnerUserId = req.OwnerUserId
        };
        db.Exams.Add(exam);
        await db.SaveChangesAsync();
        return Ok(exam);
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        // owneruser adını da göstermek için basit projection
        var data = await db.Exams
            .Join(db.Users, e => e.OwnerUserId, u => u.Id,
                (e, u) => new
                {
                    e.Id,
                    e.Title,
                    e.Date,
                    e.OwnerUserId,
                    OwnerUsername = u.Username
                })
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var exam = await db.Exams.FindAsync(id);
        return exam is null ? NotFound() : Ok(exam);
    }
}
