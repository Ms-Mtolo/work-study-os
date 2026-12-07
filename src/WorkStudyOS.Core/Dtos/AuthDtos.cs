namespace WorkStudyOS.Core.Dtos;

public sealed record RegisterRequest(string Email, string Password, string? DisplayName);
public sealed record LoginRequest(string Email, string Password);
public sealed record AuthResponse(string Token, DateTime ExpiresAt, string Email, string? DisplayName);
public sealed record MeResponse(string UserId, string Email, string? DisplayName);
