using Exam.Api.Contracts;
using Exam.Api.Security;
using Exam.Domain;
using Exam.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExamsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ExamResponse>> Create(CreateExamRequest req)
    {
        var userId = User.GetUserIdOrThrow();

        var owner = await db.Users.FindAsync(userId);
        if (owner is null) return Unauthorized();

        var exam = new ExamEntity
        {
            Title = req.Title,
            Date = req.Date,
            OwnerUserId = owner.Id
        };

        db.Exams.Add(exam);
        await db.SaveChangesAsync();

        var dto = new ExamResponse(exam.Id, exam.Title, exam.Date, exam.OwnerUserId, owner.Username);
        return CreatedAtAction(nameof(GetById), new { id = exam.Id }, dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExamResponse>> GetById(int id)
    {
        var userId = User.GetUserIdOrThrow();

        var e = await db.Exams.Include(x => x.OwnerUser).FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return NotFound();
        if (e.OwnerUserId != userId) return Forbid();

        var dto = new ExamResponse(e.Id, e.Title, e.Date, e.OwnerUserId, e.OwnerUser.Username);
        return Ok(dto);
    }

    [HttpGet]
    public async Task<IEnumerable<ExamResponse>> List()
    {
        var userId = User.GetUserIdOrThrow();

        return await db.Exams
            .Where(e => e.OwnerUserId == userId)
            .Select(e => new ExamResponse(e.Id, e.Title, e.Date, e.OwnerUserId, e.OwnerUser.Username))
            .ToListAsync();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateExamRequest req)
    {
        var userId = User.GetUserIdOrThrow();

        var e = await db.Exams.FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return NotFound();
        if (e.OwnerUserId != userId) return Forbid();

        e.Title = req.Title;
        e.Date = req.Date;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.GetUserIdOrThrow();

        var e = await db.Exams.FirstOrDefaultAsync(x => x.Id == id);
        if (e is null) return NotFound();
        if (e.OwnerUserId != userId) return Forbid();

        db.Exams.Remove(e);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
