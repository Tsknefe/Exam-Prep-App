namespace Exam.Domain;

public class AnswerEntity
{
    public int Id { get; set; }

    public int AttemptId { get; set; }   
    public int QuestionId { get; set; } 
    public int ChoiceId { get; set; }    
}
