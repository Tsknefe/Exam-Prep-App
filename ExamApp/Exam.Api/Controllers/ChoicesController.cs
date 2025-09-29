using Exam.Domain;
using Exam.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam.Api.Controllers;

[ApiController]
[Route("api")]
public class ChoicesController(AppDbContext db) : ControllerBase
{
    public record CreateChoiceRequest(string Text, bool IsCorrect);

    // POST /api/Questions/{questionId}/choices
    [HttpPost("Questions/{questionId:int}/choices")]
    public async Task<IActionResult> CreateChoice(int questionId, CreateChoiceRequest req)
    {
        if (await db.Questions.FindAsync(questionId) is null)
            return BadRequest("Geçersiz questionId.");

        var choice = new ChoiceEntity
        {
            Text = req.Text,
            IsCorrect = req.IsCorrect,
            QuestionId = questionId
        };
        db.Choices.Add(choice);
        await db.SaveChangesAsync();
        return Ok(choice);
    }
}
