using AiDevPlatform.Application.DTOs.Auth;

namespace AiDevPlatform.Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto> RegisterAsync(RegisterDto dto);
    Task<TokenResponseDto> LoginAsync(LoginDto dto);
}
