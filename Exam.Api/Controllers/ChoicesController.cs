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
[Route("api/questions/{questionId:int}/[controller]")]
public class ChoicesController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ChoiceDto>> Create(int questionId, CreateChoiceRequest req)
    {
        var userId = User.GetUserIdOrThrow();

        var q = await db.Questions.Include(x => x.Exam).FirstOrDefaultAsync(x => x.Id == questionId);
        if (q is null) return NotFound("Question bulunamadı.");
        if (q.Exam.OwnerUserId != userId) return Forbid();

        var c = new ChoiceEntity { QuestionId = questionId, Text = req.Text, IsCorrect = req.IsCorrect };
        db.Choices.Add(c);
        await db.SaveChangesAsync();

        return new ChoiceDto(c.Id, c.Text, c.IsCorrect);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ChoiceDto>>> List(int questionId)
    {
        var userId = User.GetUserIdOrThrow();

        var ownerId = await db.Questions.Where(q => q.Id == questionId)
            .Select(q => q.Exam.OwnerUserId).FirstOrDefaultAsync();

        if (ownerId == 0) return NotFound("Question bulunamadı.");
        if (ownerId != userId) return Forbid();

        var list = await db.Choices
            .Where(c => c.QuestionId == questionId)
            .Select(c => new ChoiceDto(c.Id, c.Text, c.IsCorrect))
            .ToListAsync();

        return list;
    }
}
