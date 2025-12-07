using ATTESTRH.Core.DTOs;

namespace ATTESTRH.Core.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    Task<TokenValidationResultDto> ValidateTokenAsync(string token);
    Task LogAccessAsync(int userId, string ipAddress, string userAgent, string action);
}
