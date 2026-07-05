namespace AiDevPlatform.Application.DTOs.Auth;

public record TokenResponseDto(string Token, DateTime ExpiresAt, string Email, string FullName);
