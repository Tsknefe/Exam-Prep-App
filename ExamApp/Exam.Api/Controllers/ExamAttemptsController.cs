using Exam.Domain;
using Exam.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamAttemptsController(AppDbContext db) : ControllerBase
{
    public record StartAttemptRequest(int ExamId, int UserId);

    [HttpPost("start")]
    public async Task<IActionResult> Start(StartAttemptRequest req)
    {
        if (await db.Exams.FindAsync(req.ExamId) is null)
            return BadRequest("Geçersiz ExamId");
        if (await db.Users.FindAsync(req.UserId) is null)
            return BadRequest("Geçersiz UserId");

        var existing = await db.Attempts
            .FirstOrDefaultAsync(a => a.ExamId == req.ExamId && a.UserId == req.UserId && a.FinishedAt == null);
        if (existing is not null) return Ok(existing);

        var attempt = new ExamAttemptEntity
        {
            ExamId = req.ExamId,
            UserId = req.UserId,
            StartedAt = DateTime.UtcNow
        };

        db.Attempts.Add(attempt);
        await db.SaveChangesAsync();
        return Ok(attempt);
    }

    public record SubmitAnswer(int QuestionId, int ChoiceId);
    public record SubmitAttemptRequest(int AttemptId, List<SubmitAnswer> Answers);

    [HttpPost("submit")]
    public async Task<IActionResult> Submit(SubmitAttemptRequest req)
    {
        var attempt = await db.Attempts.FindAsync(req.AttemptId);
        if (attempt is null) return NotFound("Attempt bulunamadı");
        if (attempt.FinishedAt != null) return BadRequest("Bu attempt zaten bitmiş");

        var examId = attempt.ExamId;

        var questions = await db.Questions
            .Where(q => q.ExamId == examId)
            .Select(q => new { q.Id })
            .ToListAsync();

        if (questions.Count == 0) return BadRequest("Sınavda soru yok");

        var correctChoices = await db.Choices
            .Where(c => c.IsCorrect && questions.Select(q => q.Id).Contains(c.QuestionId))
            .Select(c => new { c.QuestionId, c.Id })
            .ToListAsync();

        var answersToInsert = new List<AnswerEntity>();
        int correct = 0, wrong = 0;

        foreach (var q in questions)
        {
            var userAnswer = req.Answers.FirstOrDefault(a => a.QuestionId == q.Id);
            if (userAnswer is null) { wrong++; continue; }

            var choiceValid = await db.Choices.AnyAsync(c => c.Id == userAnswer.ChoiceId && c.QuestionId == q.Id);
            if (!choiceValid) { wrong++; continue; }

            answersToInsert.Add(new AnswerEntity
            {
                AttemptId = attempt.Id,
                QuestionId = q.Id,
                ChoiceId = userAnswer.ChoiceId
            });

            var isCorrect = correctChoices.Any(c => c.QuestionId == q.Id && c.Id == userAnswer.ChoiceId);
            if (isCorrect) correct++; else wrong++;
        }

        if (answersToInsert.Count > 0)
            db.Answers.AddRange(answersToInsert);

        attempt.FinishedAt = DateTime.UtcNow;
        attempt.TotalQuestions = questions.Count;
        attempt.CorrectCount = correct;
        attempt.WrongCount = wrong;
        attempt.Score = attempt.TotalQuestions == 0 ? 0 : Math.Round(100m * correct / attempt.TotalQuestions, 2);

        await db.SaveChangesAsync();

        return Ok(new
        {
            attempt.Id,
            attempt.UserId,
            attempt.ExamId,
            attempt.StartedAt,
            attempt.FinishedAt,
            attempt.TotalQuestions,
            attempt.CorrectCount,
            attempt.WrongCount,
            attempt.Score
        });
    }

    [HttpGet("{attemptId:int}")]
    public async Task<IActionResult> Get(int attemptId)
    {
        var attempt = await db.Attempts.FindAsync(attemptId);
        if (attempt is null) return NotFound();

        var answers = await db.Answers
            .Where(a => a.AttemptId == attemptId)
            .Select(a => new
            {
                a.QuestionId,
                a.ChoiceId,
                ChoiceText = db.Choices.Where(c => c.Id == a.ChoiceId).Select(c => c.Text).FirstOrDefault(),
                IsCorrect = db.Choices.Where(c => c.Id == a.ChoiceId).Select(c => c.IsCorrect).FirstOrDefault()
            })
            .ToListAsync();

        return Ok(new { attempt, answers });
    }
    [HttpGet("~/api/Exams/{examId:int}/attempts")]
    public async Task<IActionResult> ListForExam(int examId, int page = 1, int pageSize = 20)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Attempts
            .Where(a => a.ExamId == examId)
            .OrderByDescending(a => a.StartedAt)
            .Select(a => new {
                a.Id,
                a.UserId,
                Username = db.Users.Where(u => u.Id == a.UserId).Select(u => u.Username).FirstOrDefault(),
                a.TotalQuestions,
                a.CorrectCount,
                a.WrongCount,
                a.Score,
                a.StartedAt,
                a.FinishedAt
            });

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("~/api/Exams/{examId:int}/leaderboard")]
    public async Task<IActionResult> Leaderboard(int examId, int top = 10)
    {
        top = Math.Clamp(top, 1, 100);

        var items = await db.Attempts
            .Where(a => a.ExamId == examId && a.FinishedAt != null)
            .OrderByDescending(a => a.Score)
            .ThenBy(a => a.FinishedAt)
            .Take(top)
            .Select(a => new {
                a.Id,
                a.UserId,
                Username = db.Users.Where(u => u.Id == a.UserId).Select(u => u.Username).FirstOrDefault(),
                a.Score,
                a.CorrectCount,
                a.TotalQuestions,
                a.FinishedAt
            })
            .ToListAsync();

        return Ok(items);
    }
    [HttpGet("~/api/Users/{userId:int}/attempts")]
    public async Task<IActionResult> ListForUser(int userId, int? examId = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var q = db.Attempts.Where(a => a.UserId == userId);
        if (examId is not null) q = q.Where(a => a.ExamId == examId);

        var query = q.OrderByDescending(a => a.StartedAt)
            .Select(a => new {
                a.Id,
                a.ExamId,
                ExamTitle = db.Exams.Where(e => e.Id == a.ExamId).Select(e => e.Title).FirstOrDefault(),
                a.TotalQuestions,
                a.CorrectCount,
                a.WrongCount,
                a.Score,
                a.StartedAt,
                a.FinishedAt
            });

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

}

