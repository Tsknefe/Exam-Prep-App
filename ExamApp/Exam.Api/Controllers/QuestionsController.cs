using Exam.Domain;
using Exam.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam.Api.Controllers;

[ApiController]
[Route("api")]
public class QuestionsController(AppDbContext db) : ControllerBase
{
    public record CreateQuestionRequest(string Text);

    // POST /api/Exams/{examId}/questions
    [HttpPost("Exams/{examId:int}/questions")]
    public async Task<IActionResult> CreateQuestion(int examId, CreateQuestionRequest req)
    {
        if (await db.Exams.FindAsync(examId) is null)
            return BadRequest("Geçersiz examId.");

        var q = new QuestionEntity { Text = req.Text, ExamId = examId };
        db.Questions.Add(q);
        await db.SaveChangesAsync();
        return Ok(q);
    }

    [HttpGet("Exams/{examId:int}/questions")]
    public async Task<IActionResult> GetExamQuestions(int examId)
    {
        if (await db.Exams.FindAsync(examId) is null)
            return NotFound("Exam bulunamadı.");

        var data = await db.Questions
            .Where(q => q.ExamId == examId)
            .Select(q => new
            {
                q.Id,
                q.Text,
                q.ExamId,
                Choices = db.Choices
                    .Where(c => c.QuestionId == q.Id)
                    .Select(c => new { c.Id, c.Text, c.IsCorrect })
                    .ToList()        // küçük not: EF Core, projeksiyonda ToList()'i SQL’e çeviriyor
            })
            .ToListAsync();

        return Ok(data);
    }


}
