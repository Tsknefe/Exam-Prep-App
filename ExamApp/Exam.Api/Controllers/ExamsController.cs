// ExamsController.cs
using Exam.Domain;
using Exam.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ExamsController(AppDbContext db) : ControllerBase
{
    public record CreateExamRequest(string Title, DateTime Date, int OwnerUserId);
    public record ExamResponse(int Id, string Title, DateTime Date, int OwnerUserId, string OwnerUsername);

    [HttpPost]
    public async Task<ActionResult<ExamResponse>> Create(CreateExamRequest req)
    {
        var owner = await db.Users.FindAsync(req.OwnerUserId);
        if (owner is null) return BadRequest("Geçersiz OwnerUserId.");

        var exam = new ExamEntity
        {
            Title = req.Title,
            Date = req.Date,
            OwnerUserId = owner.Id          // OwnerUser navigation set etme!
        };

        db.Exams.Add(exam);
        await db.SaveChangesAsync();

        var dto = new ExamResponse(exam.Id, exam.Title, exam.Date, exam.OwnerUserId, owner.Username);
        return CreatedAtAction(nameof(GetById), new { id = exam.Id }, dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExamResponse>> GetById(int id)
    {
        var dto = await db.Exams
            .Where(e => e.Id == id)
            .Select(e => new ExamResponse(e.Id, e.Title, e.Date, e.OwnerUserId, e.OwnerUser.Username))
            .SingleOrDefaultAsync();

        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet]
    public async Task<IEnumerable<ExamResponse>> List() =>
        await db.Exams
            .Select(e => new ExamResponse(e.Id, e.Title, e.Date, e.OwnerUserId, e.OwnerUser.Username))
            .ToListAsync();
}
