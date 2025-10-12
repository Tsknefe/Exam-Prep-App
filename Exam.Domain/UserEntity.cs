using System.Collections.Generic;
namespace Exam.Domain;

public class UserEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? PasswordHash { get; set; } = null!;

    public ICollection<ExamEntity> Exams { get; set; } = new List<ExamEntity>();
    public ICollection<ExamAttemptEntity> Attempts { get; set; } = new List<ExamAttemptEntity>();
}
    