using System.Collections.Generic;
namespace Exam.Domain;

public class AnswerEntity
{
    public int Id { get; set; }

    public int AttemptId { get; set; }
    public ExamAttemptEntity Attempt { get; set; } = null!;

    public int QuestionId { get; set; }
    public QuestionEntity Question { get; set; } = null!;

    public int ChoiceId { get; set; }
    public ChoiceEntity Choice { get; set; } = null!;
}
