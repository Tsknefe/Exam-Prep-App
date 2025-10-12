namespace Exam.Api.Contracts;

public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(int Id, string Username, string Email, string Token);
