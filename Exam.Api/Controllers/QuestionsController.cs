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
[Route("api/exams/{examId:int}/[controller]")]
public class QuestionsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<QuestionDto>> Create(int examId, CreateQuestionRequest req)
    {
        var userId = User.GetUserIdOrThrow();

        var exam = await db.Exams.FirstOrDefaultAsync(x => x.Id == examId);
        if (exam is null) return NotFound("Exam bulunamadı.");
        if (exam.OwnerUserId != userId) return Forbid();

        var q = new QuestionEntity { Text = req.Text, ExamId = examId };
        db.Questions.Add(q);
        await db.SaveChangesAsync();

        return new QuestionDto(q.Id, q.Text);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetExamQuestions(int examId)
    {
        var userId = User.GetUserIdOrThrow();

        var ownerId = await db.Exams.Where(e => e.Id == examId).Select(e => e.OwnerUserId).FirstOrDefaultAsync();
        if (ownerId == 0) return NotFound("Exam bulunamadı.");
        if (ownerId != userId) return Forbid();

        var list = await db.Questions
            .Where(q => q.ExamId == examId)
            .Select(q => new QuestionDto(q.Id, q.Text))
            .ToListAsync();

        return list;
    }
}
