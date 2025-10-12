namespace Exam.Api.Contracts;

public record StartAttemptRequest(int ExamId);
public record SubmitAnswer(int QuestionId, int ChoiceId);
public record SubmitAttemptRequest(int AttemptId, List<SubmitAnswer> Answers);
