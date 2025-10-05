using System.Collections.Generic;
namespace Exam.Domain;

public class ExamEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public DateTime Date { get; set; }

    public int OwnerUserId { get; set; }
    public UserEntity OwnerUser { get; set; } = null!;

    public ICollection<QuestionEntity> Questions { get; set; } = new List<QuestionEntity>();
    public ICollection<ExamAttemptEntity> Attempts { get; set; } = new List<ExamAttemptEntity>();
}
