namespace Exam.Domain;

public class ExamAttemptEntity
{
    public int Id { get; set; }

    public DateTime StartedAt { get; set; }         // vardı
    public DateTime? FinishedAt { get; set; }       // YENİ

    public int TotalQuestions { get; set; }         // YENİ
    public int CorrectCount { get; set; }           // YENİ
    public int WrongCount { get; set; }             // YENİ

    public decimal Score { get; set; }              // vardı

    public int ExamId { get; set; }
    public ExamEntity Exam { get; set; } = null!;

    public int UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public ICollection<AnswerEntity> Answers { get; set; } = new List<AnswerEntity>();
}
