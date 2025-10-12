using System.Collections.Generic;
namespace Exam.Domain;

public class QuestionEntity
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;

    public int ExamId { get; set; }
    public ExamEntity Exam { get; set; } = null!;

    public ICollection<ChoiceEntity> Choices { get; set; } = new List<ChoiceEntity>();
    public ICollection<AnswerEntity> Answers { get; set; } = new List<AnswerEntity>();
}
