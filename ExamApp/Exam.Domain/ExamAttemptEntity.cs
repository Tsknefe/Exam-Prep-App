namespace Exam.Domain;

public class ExamAttemptEntity
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public int UserId { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }

    public int CorrectCount { get; set; }
    public int WrongCount { get; set; }
    public int TotalQuestions { get; set; }
    public decimal Score { get; set; }
}
