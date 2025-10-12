namespace Exam.Api.Contracts;

public record CreateExamRequest(string Title, DateTime Date);
public record UpdateExamRequest(string Title, DateTime Date);
public record ExamResponse(int Id, string Title, DateTime Date, int OwnerUserId, string OwnerUsername);
