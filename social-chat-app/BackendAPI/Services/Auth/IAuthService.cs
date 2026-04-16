using BackendAPI.DTOs.Auth;
using BackendAPI.Entities;

namespace BackendAPI.Services.Auth
{
    public interface IAuthService
    {
        Task<RegisterResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    }
}
