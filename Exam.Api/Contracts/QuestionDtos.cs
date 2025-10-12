namespace Exam.Api.Contracts;

public record CreateQuestionRequest(string Text);
public record QuestionDto(int Id, string Text);
