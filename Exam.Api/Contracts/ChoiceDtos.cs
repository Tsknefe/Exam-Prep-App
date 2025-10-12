namespace Exam.Api.Contracts;

public record CreateChoiceRequest(string Text, bool IsCorrect);
public record ChoiceDto(int Id, string Text, bool IsCorrect);
