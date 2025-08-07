using MeetingRoomAPI.DTOs;

namespace MeetingRoomAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDto);
        Task<AuthResponseDTO> LoginAsync(LoginDTO loginDto);
        Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDto);
    }
}